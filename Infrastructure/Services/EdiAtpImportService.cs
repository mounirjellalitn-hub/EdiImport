using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model;
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.Referentiel;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.DR;
using EDIImportSOR.Model.Enums;
using EDIImportSOR.Model.Lov;
using EDIImportSOR.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.IO.Compression;
using System.Xml;


namespace EDIImportSOR.Infrastructure.Services
{
    public sealed class EdiAtpImportService : IEdiAtpImportService
    {
        private readonly ImportEdiContext _contextImportEDI;
        private readonly ILogEdiImportFichierRepository _logFichierRepository;
        private readonly ContextSorBackOffice _contextSorAkto;
        private readonly IMessageApiClient _apiMessage;
        private readonly ILogService _logService;
        private readonly IEdiFinancialImportService _financialImportService;

        public EdiAtpImportService(
            ImportEdiContext contextImportEDI,
            ContextSorBackOffice contextSorAkto,
            IMessageApiClient apiMessage,
            ILogService logService,
            IEdiFinancialImportService financialImportService,
            ILogEdiImportFichierRepository logFichierRepository)
        {
            _contextImportEDI = contextImportEDI;
            _logFichierRepository = logFichierRepository;
            _contextSorAkto = contextSorAkto;
            _apiMessage = apiMessage;
            _logService = logService;
            _financialImportService = financialImportService;
        }

