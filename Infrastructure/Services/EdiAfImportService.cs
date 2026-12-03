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
    public sealed class EdiAfImportService : IEdiAfImportService
    {
        private readonly ImportEdiContext _contextImportEDI;
        private readonly ILogEdiImportFichierRepository _logFichierRepository;
        private readonly IMessageApiClient _apiMessage;
        private readonly ILogService _logService;
        private readonly IEdiSalarieXmlMapper _salarieXmlMapper;
        private readonly IEdiFinancialImportService _financialImportService;
        private List<TranscodageCsp> tRANSCODAGE_CSPs = [];
        private List<TranscodageNaturecontrat> tRANSCODAGE_NATURECONTRATs = [];
        private List<TranscodageModalitepedagogique> tRANSCODAGE_MODALITEPEDAGOGIQUEs = [];
        private List<TranscodageTypeformation> tRANSCODAGE_TYPEFORMATIONS = [];
        private List<TranscodageObjectifof> tRANSCODAGE_OBJECTIFOFs = [];
        private List<TranscodageObjectifformation> tRANSCODAGE_OBJECTIFFORMATIONs = [];
        private List<TranscodageNiveaucertification> tRANSCODAGE_NIVEAUCERTIFICATIONs = [];
        private List<TranscodageTypeQualification> transcodageTypeQualifications = [];

        public EdiAfImportService(
            ImportEdiContext contextImportEDI,
            IMessageApiClient apiMessage,
            ILogService logService,
            IEdiSalarieXmlMapper salarieXmlMapper,
            IEdiFinancialImportService financialImportService,
            ILogEdiImportFichierRepository logFichierRepository)
        {
            _contextImportEDI = contextImportEDI;
            _logFichierRepository = logFichierRepository;
            _apiMessage = apiMessage;
            _logService = logService;
            _salarieXmlMapper = salarieXmlMapper;
            _financialImportService = financialImportService;
        }

        public void LoadReferenceData()
        {
            tRANSCODAGE_CSPs = _contextImportEDI.TranscodageCsps.ToList();
            tRANSCODAGE_NATURECONTRATs = _contextImportEDI.TranscodageNaturecontrats.ToList();
            tRANSCODAGE_MODALITEPEDAGOGIQUEs = _contextImportEDI.TranscodageModalitepedagogiques.ToList();
            tRANSCODAGE_TYPEFORMATIONS = _contextImportEDI.TranscodageTypeformations.ToList();
            tRANSCODAGE_OBJECTIFOFs = _contextImportEDI.TranscodageObjectifofs.ToList();
            tRANSCODAGE_OBJECTIFFORMATIONs = _contextImportEDI.TranscodageObjectifformations.ToList();
            tRANSCODAGE_NIVEAUCERTIFICATIONs = _contextImportEDI.TranscodageNiveaucertifications.ToList();
            transcodageTypeQualifications = _contextImportEDI.TranscodageTypeQualifications.ToList();
            _contextImportEDI.TranscodageOfInactifs.ToList();
        }

        public bool Process(XmlNode nodePec, SiretEtablissementDto? siretAdhDto, string siretEtabPpal, string siretOfPpal, 
            bool ofInactif, bool ofInactifInsee, string typeDossier, string adherent, string sFileName, string sftpChemin, ref string sirenEmetteur)
        {
            try
            {
                ActionFormationDto actionFormation;
                Employeur? employeur = null;
                string? sMessage;
                // Erreurs de conversion numérique (montants / durées invalides), exploitées avant l'envoi du dossier
                var erreursConversion = new List<string>();
                string typeDossierStagiaire = "";
                string sRefEtt = "";
                string? uid = null;

                XmlNode? XNodeReferenceEtt = nodePec.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName());
                if (XNodeReferenceEtt is null)
                {
                    _logService.WriteLog($"Référence ETT absente dans le dossier {sFileName}.");
                    return false;
                }

                if (_contextImportEDI.EdiDossiers.Any(x => x.RefDossierEtt == XNodeReferenceEtt.InnerText
                                                    && x.TypeDossier == typeDossier && x.IdImportFichierNavigation != null && x.IdImportFichierNavigation.NomFichier != null && x.IdImportFichierNavigation.NomFichier.Contains(sFileName)
                                                    && !string.IsNullOrEmpty(x.UidCode)))
                {
                    return true;
                }
                #region Récupèration des valeurs par transmition

                // Récupération des valeurs via Xpath
                #region MetierAF
                XmlNode?
                    XNodeDuree = nodePec.SelectSingleNode(DossierXmlTag.DureeD.ToTagName()),
                    XNodeTypFormation = nodePec.SelectSingleNode(DossierXmlTag.TypFormation.ToTagName()),
                    XNodeDateDebut = nodePec.SelectSingleNode(DossierXmlTag.DateDebut.ToTagName()),
                    XNodeDateFin = nodePec.SelectSingleNode(DossierXmlTag.DateFin.ToTagName()),
                    XNodeIntitForm = nodePec.SelectSingleNode(DossierXmlTag.IntituleFormation.ToTagName()),
                    XNodeIndFacDir = nodePec.SelectSingleNode(DossierXmlTag.IndFactureDirecte.ToTagName()),
                    XNodeRegimeTVA = nodePec.SelectSingleNode(DossierXmlTag.RegimeTvaOf.ToTagName()),
                    XNodeMtCpFormD = nodePec.SelectSingleNode(DossierXmlTag.MtCpFormationD.ToTagName()),
                    XNodeMtFraisFormD = nodePec.SelectSingleNode(DossierXmlTag.MtFraisFormateurD.ToTagName()),
                    XNodeMtFraisDiversD = nodePec.SelectSingleNode(DossierXmlTag.MtFraisDiversD.ToTagName()),
                    XNodeMtSalaireFormateur = nodePec.SelectSingleNode(DossierXmlTag.MtSalaireFormateurD.ToTagName()),
                    XNodeCommentaireD = nodePec.SelectSingleNode(DossierXmlTag.CommentaireD.ToTagName()),
                    XNodeModalitePedagogique = nodePec.SelectSingleNode(DossierXmlTag.ModalitePedagogique.ToTagName()),
                    XNodeTypeFormation = nodePec.SelectSingleNode(DossierXmlTag.TypeFormation.ToTagName()),
                    XNodeDureeFOAD = nodePec.SelectSingleNode(DossierXmlTag.DureeFOAD.ToTagName()),
                    XNodeQualificationVisee = nodePec.SelectSingleNode(DossierXmlTag.QualificationVisee.ToTagName()),
                    XNodeCertifiant = nodePec.SelectSingleNode(DossierXmlTag.Certifiant.ToTagName()),
                    XNodeRNCP = nodePec.SelectSingleNode(DossierXmlTag.RNCP.ToTagName()),
                    XNodeFormacode = nodePec.SelectSingleNode(DossierXmlTag.Formacode.ToTagName()),
                    XNodeDomaine = nodePec.SelectSingleNode(DossierXmlTag.Domaine.ToTagName()),
                    XNodeNiveauVise = nodePec.SelectSingleNode(DossierXmlTag.NiveauVise.ToTagName()),
                    XNodeObjectifOf = nodePec.SelectSingleNode(DossierXmlTag.ObjectifOf.ToTagName()),
                    XNodeObjectifFormation = nodePec.SelectSingleNode(DossierXmlTag.ObjectifFormation.ToTagName());
                #endregion MetierAF

                #region Adresse Lieu de formation
                XmlNode? XNodeAdresseLF = nodePec.SelectSingleNode(PrestataireXmlTag.AdresseLieuFormation.ToTagName());
                XmlNode? XNodeCplAdr1LF = XNodeAdresseLF?.SelectSingleNode(AdresseXmlTag.CplAdr1.ToTagName()),
                    XNodeCplAdr2LF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.CplAdr2.ToTagName()) : null,
                    XNodeNumVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.NumVoie.ToTagName()) : null,
                    XNodeBisTerLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.BisTer.ToTagName()) : null,
                    XNodeTypeVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.TypVoie.ToTagName()) : null,
                    XNodeNomVoieLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.NomVoie.ToTagName()) : null,
                    XNodeCPLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.CP.ToTagName()) : null,
                    XNodeVilleLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.Ville.ToTagName()) : null,
                    XNodePaysLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.Pays.ToTagName()) : null,
                    XNodeMentionPartLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.MentionPart.ToTagName()) : null,
                    XNodeLocalisationLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.Localisation.ToTagName()) : null,
                    XNodeCommentaireLF = (null != XNodeAdresseLF) ? XNodeAdresseLF.SelectSingleNode(AdresseXmlTag.CommentaireA.ToTagName()) : null;
                #endregion Adresse (Prestataire)

                #region Adhérent
                XmlNode? XNodeAdherent = nodePec.SelectSingleNode(DossierXmlTag.Adherent.ToTagName());
                if (XNodeAdherent == null)
                    _logService.WriteLog("KO : La balise Adhérent est absente dans le fichier " + sFileName);
                XmlNode? XNodeSiretA = (null != XNodeAdherent) ? XNodeAdherent.SelectSingleNode(AdherentXmlTag.SiretA.ToTagName()) : null;
                #endregion Adhérent                

                #region Contact
                XmlNode? XNodeContact = nodePec.SelectSingleNode(DossierXmlTag.Contact.ToTagName());
                XmlNode? XNodeNomC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.NomC.ToTagName()) : null;
                XmlNode? XNodePrenomC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.PrenomC.ToTagName()) : null;
                XmlNode? XNodeMail = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.Mail.ToTagName()) : null;
                XmlNode? XNodeCiviliteC = (null != XNodeContact) ? XNodeContact.SelectSingleNode(ContactXmlTag.CiviliteC.ToTagName()) : null;
                #endregion Contact

                #region Adresse (ETT)
                XmlNode? XNodeAdresseA = (null != XNodeAdherent) ? XNodeAdherent.SelectSingleNode(AdherentXmlTag.AdresseA.ToTagName()) : null;
                XmlNode? XNodeCplAdr1E = null,
                    XNodeCplAdr2E = null,
                    XNodeNumVoieE = null,
                    XNodeBisTerE = null,
                    XNodeTypeVoieE = null,
                    XNodeNomVoieE = null,
                    XNodeCPE = null,
                    XNodeVilleE = null,
                    XNodePaysE = null,
                    XNodeMentionPartE = null,
                    XNodeLocalisationE = null,
                    XNodeCommentaireAE = null;
                if (XNodeAdresseA != null)
                {
                    XNodeCplAdr1E = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CplAdr1.ToTagName());
                    XNodeCplAdr2E = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CplAdr2.ToTagName());
                    XNodeNumVoieE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.NumVoie.ToTagName());
                    XNodeBisTerE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.BisTer.ToTagName());
                    XNodeTypeVoieE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.TypVoie.ToTagName());
                    XNodeNomVoieE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.NomVoie.ToTagName());
                    XNodeCPE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CP.ToTagName());
                    XNodeVilleE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.Ville.ToTagName());
                    XNodePaysE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.Pays.ToTagName());
                    XNodeMentionPartE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.MentionPart.ToTagName());
                    XNodeLocalisationE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.Localisation.ToTagName());
                    XNodeCommentaireAE = XNodeAdresseA.SelectSingleNode(AdresseXmlTag.CommentaireA.ToTagName());
                }
                #endregion Adresse (ETT)

                #region Prestataire
                XmlNode? XNodePrestataire = nodePec.SelectSingleNode(DossierXmlTag.Prestataire.ToTagName());
                XmlNode? XNodeSiretP = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.SiretP.ToTagName());
                XmlNode? XNodeLibLong = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.LibLong.ToTagName());
                XmlNode? XNodeNomCommercial = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.NomCommercial.ToTagName());
                XmlNode? XNodeNumeroActivite = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.NumeroActivite.ToTagName());
                XmlNode? XNodeCommentaireP = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.CommentaireP.ToTagName());

                #endregion Prestataire

                #region Adresse (Prestataire)
                XmlNode? XNodeAdresseP = XNodePrestataire?.SelectSingleNode(PrestataireXmlTag.AdresseP.ToTagName());
                XmlNode? XNodeCplAdr1P = XNodeAdresseP?.SelectSingleNode(AdresseXmlTag.CplAdr1.ToTagName()),
                    XNodeCplAdr2P = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.CplAdr2.ToTagName()) : null,
                    XNodeNumVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.NumVoie.ToTagName()) : null,
                    XNodeBisTerP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.BisTer.ToTagName()) : null,
                    XNodeTypeVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.TypVoie.ToTagName()) : null,
                    XNodeNomVoieP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.NomVoie.ToTagName()) : null,
                    XNodeCPP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.CP.ToTagName()) : null,
                    XNodeVilleP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.Ville.ToTagName()) : null,
                    XNodePaysP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.Pays.ToTagName()) : null,
                    XNodeMentionPartP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.MentionPart.ToTagName()) : null,
                    XNodeLocalisationP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.Localisation.ToTagName()) : null,
                    XNodeCommentaireAP = (null != XNodeAdresseP) ? XNodeAdresseP.SelectSingleNode(AdresseXmlTag.CommentaireA.ToTagName()) : null;
                #endregion Adresse (Prestataire)

                #region Stagiaire
                XmlNode? XNodeStagiaire = null;
                switch (typeDossier)
                {
                    case var __caseTag when __caseTag == FileTypeTag.DossierPlan.ToTagName():
                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiairePec.ToTagName());
                        typeDossierStagiaire = DossierXmlTag.StagiairePec.ToTagName();
                        break;
                    case var __caseTag when __caseTag == FileTypeTag.DossierFpe.ToTagName():
                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiaireFpe.ToTagName());
                        typeDossierStagiaire = DossierXmlTag.StagiaireFpe.ToTagName();
                        break;
                    case var __caseTag when __caseTag == FileTypeTag.DossierFspiCdii.ToTagName():
                        XNodeStagiaire = nodePec.SelectSingleNode(DossierXmlTag.StagiaireFspiCDII.ToTagName());
                        typeDossierStagiaire = DossierXmlTag.StagiaireFspiCDII.ToTagName();
                        break;
                    default: break;
                }
                if (XNodeStagiaire == null)
                {
                    _logService.WriteLog("KO : La balise Stagiaire est absente dans le fichier " + sFileName);
                    sRefEtt = XNodeReferenceEtt != null ? XNodeReferenceEtt.InnerText : "";
                    sMessage = "La balise Stagiaire est absente";
                }
                #endregion Stagiaire               

                // Alimentation des classes               

                #region stagiaires
                TypePublicEnum typePublic = TypePublicEnum.Interimaire;
                decimal dureeFormation = XmlDecimalReader.LireOuDefaut(XNodeDuree, erreursConversion);
                DateTime? dateDebut = XNodeDateDebut != null ? Convert.ToDateTime(XNodeDateDebut.InnerText) : null;
                DateTime? dateFin = XNodeDateFin != null ? Convert.ToDateTime(XNodeDateFin.InnerText) : null;
                List<Salarie> salaries = _salarieXmlMapper.GetListeStagiairesFromBalise(XNodeStagiaire, typeDossierStagiaire, dureeFormation, dateDebut ?? new DateTime(), dateFin ?? new DateTime(), ref typePublic, tRANSCODAGE_CSPs, tRANSCODAGE_NATURECONTRATs, tRANSCODAGE_NIVEAUCERTIFICATIONs);

                #region Frais salaries
                List<Frais> fraisPedagogiquesTousSalaries = salaries.SelectMany(x => x.FraisPedagogiques, (x, frais) => new { x, frais }).Select(x => x.frais).ToList();
                // si pas de CP dans les balises stagiaires, chercher au niveau du dossier
                if (fraisPedagogiquesTousSalaries.Sum(x => x.Montant) == 0)
                {
                    var montantCPDossier = XmlDecimalReader.LireOuDefaut(XNodeMtCpFormD, erreursConversion);
                    montantCPDossier += XmlDecimalReader.LireOuDefaut(XNodeMtFraisFormD, erreursConversion);
                    montantCPDossier += XmlDecimalReader.LireOuDefaut(XNodeMtSalaireFormateur, erreursConversion);
                    if (montantCPDossier > 0)
                    {
                        foreach (Salarie salarie in salaries)
                        {
                            if (salarie.FraisPedagogiques.Any())
                            {
                                salarie.FraisPedagogiques.First().Montant = montantCPDossier / salaries.Count();
                            }
                            else
                            {
                                salarie.FraisPedagogiques.Add(
                                    new Frais
                                    {
                                        ModeE = ModeFraisNatureEnum.Pedagogique,
                                        BaseCalculE = BaseCalculEnum.Montant,
                                        Montant = montantCPDossier / salaries.Count(),
                                        Quantite = 1,
                                        NatureE = NatureFraisEnum.Pedagogique
                                    });
                            }
                        }
                        fraisPedagogiquesTousSalaries = salaries.SelectMany(x => x.FraisPedagogiques, (x, frais) => new { x, frais }).Select(x => x.frais).ToList();
                    }
                }
                if (!salaries.Select(x => x.FraisAnnexesSalarie.Where(y => y.Montant > 0 && y.NatureE == NatureFraisEnum.Divers)).Any()
                    && XNodeMtFraisDiversD != null && !string.IsNullOrEmpty(XNodeMtFraisDiversD.InnerXml))
                {
                    var montantDiversDossier = XmlDecimalReader.LireOuDefaut(XNodeMtFraisDiversD, erreursConversion, utiliserInnerXml: true);
                    if (montantDiversDossier > 0)
                    {
                        foreach (Salarie salarie in salaries)
                        {
                            if (salarie.FraisAnnexesSalarie.Any(x => x.NatureE == NatureFraisEnum.Divers))
                            {
                                salarie.FraisAnnexesSalarie.First(x => x.NatureE == NatureFraisEnum.Divers).Montant = montantDiversDossier / salaries.Count();
                            }
                            else
                            {
                                salarie.FraisAnnexesSalarie.Add(
                                    new Frais
                                    {
                                        ModeE = ModeFraisNatureEnum.Annexe,
                                        BaseCalculE = BaseCalculEnum.Montant,
                                        Montant = montantDiversDossier / salaries.Count(),
                                        Quantite = 1,
                                        NatureE = NatureFraisEnum.Divers
                                    });
                            }
                        }
                    }
                }
                List<Frais> fraisAnnexesTousSalaries = salaries.SelectMany(x => x.FraisAnnexesSalarie, (x, frais) => new { x, frais }).Select(x => x.frais).ToList();
                #endregion Frais

                if (dureeFormation == 0)
                {
                    dureeFormation = salaries.Max(x => x.Duree ?? 0);
                }
                #endregion

                #region Adhérent
                if (XNodeSiretA != null)
                {
                    Adresse? adresseAdh = null;
                    EtablissementAdherent etablissementAdh;
                    Contact contact = new Contact
                    {
                        Nom = (XNodeNomC != null ? XNodeNomC.InnerText : "") + " ",
                        Prenom = (XNodePrenomC != null ? XNodePrenomC.InnerText : "") + " ",
                        Email = (XNodeMail != null ? XNodeMail.InnerText : "") + " "
                    };
                    if (XNodeAdresseA != null)
                    {
                        adresseAdh = new Adresse
                        {
                            Voie = (XNodeNumVoieE != null ? XNodeNumVoieE.InnerText : "") + " " +
                       (XNodeBisTerE != null ? XNodeBisTerE.InnerText : "") + " " +
                       (XNodeTypeVoieE != null ? XNodeTypeVoieE.InnerText : "") + " " +
                       (XNodeNomVoieE != null ? XNodeNomVoieE.InnerText : ""),
                            Complement = (XNodeCplAdr1E != null ? XNodeCplAdr1E.InnerText : "") + " " +
                       (XNodeCplAdr2E != null ? XNodeCplAdr2E.InnerText : ""),
                            MentionsSpeciales = XNodeMentionPartE != null ? XNodeMentionPartE.InnerText : null,
                            CodePostal = XNodeCPE != null ? XNodeCPE.InnerText : null,
                            Commune = XNodeVilleE != null ? XNodeVilleE.InnerText : null
                        };
                    }
                    else if (siretAdhDto != null && siretAdhDto.AdressesNouveauxSirets != null && siretAdhDto.AdressesNouveauxSirets.Any())
                    {
                        siretAdhDto.AdressesNouveauxSirets.TryGetValue(XNodeSiretA.InnerText, out adresseAdh);
                    }

                    if (adresseAdh != null)
                    {
                        etablissementAdh = new EtablissementAdherent
                        {
                            Siret = new Siret(XNodeSiretA.InnerText),
                            Adresse = adresseAdh,
                            Denomination = adherent,
                            Idcc = new Idcc("2378", null),
                            Naf = new Naf("7820Z", null)
                        };
                    }
                    else
                    {
                        etablissementAdh = new EtablissementAdherent
                        {
                            Siret = new Siret((siretAdhDto != null && siretAdhDto.AdressesNouveauxSirets != null
                                            && siretAdhDto.AdressesNouveauxSirets.ContainsKey(XNodeSiretA.InnerText)) ? siretEtabPpal : XNodeSiretA.InnerText),
                            Adresse = new Adresse(),
                            Denomination = adherent
                        };
                    }
                    etablissementAdh.EstInactif = (siretAdhDto != null && siretAdhDto.InactifEtablissements != null && siretAdhDto.InactifEtablissements.Contains(XNodeSiretA.InnerText));

                    employeur = new Employeur
                    {
                        Etablissement = etablissementAdh,
                        Contact = contact
                    };
                }
                #endregion Adhérent

                if (employeur is null)
                {
                    _logService.WriteLog($"Adhérent manquant dans le dossier {sFileName}.");
                    return false;
                }

                #region MetierAF


                actionFormation = new ActionFormationDto
                {
                    DispositifE = Model.Enums.DispositifEnum.AF,
                    SousDispositifE = typeDossier == FileTypeTag.DossierPlan.ToTagName() ? Model.Af.Enums.SousDispositifEnum.ActionStandard : Model.Af.Enums.SousDispositifEnum.AfFpe,
                    Employeur = employeur,
                    TypeDemandeE = Model.Enums.TypeDemandeEnum.DossierFormation,
                    TypePublicE = typePublic,
                    NiveauPermissionE = Model.Enums.NiveauPermissionEnum.Ecriture,
                    Intitule = (XNodeIntitForm != null) ? XNodeIntitForm.InnerText : "",
                    StatutE = Model.Enums.StatutEnum.EnCoursDeTransmission,
                    Commentaire = (XNodeCommentaireD != null) ? XNodeCommentaireD.InnerText : "",
                    Salaries = salaries,
                    AvecSimplificationAdministrative = "Fichier"
                };

                Financement financement = new Financement();
                if (typeDossier == FileTypeTag.DossierPlan.ToTagName())
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.Investissement;
                else if (typeDossier == FileTypeTag.DossierFpe.ToTagName())
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.FPE;
                if (typeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
                    financement.ModePriseEnChargeResteE = ResteChargeContributionEnum.FPE10PourcentCDII;
                actionFormation.Financement = financement;

                #endregion MetierAF 

                #region Module


                #region Metier OF
                Adresse adresseOF = new Adresse
                {
                    Voie = (XNodeNumVoieP != null ? XNodeNumVoieP.InnerText : "") + " " +
                   (XNodeBisTerP != null ? XNodeBisTerP.InnerText : "") + " " +
                   (XNodeTypeVoieP != null ? XNodeTypeVoieP.InnerText : "") + " " +
                   (XNodeNomVoieP != null ? XNodeNomVoieP.InnerText : ""),
                    Complement = (XNodeCplAdr1P != null ? XNodeCplAdr1P.InnerText : "") + " " +
                   (XNodeCplAdr2P != null ? XNodeCplAdr2P.InnerText : ""),
                    MentionsSpeciales = XNodeMentionPartP != null ? XNodeMentionPartP.InnerText : null,
                    CodePostal = XNodeCPP != null ? XNodeCPP.InnerText : null,
                    Commune = XNodeVilleP != null ? XNodeVilleP.InnerText : null
                };
                EtablissementPrestataire? etablissementOF = null;
                // Charger uniquement les données nécessaires
                if (XNodeSiretP is not null)
                {
                    var siretFromXml = XNodeSiretP.InnerText;
                    var siretFinal = _contextImportEDI.TranscodageOfInactifs
                        .Where(t => t.OfInactif == siretFromXml)
                        .Select(t => t.OfRemplacement)
                        .FirstOrDefault() ?? siretFromXml;

                    if (siretFinal.StartsWith("509432902"))
                    {
                        siretFinal = "50943290200625";
                    }
                    if (!string.IsNullOrEmpty(siretOfPpal))
                    {
                        siretFinal = siretOfPpal;
                    }
                    if (ofInactif)
                    {
                        if (ofInactifInsee)
                            actionFormation.Commentaire += "\n Siret OF déposé inactif " + siretFromXml;
                        else
                            actionFormation.Commentaire += "\n Siret OF déposé inactif " + siretFromXml + " : Actif à l’INSEE";
                    }
                    etablissementOF = new EtablissementPrestataire
                    {
                        Siret = new Siret(siretFinal),
                        Adresse = adresseOF,
                        Denomination = XNodeNomCommercial != null ? XNodeNomCommercial.InnerText : (XNodeLibLong != null ? XNodeLibLong.InnerText : ""),
                        EstInactifEtPrincipalInactif = ofInactif && string.IsNullOrEmpty(siretOfPpal)
                    };
                }


                #endregion Metier OF  

                Adresse adresseLF;
                if (XNodeAdresseLF != null)
                {
                    adresseLF = new Adresse
                    {
                        Voie = (XNodeNumVoieLF != null ? XNodeNumVoieLF.InnerText : "") + " " +
                       (XNodeBisTerLF != null ? XNodeBisTerLF.InnerText : "") + " " +
                       (XNodeTypeVoieLF != null ? XNodeTypeVoieLF.InnerText : "") + " " +
                       (XNodeNomVoieLF != null ? XNodeNomVoieLF.InnerText : ""),
                        Complement = (XNodeCplAdr1LF != null ? XNodeCplAdr1LF.InnerText : "") + " " +
                       (XNodeCplAdr2LF != null ? XNodeCplAdr2LF.InnerText : ""),
                        MentionsSpeciales = XNodeMentionPartLF != null ? XNodeMentionPartLF.InnerText : null,
                        CodePostal = XNodeCPLF != null ? XNodeCPLF.InnerText : null,
                        Commune = XNodeVilleLF != null ? XNodeVilleLF.InnerText : null
                    };
                }
                else
                {
                    adresseLF = adresseOF;
                }

                Model.Af.Models.Module module = new Model.Af.Models.Module
                {
                    TypeModuleE = XNodeTypFormation != null && XNodeTypFormation.InnerText == "1" ? TypeModuleEnum.Interne : TypeModuleEnum.Externe,
                    DateDebut = dateDebut != null ? DateOnly.FromDateTime(dateDebut ?? new DateTime()) : null,
                    DateFin = dateFin != null ? DateOnly.FromDateTime(dateFin ?? new DateTime()) : null,
                    AvecSubrogation = XNodeIndFacDir != null && XNodeIndFacDir.InnerText == "1",
                    Certifiant = XNodeCertifiant != null && XNodeCertifiant.InnerText == "1",
                    Duree = dureeFormation,
                    FraisAnnexesSalarie = _financialImportService.GetFraisByModule(fraisAnnexesTousSalaries),
                    FraisPedagogiques = _financialImportService.GetFraisByModule(fraisPedagogiquesTousSalaries),
                    Intitule = (XNodeIntitForm != null) ? XNodeIntitForm.InnerText : "",
                    Etablissement = etablissementOF,
                    LieuFormation = adresseLF,
                    DureeFoad = XmlDecimalReader.LireOuDefaut(XNodeDureeFOAD, erreursConversion)

                };
                if (XNodeRNCP != null && !string.IsNullOrEmpty(XNodeRNCP.InnerText))
                {
                    Rncp rncp = new Rncp(XNodeRNCP.InnerText, null);
                    module.Rncp = rncp;
                }
                if (XNodeFormacode != null && !string.IsNullOrEmpty(XNodeFormacode.InnerText))
                {
                    Formacode formacode = new Formacode(XNodeFormacode.InnerText, null);
                    if (XNodeDomaine != null && !string.IsNullOrEmpty(XNodeDomaine.InnerText))
                    {
                        formacode.Domaine = XNodeDomaine.InnerText;
                    }
                    module.Formacode = formacode;
                }
                var transcodageModalite = XNodeModalitePedagogique is null
                    ? null
                    : tRANSCODAGE_MODALITEPEDAGOGIQUEs.FirstOrDefault(x => x.IdTt.ToString() == XNodeModalitePedagogique.InnerText);
                if (transcodageModalite?.IdEnum is int modaliteId)
                {
                    module.ModalitePedagogiqueE = (ModalitePedagogiqueEnum)modaliteId;
                }
                else
                {
                    module.ModalitePedagogiqueE = ModalitePedagogiqueEnum.Presentielle;
                }

                var transcodageQualification = XNodeQualificationVisee is null
                    ? null
                    : transcodageTypeQualifications.FirstOrDefault(x => x.IdTt.ToString() == XNodeQualificationVisee.InnerText);
                if (transcodageQualification?.IdEnum is int qualificationId)
                {
                    module.TypeQualificationE = (TypeSanctionEnum)qualificationId;
                }
                else
                {
                    module.TypeQualificationE = TypeSanctionEnum.AttestationStage;
                }

                var transcodageTypeFormation = XNodeTypeFormation is null
                    ? null
                    : tRANSCODAGE_TYPEFORMATIONS.FirstOrDefault(x => x.IdTt.ToString() == XNodeTypeFormation.InnerText);
                if (transcodageTypeFormation?.IdEnum is int typeFormationId)
                {
                    module.TypeFormationE = (TypeFormationEnum)typeFormationId;
                }

                var transcodageObjectif = XNodeObjectifOf is null
                    ? null
                    : tRANSCODAGE_OBJECTIFOFs.FirstOrDefault(x => x.IdTt.ToString() == XNodeObjectifOf.InnerText);
                if (transcodageObjectif?.IdEnum is int objectifId)
                {
                    module.ObjectifPrestataireE = (ObjectifPrestataireEnum)objectifId;
                }

                var transcodageNiveau = XNodeNiveauVise is null
                    ? null
                    : tRANSCODAGE_NIVEAUCERTIFICATIONs.FirstOrDefault(x => x.IdTt.ToString() == XNodeNiveauVise.InnerText);
                if (transcodageNiveau?.IdEnum is int niveauId)
                {
                    module.NiveauCertificationViseeE = (NiveauDiplomeEnum)niveauId;
                }

                #region Formation
                Formation formation = new Formation
                {
                    Modules = new List<Model.Af.Models.Module> { module },
                    ReferenceFormationInterneEntreprise = (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : ""
                };
                if (XNodeObjectifFormation != null && XNodeObjectifFormation.InnerText != ""
                   && tRANSCODAGE_OBJECTIFFORMATIONs.Any(x => x.IdTt.ToString() == XNodeObjectifFormation.InnerText && x.IdEnum.HasValue))
                {
                    formation.ObjectifFormationE = (ObjectifFormationEnum)tRANSCODAGE_OBJECTIFFORMATIONs.First(x => x.IdTt.ToString() == XNodeObjectifFormation.InnerText && x.IdEnum.HasValue).IdEnum.GetValueOrDefault();
                }
                #endregion

                actionFormation.Formation = formation;

                #endregion

                #endregion Récupération des valeurs par transmition

                sRefEtt = "";
                sMessage = "";

                #region Enregistrement dans Sor
                EdiDossier eDI_DOSSIER;
                if (_contextImportEDI.EdiDossiers.Any(x => x.IdImportFichierNavigation != null && x.IdImportFichierNavigation.NomFichier == sftpChemin
                    && x.RefDossierEtt == ((XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "")
                    && x.TypeDossier == typeDossier
                    && string.IsNullOrEmpty(x.UidCode)))
                {
                    eDI_DOSSIER = _contextImportEDI.EdiDossiers
                    .Include(x => x.EdiStagiaires)
                    .Include(x => x.IdImportFichierNavigation)
                    .First(x => x.IdImportFichierNavigation != null && x.IdImportFichierNavigation.NomFichier == sftpChemin
                    && x.RefDossierEtt == ((XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "")
                    && x.TypeDossier == typeDossier
                    && string.IsNullOrEmpty(x.UidCode));
                    eDI_DOSSIER.Anomalie = null;
                    _contextImportEDI.Update(eDI_DOSSIER);
                }
                else
                {
                    eDI_DOSSIER = new EdiDossier
                    {
                        RefDossierEtt = (XNodeReferenceEtt != null) ? XNodeReferenceEtt.InnerText : "",
                        TypeDossier = typeDossier,
                        IdImportFichierNavigation = _logFichierRepository.GetOrCreate(sftpChemin),
                        DateCreation = DateTime.Now
                    };
                    List<EdiStagiaire> eDI_STAGIAIREs = new List<EdiStagiaire>();
                    foreach (Salarie salarie in actionFormation.Salaries)
                    {
                        eDI_STAGIAIREs.Add(new EdiStagiaire { RefStagiaireEtt = salarie.Matricule });
                    }
                    eDI_DOSSIER.EdiStagiaires = eDI_STAGIAIREs;
                    _contextImportEDI.Add(eDI_DOSSIER);
                }
                _contextImportEDI.SaveChanges();

                var champsObligatoiresOk = actionFormation.VerifierChampsObligatoires(out sMessage);
                if (erreursConversion.Count > 0 || !champsObligatoiresOk)
                {
                    // Les erreurs de conversion numérique sont conservées dans l'anomalie du dossier, qui n'est pas envoyé
                    var anomalies = new List<string>(erreursConversion);
                    if (!champsObligatoiresOk && !string.IsNullOrEmpty(sMessage))
                    {
                        anomalies.Add(sMessage);
                    }
                    sMessage = string.Join(" | ", anomalies);
                    if (erreursConversion.Count > 0)
                    {
                        _logService.WriteLog($"KO : valeur(s) numérique(s) invalide(s) dans le fichier {sFileName} (dossier {eDI_DOSSIER.RefDossierEtt}) : {sMessage}");
                    }
                    eDI_DOSSIER.Anomalie = sMessage;
                }
                else
                {
                    actionFormation.Id = eDI_DOSSIER.Id.ToString();
                    var jSonDossier = JsonConvert.SerializeObject(actionFormation);
                    var retour = _apiMessage.CallAsync(jSonDossier, Core.Models.MessageApiEndpoint.Formation, Core.Models.MessageApiMethod.Post).GetAwaiter().GetResult();
                    eDI_DOSSIER.JsonDossierEnvoye = jSonDossier;
                    uid = retour.Uid;
                    sMessage = retour.Message;
                    eDI_DOSSIER.DateEnvoi = DateTime.Now;
                    if (!string.IsNullOrEmpty(uid))
                        eDI_DOSSIER.UidCode = uid;
                    else
                        eDI_DOSSIER.Anomalie = sMessage;
                }
                _contextImportEDI.Update(eDI_DOSSIER);
                _contextImportEDI.SaveChanges();
                #endregion
            }
            catch (Exception)
            {
                _logService.WriteLog("Erreur lors du traitement du fichier : " + sftpChemin);
                return false;
            }
            return true;
        }
    }
}