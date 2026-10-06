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
    public sealed class EdiDrImportService : IEdiDrImportService
    {
        private readonly ImportEdiContext _contextImportEDI;
        private readonly ContextSorBackOffice _contextSorAkto;
        private readonly IMessageApiClient _apiMessage;
        private readonly ILogService _logService;
        private readonly IEdiRecupUidService _recupUidService;
        private readonly IEdiFinancialImportService _financialImportService;

        public EdiDrImportService(
            ImportEdiContext contextImportEDI,
            ContextSorBackOffice contextSorAkto,
            IMessageApiClient apiMessage,
            ILogService logService,
            IEdiRecupUidService recupUidService,
            IEdiFinancialImportService financialImportService)
        {
            _contextImportEDI = contextImportEDI;
            _contextSorAkto = contextSorAkto;
            _apiMessage = apiMessage;
            _logService = logService;
            _recupUidService = recupUidService;
            _financialImportService = financialImportService;
        }

        public bool Process(XmlNode nodePec, string typeDossier, string sFileName, string sftpChemin)
        {
            try
            {
                var xmlData = ExtraireDataXml(nodePec, typeDossier);

                var dossierEdi = RechercherDossierEdi(xmlData.RefEtt, sftpChemin);
                if (dossierEdi == null)
                    return true;

                if (!TraiterAnomalieDossier(dossierEdi))
                    return true;

                var disDossier = RechercherDisDossier(dossierEdi);
                if (disDossier == null)
                    return false;

                if (disDossier.DisDossierDemandeRemboursementFrais.Any())
                    return true;

                var tauxTva = ObtenerTauxTva(disDossier);
                var listFraisDR = TraiterFraisDR(nodePec, xmlData, disDossier, dossierEdi, tauxTva, typeDossier, out var attestationDRs);

                var demandeRemboursement = ConstruireDemandeRemboursement(disDossier, dossierEdi, xmlData, listFraisDR, attestationDRs, typeDossier);

                return EnvoyerDemandeRemboursement(demandeRemboursement, dossierEdi);
            }
            catch (Exception exc)
            {
                _logService.WriteLog($"Erreur lors du traitement du dossier : {exc.Message}");
                return false;
            }
        }
       
        private XmlData ExtraireDataXml(XmlNode nodePec, string typeDossier)
        {
            var refEtt = nodePec.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName())?.InnerText ?? "";
            var stagiaireNode = ObtenirNoeudStagiaire(nodePec, typeDossier);
            var indFacDir = nodePec.SelectSingleNode(DossierXmlTag.IndFactureDirecte.ToTagName());
            var regimeTva = nodePec.SelectSingleNode(DossierXmlTag.RegimeTvaOf.ToTagName());
            var mtCpForm = nodePec.SelectSingleNode(DossierXmlTag.MtCpFormationD.ToTagName());
            var dateDebut = TryParseDate(nodePec.SelectSingleNode(DossierXmlTag.DateDebut.ToTagName()));
            var dateFin = TryParseDate(nodePec.SelectSingleNode(DossierXmlTag.DateFin.ToTagName()));
            var duree = TryParseDecimal(nodePec.SelectSingleNode(DossierXmlTag.DureeD.ToTagName()));
            return new XmlData(
                   refEtt,
                   stagiaireNode,
                   indFacDir,
                   regimeTva,
                   mtCpForm,
                   dateDebut,
                   dateFin,
                   duree
               );           
        }

        private XmlNodeList? ObtenirNoeudStagiaire(XmlNode nodePec, string typeDossier)
        {
            string? stagiaireXPath;
            if (typeDossier == FileTypeTag.DossierPlan.ToTagName())
                stagiaireXPath = DossierXmlTag.StagiairePec.ToTagName();
            else if (typeDossier == FileTypeTag.DossierFpe.ToTagName())
                stagiaireXPath = DossierXmlTag.StagiaireFpe.ToTagName();
            else if (typeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
                stagiaireXPath = DossierXmlTag.StagiaireFspiCDII.ToTagName();
            else
                stagiaireXPath = null;
            return stagiaireXPath != null ? nodePec.SelectNodes(stagiaireXPath) : null;
        }

        private EdiDossier? RechercherDossierEdi(string refEtt, string sftpChemin)
        {
            return _contextImportEDI.EdiDossiers
                .Include(x => x.EdiStagiaires)
                .Where(x => (!x.IndTraiteDr.HasValue || !x.IndTraiteDr.Value)
                    && (x.TypeDossier == FileTypeTag.DossierPlan.ToTagName() || x.TypeDossier == FileTypeTag.DossierFpe.ToTagName() || x.TypeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
                    && string.IsNullOrEmpty(x.UidCodeDr)
                    && x.RefDossierEtt == refEtt
                    && x.NomFichier == sftpChemin)
                .FirstOrDefault();
        }

        private bool TraiterAnomalieDossier(EdiDossier dossierEdi)
        {
            if (!string.IsNullOrEmpty(dossierEdi.Anomalie) && !dossierEdi.IndTraite.HasValue)
            {
                dossierEdi.IndTraite = true;
                _contextImportEDI.Update(dossierEdi);
                _contextImportEDI.SaveChanges();
                return false;
            }            
            return true;
        }

        private DisDossier? RechercherDisDossier(EdiDossier dossierEdi)
        {
            // Récupération du CodeDossierSor
            if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
            {
                _recupUidService.RecuperationResultatsEnvoiDossier(dossierEdi, out _);

                if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
                {
                    dossierEdi.CodeDossierSor = _contextSorAkto.DisDossiers
                        .FirstOrDefault(x => x.IdWeb == $"EDI-{dossierEdi.Id}")?.IdExterne;
                }
            }

            if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
                return null;

            return _contextSorAkto.DisDossiers
                .Where(x => x.IdExterne == dossierEdi.CodeDossierSor)
                .Include(x => x.DisDossierStagiaires)
                .Include(x => x.DisDossierModules)
                .Include(x => x.DisDossierDemandeRemboursementFrais)
                .FirstOrDefault();
        }

        private decimal ObtenerTauxTva(DisDossier disDossier)
        {
            var taux = RechercherTauxTva(disDossier.IdAdhEtablissementDossier);

            if (taux == 0)
                taux = RechercherTauxTva(disDossier.IdAdhEtablissementPrincipal);

            return taux;
        }

        private decimal RechercherTauxTva(int? idEtablissement)
        {
            if (!idEtablissement.HasValue)
                return 0;

            return (from adh in _contextSorAkto.AdhEtablissements
                    join tva in _contextSorAkto.RefTauxTvas on adh.IdTauxTva equals tva.Id
                    where adh.Id == idEtablissement
                    select (tva.Taux ?? 0) / 100m)
                .FirstOrDefault();
        }

        private List<FraisDR> TraiterFraisDR(XmlNode nodePec, XmlData xmlData, DisDossier disDossier, EdiDossier dossierEdi, decimal tauxTva, string typeDossier, out List<AttestationDR> attestationDRs)
        {
            int idModule = Convert.ToInt32(disDossier.DisDossierModules.FirstOrDefault()?.Id ?? 0);
            var listFraisDR = _financialImportService.GetListeFraisDRFromBaliseStagiaire(xmlData.StagiaireNode, tauxTva, typeDossier, disDossier, idModule, dossierEdi.EdiStagiaires.ToList(), out attestationDRs);

            _financialImportService.TraiterMontantCp(nodePec, listFraisDR, disDossier, tauxTva, idModule);
            _financialImportService.RemplirDatesAttestation(
                attestationDRs,
                xmlData.DateDebut,
                xmlData.DateFin,
                xmlData.Duree);

            return listFraisDR;
        }

        private DemandeRemboursement ConstruireDemandeRemboursement(DisDossier disDossier, EdiDossier dossierEdi, XmlData xmlData, List<FraisDR> listFraisDR, List<AttestationDR> attestationDRs, string typeDossier)
        {
            var siret = ObtenerSiretEtablissement(disDossier);

            return new DemandeRemboursement
            {
                EtablissementPrincipal = new EtablissementDR
                {
                    IdEtablissement = disDossier.IdAdhEtablissementDossier ?? 0,
                    Siret = siret
                },
                Attestations = attestationDRs,
                IdDossier = disDossier.Id,
                Id = dossierEdi.Id.ToString(),
                Frais = listFraisDR,
                Code = dossierEdi.CodeDossierSor,
                Reference = xmlData.RefEtt,
                DispositifE = DispositifEnum.AF,
                IdGuhDossier = typeDossier == FileTypeTag.DossierPlan.ToTagName() ? disDossier.IdOrgSiteAffecte : 587,
                AvecSimplificationAdministrative = "Fichier"
            };
        }

        private string ObtenerSiretEtablissement(DisDossier disDossier)
        {
            return _contextSorAkto.AdhEtablissements
                .Include(a => a.IdEntrepriseNavigation)
                .Where(a => a.Id == disDossier.IdAdhEtablissementDossier)
                .Select(a => a.IdEntrepriseNavigation.Siren + a.Nic)
                .FirstOrDefault() ?? "";
        }

        private bool EnvoyerDemandeRemboursement(DemandeRemboursement demandeRemboursement, EdiDossier dossierEdi)
        {
            if (!demandeRemboursement.VerifierChampsObligatoires(out var sMessage))
            {
                dossierEdi.Anomalie = sMessage;
                dossierEdi.IndTraite = true;
                _contextImportEDI.Update(dossierEdi);
                _contextImportEDI.SaveChanges();
                return true;
            }

            var jSonDR = JsonConvert.SerializeObject(demandeRemboursement);
            var retour = _apiMessage.CallAsync(jSonDR, Core.Models.MessageApiEndpoint.Remboursement, Core.Models.MessageApiMethod.Post).GetAwaiter().GetResult();

            dossierEdi.JsonDrenvoye = jSonDR;
            dossierEdi.DateEnvoiDr = DateTime.Now;
            dossierEdi.IndTraite = true;

            if (!string.IsNullOrEmpty(retour.Uid))
                dossierEdi.UidCodeDr = retour.Uid;
            else if (!string.IsNullOrEmpty(retour.Message))
                dossierEdi.Anomalie = retour.Message;

            _contextImportEDI.Update(dossierEdi);
            _contextImportEDI.SaveChanges();

            return true;
        }

        private DateOnly? TryParseDate(XmlNode? node)
        {
            if (node == null || string.IsNullOrEmpty(node.InnerText))
                return null;

            return DateTime.TryParse(node.InnerText, out var result) ? DateOnly.FromDateTime(result) : null;
        }

        private decimal? TryParseDecimal(XmlNode? node)
        {
            if (node == null || string.IsNullOrEmpty(node.InnerText))
                return null;

            return decimal.TryParse(node.InnerText.Replace(".", ","), out var result) ? result : null;
        }

        /// <summary>
        /// Lit et intègre unitairement un dossier 
        /// </summary>
        /// <param name="dossierSor"></param>
        // DTO pour clarifier les données extraites
        private record XmlData(
            string RefEtt,
            XmlNodeList? StagiaireNode,
            XmlNode? IndFacDir,
            XmlNode? RegimeTva,
            XmlNode? MtCpForm,
            DateOnly? DateDebut,
            DateOnly? DateFin,
            decimal? Duree);
    }
}