        public bool Process(XmlNode nodeATP, string typeDossier, string sftpChemin, ref string sirenEmetteur)
        {

            try
            {

                string? sMessage;
                string nom, prenom;
                DateTime? datenaissance;
                string? uid = null;
                long id_of, id_moduleFExt = 0, id_moduleBilanPos = 0, id_module_ppal = 0, id_salarie = 0;
                decimal tauxcproFExt = 0, tauxcproBilan = 0;
                bool indErreurSaisieTypeCout, indRAC = false, indEligibleTva = false;
                DispositifEnum dispositif = (typeDossier == FileTypeTag.DossierPro.ToTagName() ? DispositifEnum.CPRO : DispositifEnum.CXPI);
                var typeCoutMdlExterne = new[] { 9, 153/*, 64, 182*/ };
                var typeCoutMdlBilan = new[] { 150, 175 };
                var evtNonEligibleTva = new[] { 862, 864 };
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath

                #region MetierPro

                XmlNode? XNodeReferenceAtp = nodeATP.SelectSingleNode(AtpXmlTag.ReferenceAtp.ToTagName()),
                    XNodeCommentaireAtp = nodeATP.SelectSingleNode(AtpXmlTag.CommentairesAtp.ToTagName());

                #endregion MetierPro

                #region Atp contrat

                XmlNode? XNodeAtpContrat = nodeATP.SelectSingleNode(AtpXmlTag.AtpContrat.ToTagName());

                while (XNodeAtpContrat != null)
                {
                    indErreurSaisieTypeCout = false;
                    #region Récupération des valeurs via Xpath                   

                    XmlNode? XNodeReferenceStagiaire = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceStagiaireAtp.ToTagName()),
                        XNodeReferenceContratAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceContratAtp.ToTagName()),
                        XNodeReferenceEttAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceEttAtp.ToTagName()),
                        XNodeReferenceFafttAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.ReferenceFafttAtp.ToTagName()),
                        XNodeNomStagiaireAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.NomStagiaireAtp.ToTagName()),
                        XNodePrenomStagiaireAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.PrenomStagiaireAtp.ToTagName()),
                        XNodeDateNaissAtp = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.DateNaissAtp.ToTagName()),
                        XNodeDetailAtpPro = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.DetailAtpPro.ToTagName()),
                        XNodeDetailCoutsReels = XNodeAtpContrat.SelectSingleNode(AtpXmlTag.DetailCoutsReels.ToTagName());

                    #endregion Récupération des valeurs via Xpath

                    #region Alimentation des classes


                    var refDossier = (null != XNodeReferenceFafttAtp) ? XNodeReferenceFafttAtp.InnerText : null;
                    if (!string.IsNullOrEmpty(refDossier) && int.TryParse(refDossier, out int value))
                        refDossier += "TT";

                    if (XNodeReferenceAtp is null)
                    {
                        _logService.WriteLog("Référence ATP absente dans le dossier.");
                        return false;
                    }

                    EdiDossier? dossierEdi = _contextImportEDI.EdiDossiers
                  .Include(x => x.EdiStagiaires)
                  .Where(x => (x.TypeDossier == FileTypeTag.DossierPro.ToTagName() || x.TypeDossier == FileTypeTag.DossierCdpi.ToTagName() || x.TypeDossier == FileTypeTag.DossierCipi.ToTagName())
                  && refDossier == x.CodeDossierSor
                  && XNodeReferenceAtp.InnerText == x.RefDossierEtt && x.IdImportFichierNavigation != null && sftpChemin == x.IdImportFichierNavigation.NomFichier).FirstOrDefault();

                    if (dossierEdi != null) return false;


                    if (!string.IsNullOrEmpty(refDossier))
                    {
                        EdiDossier eDI_DOSSIER = new EdiDossier
                        {
                            RefDossierEtt = (XNodeReferenceAtp != null) ? XNodeReferenceAtp.InnerText : "",
                            TypeDossier = typeDossier,
                            IdImportFichierNavigation = _logFichierRepository.GetOrCreate(sftpChemin),
                            DateCreation = DateTime.Now
                        };
                        EdiStagiaire eDI_STAGIAIRE = new EdiStagiaire
                        {
                            RefStagiaireEtt = XNodeReferenceStagiaire != null && XNodeReferenceStagiaire.InnerText != null ? XNodeReferenceStagiaire.InnerText : "",
                        };
                        eDI_DOSSIER.EdiStagiaires = new List<EdiStagiaire> { eDI_STAGIAIRE };
                        var disDossier = _contextSorAkto.DisDossiers.Where(x => x.IdExterne == refDossier)
                            .Include(x => x.DisDossierStagiaires)
                            .Include(x => x.DisDossierModules)
                            .ThenInclude(x => x.DisDossierChiffrageDurees)
                            .Include(x => x.DisDossierModules)
                            .ThenInclude(x => x.DisDossierChiffrages)
                            .Include(x => x.DisDossierEvenementAdministratifs).FirstOrDefault();
                        if (disDossier != null)
                        {
                            eDI_DOSSIER.CodeDossierSor = disDossier.IdExterne;
                            indEligibleTva = disDossier.DatePremierEngagement < new DateTime(2026, 10, 1) &&
                                !disDossier.DisDossierEvenementAdministratifs.Any(x => x.IdMotifAdministratif.HasValue && evtNonEligibleTva.Contains(x.IdMotifAdministratif.Value));
                            nom = XNodeNomStagiaireAtp != null && XNodeNomStagiaireAtp.InnerText != null ? XNodeNomStagiaireAtp.InnerText : "";
                            prenom = XNodePrenomStagiaireAtp != null && XNodePrenomStagiaireAtp.InnerText != null ? XNodePrenomStagiaireAtp.InnerText : "";
                            datenaissance = XNodeDateNaissAtp != null && XNodeDateNaissAtp.InnerText != null ? Convert.ToDateTime(XNodeDateNaissAtp.InnerText) : null;
                            //contrats pro/ cxpi => monostagiaire, on cherche le stagiaire du dossier
                            id_salarie = disDossier.DisDossierStagiaires.Any()
                                ? Convert.ToInt32(disDossier.DisDossierStagiaires.First().IdIndividuAdhEtablissement) : 0;
                            eDI_DOSSIER.EdiStagiaires.First().IdIndividuAdhEtablissement = (int)id_salarie;
                            EtablissementDR etablissementPrincipal = new EtablissementDR
                            {
                                IdEtablissement = disDossier.IdAdhEtablissementDossier ?? 0,
                                Siret = sirenEmetteur,
                            };
                            List<AttestationDR> attestationDRs = new List<AttestationDR>();
                            List<FraisDR> fraisDRs = new List<FraisDR>();
                            // Erreurs de conversion numérique (durées / montants invalides), exploitées avant l'envoi du dossier
                            var erreursConversion = new List<string>();
                            if (XNodeDetailAtpPro == null && XNodeDetailCoutsReels == null)
                            {
                                eDI_DOSSIER.Anomalie = "Il faut renseigner au moins l'une des deux balises DetailAtpPro et DetailCoutsReels.";
                            }
                            else
                            {
                                while (XNodeDetailAtpPro != null)
                                {
                                    #region Récupération des valeurs via Xpath                                

                                    XmlNode? XNodeDatDebDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DateDebutDetAtp.ToTagName()),
                                            XNodeDatDebFinAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DateFinDetAtp.ToTagName()),
                                            XNodeDureeFormExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeFormExtDetAtp.ToTagName()),
                                            XNodeDureeFormEntDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeFormEntDetAtp.ToTagName()),
                                            XNodeDureeBilanDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeBilanDetAtp.ToTagName()),
                                            XNodeDureeSfiDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeSfiDetAtp.ToTagName()),
                                            XNodeDureeAccExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeAccExtDetAtp.ToTagName()),
                                            XNodeDureeAccIntDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeAccIntDetAtp.ToTagName()),
                                            XNodeDureeEvalExtDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeEvalExtDetAtp.ToTagName()),
                                            XNodeDureeEvalIntDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.DureeEvalIntDetAtp.ToTagName()),
                                            XNodePrestataireDetAtp = XNodeDetailAtpPro.SelectSingleNode(AtpXmlTag.PrestataireAtp.ToTagName());

                                    XmlNode? XNodeSiretPrestataireDetAtp = (null != XNodePrestataireDetAtp) ? XNodePrestataireDetAtp.SelectSingleNode(AtpXmlTag.SiretPrestataireAtp.ToTagName()) != null
                                        ? XNodePrestataireDetAtp.SelectSingleNode(PrestataireXmlTag.SiretP.ToTagName()) : XNodePrestataireDetAtp.SelectSingleNode(PrestataireXmlTag.Siret.ToTagName()) : null;

                                    #endregion Récupération des valeurs via Xpath
                                    if (XNodeSiretPrestataireDetAtp != null && XNodeSiretPrestataireDetAtp.InnerText != null)
                                    {
                                        id_of = (from of in _contextSorAkto.OfEtablissements
                                                 join ent in _contextSorAkto.OfEntreprises on of.IdEntreprise equals ent.Id
                                                 where ent.Siren + of.Nic == XNodeSiretPrestataireDetAtp.InnerText
                                                 select of.Id).FirstOrDefault();

                                        var moduleFExt = disDossier.DisDossierModules
                                        .FirstOrDefault(x => x.IdOfEtablissement == id_of
                                            && x.DisDossierChiffrages.Any(y => typeCoutMdlExterne.Contains(y.IdTypeCout)
                                                && y.MntDemande.HasValue
                                                && y.MntDemande.Value > 0));

                                        id_moduleFExt = moduleFExt != null ? moduleFExt.Id : 0;

                                        var moduleFBilan = disDossier.DisDossierModules
                                        .FirstOrDefault(x => x.IdOfEtablissement == id_of
                                            && x.DisDossierChiffrages.Any(y => typeCoutMdlBilan.Contains(y.IdTypeCout)
                                                && y.MntDemande.HasValue
                                                && y.MntDemande.Value > 0));

                                        id_moduleBilanPos = moduleFBilan != null ? moduleFBilan.Id : 0;

                                        id_module_ppal = disDossier.DisDossierModules.Any()
                                            ? disDossier.DisDossierModules.OrderByDescending(x => x.DureeHeure).First().Id : 0;
                                        if (id_moduleFExt > 0)
                                        {
                                            tauxcproFExt = disDossier.DisDossierModules.Any(x => x.Id == id_moduleFExt)
                                                && disDossier.DisDossierModules.First(x => x.Id == id_moduleFExt).DisDossierChiffrageDurees.Any() ?
                                                disDossier.DisDossierModules.First(x => x.Id == id_moduleFExt).DisDossierChiffrageDurees.First().TauxCpro ?? 0 : 0;
                                        }
                                        if (id_moduleBilanPos > 0)
                                        {
                                            tauxcproBilan = disDossier.DisDossierModules.Any(x => x.Id == id_moduleBilanPos) && disDossier.DisDossierModules.First(x => x.Id == id_moduleBilanPos).DisDossierChiffrageDurees.Any() ?
                                                disDossier.DisDossierModules.First(x => x.Id == id_moduleBilanPos).DisDossierChiffrageDurees.First().TauxCpro ?? 0 : 0;
                                        }
                                    }
                                    #region Alimentation des classes
                                    decimal dureeForExt = XmlDecimalReader.LireOuDefaut(XNodeDureeFormExtDetAtp, erreursConversion);
                                    decimal dureeBilanPos = XmlDecimalReader.LireOuDefaut(XNodeDureeBilanDetAtp, erreursConversion);

                                    if (XmlDecimalReader.LireOuDefaut(XNodeDureeFormEntDetAtp, erreursConversion) > 0
                                        || XmlDecimalReader.LireOuDefaut(XNodeDureeAccExtDetAtp, erreursConversion) > 0
                                        || XmlDecimalReader.LireOuDefaut(XNodeDureeAccIntDetAtp, erreursConversion) > 0
                                        || XmlDecimalReader.LireOuDefaut(XNodeDureeEvalExtDetAtp, erreursConversion) > 0
                                        || XmlDecimalReader.LireOuDefaut(XNodeDureeEvalIntDetAtp, erreursConversion) > 0
                                        || XmlDecimalReader.LireOuDefaut(XNodeDureeSfiDetAtp, erreursConversion) > 0)
                                    {
                                        indErreurSaisieTypeCout = true;
                                    }
                                    if (indErreurSaisieTypeCout)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        if (dureeForExt > 0)
                                        {
                                            fraisDRs.Add(new FraisDR
                                            {
                                                SousNatureFraisE = SousNatureFraisEnum.CoutsPedagogiques,
                                                IdModule = (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie,
                                                MontantDemande = dureeForExt * tauxcproFExt,
                                                MontantDemandeRemboursement = dureeForExt * tauxcproFExt,
                                                NatureFrais = "Pedagogique",
                                                TauxTva = indEligibleTva ? Convert.ToDecimal(0.2) : 0
                                            });
                                            AttestationDR attestationDR = new AttestationDR
                                            {
                                                DateDebut = (null != XNodeDatDebDetAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebDetAtp.InnerText)) : null,
                                                DateFin = (null != XNodeDatDebFinAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebFinAtp.InnerText)) : null,
                                                Duree = dureeForExt,
                                                Id = new Guid(),
                                                IdModule = (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie
                                            };
                                            attestationDRs.Add(attestationDR);
                                        }
                                        if (dureeBilanPos > 0)
                                        {
                                            fraisDRs.Add(new FraisDR
                                            {
                                                SousNatureFraisE = dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.BilanDePositionnement : SousNatureFraisEnum.NbHBilan,
                                                IdModule = id_moduleBilanPos > 0 ? (int)id_moduleBilanPos : (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie,
                                                MontantDemande = dureeBilanPos * (tauxcproBilan > 0 ? tauxcproBilan : tauxcproFExt),
                                                MontantDemandeRemboursement = dureeBilanPos * (tauxcproBilan > 0 ? tauxcproBilan : tauxcproFExt),
                                                NatureFrais = "Pedagogique",
                                                TauxTva = indEligibleTva ? Convert.ToDecimal(0.2) : 0
                                            });
                                            AttestationDR attestationDR = new AttestationDR
                                            {
                                                DateDebut = (null != XNodeDatDebDetAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebDetAtp.InnerText)) : null,
                                                DateFin = (null != XNodeDatDebFinAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebFinAtp.InnerText)) : null,
                                                Duree = dureeBilanPos,
                                                Id = new Guid(),
                                                IdModule = id_moduleBilanPos > 0 ? (int)id_moduleBilanPos : (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie
                                            };
                                            attestationDRs.Add(attestationDR);
                                        }
                                        if (!attestationDRs.Any() && dureeForExt == 0 && dureeBilanPos == 0)
                                        {
                                            attestationDRs.Add(new AttestationDR
                                            {
                                                DateDebut = (null != XNodeDatDebDetAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebDetAtp.InnerText)) : null,
                                                DateFin = (null != XNodeDatDebFinAtp) ? DateOnly.FromDateTime(Convert.ToDateTime(XNodeDatDebFinAtp.InnerText)) : null,
                                                Duree = 0,
                                                Id = new Guid(),
                                                IdModule = (int)id_moduleFExt,
                                                IdSalarie = (int)id_salarie
                                            });
                                        }
                                    }

                                    #endregion Alimentation des classes

                                    XNodeDetailAtpPro = XNodeDetailAtpPro.NextSibling;

                                    if (XNodeDetailAtpPro == null || XNodeDetailAtpPro.Name != AtpXmlTag.DetailAtpPro.ToTagName())
                                        XNodeDetailAtpPro = null;
                                }
                                if (indErreurSaisieTypeCout)
                                {
                                    eDI_DOSSIER.Anomalie = "Il ne faut remplir que les durées de la formation externe et du bilan.";
                                }
                                Financement? financement = null;
                                if (XNodeDetailCoutsReels != null)
                                {

                                    XmlNode? XNodeResteACharge = XNodeDetailCoutsReels.SelectSingleNode(StagiaireXmlTag.ResteACharge.ToTagName());
                                    if (XNodeResteACharge != null && XNodeResteACharge.InnerText != "")
                                    {
                                        financement = new Financement { ModePriseEnChargeResteE = (ResteChargeContributionEnum)int.Parse(XNodeResteACharge.InnerText) };
                                    }
                                    fraisDRs.AddRange(_financialImportService.GetFraisCoutsReelsATP(XNodeDetailCoutsReels, id_module_ppal, id_salarie, indEligibleTva, dispositif, erreursConversion));
                                    indRAC = true;
                                }
                                if (erreursConversion.Count > 0)
                                {
                                    // Les erreurs de conversion numérique sont conservées dans l'anomalie : le dossier n'est pas envoyé
                                    if (!string.IsNullOrEmpty(eDI_DOSSIER.Anomalie))
                                    {
                                        erreursConversion.Insert(0, eDI_DOSSIER.Anomalie);
                                    }
                                    eDI_DOSSIER.Anomalie = string.Join(" | ", erreursConversion);
                                    _logService.WriteLog($"KO : valeur(s) numérique(s) invalide(s) dans le fichier {sftpChemin} (dossier {eDI_DOSSIER.RefDossierEtt}) : {eDI_DOSSIER.Anomalie}");
                                }
                                if (string.IsNullOrEmpty(eDI_DOSSIER.Anomalie))
                                {
                                    var atpGroupees = attestationDRs.GroupBy(x => new { x.IdModule, x.IdSalarie })
                                  .Select(x => new AttestationDR
                                  {
                                      Duree = x.Sum(e => e.Duree),
                                      DateDebut = x.Min(e => e.DateDebut),
                                      DateFin = x.Max(e => e.DateFin),
                                      Id = x.First().Id,
                                      IdSalarie = x.First().IdSalarie,
                                      IdModule = x.First().IdModule
                                  }).ToList();
                                    var fraisGroupes = fraisDRs.GroupBy(x => new { x.IdModule, x.IdSalarie, x.SousNatureFraisE })
                                       .Select(x => new FraisDR
                                       {
                                           MontantDemande = x.Sum(e => e.MontantDemande),
                                           MontantDemandeRemboursement = x.Sum(e => e.MontantDemandeRemboursement),
                                           SousNatureFraisE = x.First().SousNatureFraisE,
                                           NatureFrais = x.First().NatureFrais,
                                           TauxTva = x.First().TauxTva,
                                           IdSalarie = x.First().IdSalarie,
                                           IdModule = x.First().IdModule
                                       }).ToList();
                                    _contextImportEDI.Add(eDI_DOSSIER);
                                    _contextImportEDI.SaveChanges();
                                    DemandeRemboursement demandeRemboursement = new DemandeRemboursement
                                    {
                                        Frais = fraisGroupes,
                                        EtablissementPrincipal = etablissementPrincipal,
                                        Attestations = atpGroupees,
                                        IdDossier = disDossier.Id,
                                        Id = eDI_DOSSIER.Id.ToString(),
                                        Code = disDossier.IdExterne,
                                        Reference = (null != XNodeReferenceAtp) ? XNodeReferenceAtp.InnerText : null,
                                        DispositifE = dispositif,
                                        IdGuhDossier = disDossier.IdOrgSiteAffecte,
                                        Commentaire = (null != XNodeCommentaireAtp) ? XNodeCommentaireAtp.InnerText : null,
                                        AvecSimplificationAdministrative = "Fichier",
                                        IndHaveRAC = indRAC
                                    };
                                    if (financement != null)
                                        demandeRemboursement.Financement = financement;
                                    if (demandeRemboursement.VerifierChampsObligatoires(out sMessage))
                                    {
                                        var jSonEnvoye = JsonConvert.SerializeObject(demandeRemboursement);
                                        var retour = _apiMessage.CallAsync(jSonEnvoye, Core.Models.MessageApiEndpoint.Remboursement, Core.Models.MessageApiMethod.Post).GetAwaiter().GetResult();
                                        eDI_DOSSIER.JsonDrenvoye = jSonEnvoye;
                                        uid = retour.Uid;
                                        sMessage = retour.Message;
                                        eDI_DOSSIER.DateEnvoi = DateTime.Now;
                                        if (!string.IsNullOrEmpty(uid))
                                            eDI_DOSSIER.UidCodeDr = uid;
                                        else
                                            eDI_DOSSIER.Anomalie = sMessage;
                                    }
                                    else
                                    {
                                        eDI_DOSSIER.Anomalie = sMessage;
                                    }
                                }
                            }
                            #region Enregistrement dans Sor

                            #endregion
                        }
                        else
                        {
                            eDI_DOSSIER.Anomalie = "Le numéro du contrat est introuvable.";
                        }
                        _contextImportEDI.Update(eDI_DOSSIER);
                        _contextImportEDI.SaveChanges();
                    }
                    //}

                    #endregion Alimentation des classes

                    XNodeAtpContrat = XNodeAtpContrat.NextSibling;

                    if (XNodeAtpContrat == null)
                        XNodeAtpContrat = null;
                    else if (XNodeAtpContrat.Name != AtpXmlTag.AtpContrat.ToTagName())
                        XNodeAtpContrat = null;
                }

                #endregion Atp contrat			

                #endregion Récupération des valeurs par transmition                             
            }
            catch (Exception)
            {
                _logService.WriteLog("Erreur lors du traitement du fichier : " + sftpChemin);
                //_logService.WriteLog("KO" + " : " + exc.Message + ((null != exc.StackTrace) ? ("\n" + exc.StackTrace) : ""), false);
                //// Ecriture dans le fichier de retour
                //if (!moElementBalisesXML.AlimenterXML(ref XdocOutput, ref Contenus, "", "", "", "Erreur technique lors de l'intégration : Dossier rejeté", typeDossier))
                //{
                //    _logService.WriteLog("Erreur sur CreateBaliseContenus pour le fichier " + sftpChemin + "\n Appel à moElementBalisesXML.Element_Contenu pour le stagiaire " +
                //        "0");
                //    return false;
                //}
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lit et intègre unitairement un dossier 
        /// </summary>
        /// <param name="dossierSor"></param>
    }
}