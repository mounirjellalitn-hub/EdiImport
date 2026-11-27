//using EDIImportSOR.Core.Interfaces;
//using EDIImportSOR.Core.Xml;
//using EDIImportSOR.Model;
//using EDIImportSOR.Model.Af.Enums;
//using EDIImportSOR.Model.Af.Models;
//using EDIImportSOR.Model.Contexts.EdiImport;
//using EDIImportSOR.Model.Contexts.Referentiel;
//using EDIImportSOR.Model.Contexts.SorAkto;
//using EDIImportSOR.Model.DR;
//using EDIImportSOR.Model.Enums;
//using EDIImportSOR.Model.Lov;
//using EDIImportSOR.Model.ValueObjects;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Newtonsoft.Json;
//using System.IO.Compression;
//using System.Xml;


//namespace EDIImportSOR.Infrastructure.Services
//{
//    public sealed class EdiDrImportService : IEdiDrImportService
//    {
//        private readonly ImportEdiContext _contextImportEDI;
//        private readonly ContextSorBackOffice _contextSorAkto;
//        private readonly IMessageApiClient _apiMessage;
//        private readonly ILogService _logService;
//        private readonly IEdiRecupUidService _recupUidService;
//        private readonly IEdiFinancialImportService _financialImportService;

//        public EdiDrImportService(
//            ImportEdiContext contextImportEDI,
//            ContextSorBackOffice contextSorAkto,
//            IMessageApiClient apiMessage,
//            ILogService logService,
//            IEdiRecupUidService recupUidService,
//            IEdiFinancialImportService financialImportService)
//        {
//            _contextImportEDI = contextImportEDI;
//            _contextSorAkto = contextSorAkto;
//            _apiMessage = apiMessage;
//            _logService = logService;
//            _recupUidService = recupUidService;
//            _financialImportService = financialImportService;
//        }

//        public bool Process(XmlNode nodePec, string typeDossier, string sFileName, string sftpChemin)
//        {
//            try
//            {
//                var xmlData = ExtraireDataXml(nodePec, typeDossier);

//                var dossierEdi = RechercherDossierEdi(xmlData.RefEtt, sftpChemin);
//                if (dossierEdi == null)
//                    return true;

//                if (!TraiterAnomalieDossier(dossierEdi))
//                    return true;

//                var disDossier = RechercherDisDossier(dossierEdi);
//                if (disDossier == null)
//                    return false;

//                if (!new string[] { "2608AF033986",
//"2608AF033990","2608AF033993","2608AF034053","2608AF034056","2608AF034225","2608AF034233","2608AF034311","2608AF034416","2608AF034452","2608AF034453","2608AF036464","2608AF038003","2608AF038016","2608AF038153",
//"2608AF038387","2608AF038654","2608AF038656","2608AF040420","2608AF040434","2608AF040479","2608AF040693","2608AF040861","2608AF040863","2608AF040907","2608AF041260","2609AF001803","2609AF001854","2609AF001867",
//"2609AF001881","2609AF001903","2609AF001908","2609AF002101","2609AF002158","2609AF002190","2609AF002233","2609AF002238","2609AF004046","2609AF004108","2609AF004145","2609AF004178","2609AF005463","2609AF025129",
//"2609AF025240","2608AF034015","2608AF034023","2608AF034235","2608AF034237","2608AF034426","2608AF037954","2608AF037970","2608AF038002","2608AF038466","2608AF038603","2608AF038606","2608AF038713","2608AF040408",
//"2608AF040464","2608AF040475","2608AF040507","2608AF040587","2608AF040595","2608AF040631","2608AF040838","2608AF040887","2608AF040923","2608AF041240","2609AF001791","2609AF001940","2609AF001970","2609AF002134",
//"2609AF002208","2609AF002235","2609AF002240","2609AF002450","2609AF002643","2609AF004043","2609AF004098","2609AF004173","2609AF024991","2609AF024993","2609AF025284","2609AF032043","2608AF034025","2608AF034157",
//"2608AF034505","2608AF035615","2608AF037831","2608AF038237","2608AF038388","2608AF038676","2608AF038680","2608AF038687","2608AF040467","2608AF040564","2608AF040641","2608AF040740","2608AF040860","2608AF040888",
//"2609AF001868","2609AF001893","2609AF001895","2609AF002157","2609AF002256","2609AF004106","2609AF004114","2609AF004158","2609AF004210","2609AF004221","2609AF024948","2608AF034314","2608AF037953","2608AF038005",
//"2608AF038017","2608AF038183","2608AF038573","2608AF038575","2608AF040451","2608AF040465","2608AF040488","2608AF040557","2608AF040578","2608AF040656","2608AF040857","2608AF040889","2608AF040892","2608AF040959",
//"2609AF001860","2609AF001865","2609AF001927","2609AF002130","2609AF002143","2609AF002154","2609AF002234","2609AF002253","2609AF002451","2609AF004094","2609AF004101","2609AF004175","2609AF004176","2609AF004194",
//"2609AF005718","2609AF024981","2609AF025037","2609AF025127","2609AF032056","2608AF034227","2608AF034232","2608AF034329","2608AF034449","2608AF035620","2608AF038641","2608AF038684","2608AF038688","2608AF040391",
//"2608AF040439","2608AF040459","2608AF040474","2608AF040476","2608AF040480","2608AF040747","2608AF040790","2608AF040855","2608AF040952","2609AF001792","2609AF001794","2609AF001922","2609AF001969","2609AF002202",
//"2609AF002213","2609AF004076","2609AF004214","2609AF004267","2609AF005371","2609AF005571","2609AF032053","2608AF033987","2608AF034003","2608AF034055","2608AF034156","2608AF034325","2608AF034327","2608AF034339",
//"2608AF034351","2608AF037835","2608AF037956","2608AF038152","2608AF038264","2608AF038269","2608AF038544","2608AF038568","2608AF038679","2608AF040463","2608AF040466","2608AF040472","2608AF040482","2608AF040728",
//"2608AF040894","2608AF040910","2608AF040911","2609AF001802","2609AF001821","2609AF001870","2609AF001894","2609AF001942","2609AF002149","2609AF002212","2609AF002223","2609AF002369","2609AF004162","2609AF004272",
//"2609AF024974","2609AF024989","2609AF025307","2608AF033984","2608AF033994","2608AF033995","2608AF033996","2608AF034261","2608AF034283","2608AF037962","2608AF037964","2608AF038259","2608AF038685","2608AF040399",
//"2608AF040469","2608AF040556","2608AF040596","2608AF040704","2608AF040862","2608AF040870","2608AF040908","2608AF040909","2609AF001789","2609AF001859","2609AF001872","2609AF001901","2609AF002121","2609AF002128",
//"2609AF002140","2609AF002311","2609AF002758","2609AF004163","2609AF004224","2609AF004585","2609AF025170","2609AF025193","2608AF011732","2608AF034049","2608AF034155","2608AF034176","2608AF034230","2608AF034324",
//"2608AF034348","2608AF034373","2608AF037963","2608AF037972","2608AF038276","2608AF038502","2608AF038506","2608AF038619","2608AF038743","2608AF040389","2608AF040435","2608AF040458","2609AF001776","2609AF001797",
//"2609AF001798","2609AF001905","2609AF002110","2609AF002125","2609AF002131","2609AF002155","2609AF002245","2609AF002265","2609AF004030","2609AF004060","2609AF004107","2609AF004179","2609AF004211","2609AF004582",
//"2609AF024992","2609AF024995","2609AF025136", }.Contains(disDossier.IdExterne))
//                    return true;
//                //if (disDossier.DisDossierDemandeRemboursementFrais.Any())
//                //    return true;

//                var listFraisDR = TraiterFraisDR(nodePec, xmlData, disDossier, dossierEdi, typeDossier, out var attestationDRs);

//                var demandeRemboursement = ConstruireDemandeRemboursement(disDossier, dossierEdi, xmlData, listFraisDR, attestationDRs, typeDossier);

//                return EnvoyerDemandeRemboursement(demandeRemboursement, dossierEdi);
//            }
//            catch (Exception exc)
//            {
//                _logService.WriteLog($"Erreur lors du traitement du dossier : {exc.Message}");
//                return false;
//            }
//        }

//        private XmlData ExtraireDataXml(XmlNode nodePec, string typeDossier)
//        {
//            var refEtt = nodePec.SelectSingleNode(DossierXmlTag.ReferenceEtt.ToTagName())?.InnerText ?? "";
//            var stagiaireNode = ObtenirNoeudStagiaire(nodePec, typeDossier);
//            var indFacDir = nodePec.SelectSingleNode(DossierXmlTag.IndFactureDirecte.ToTagName());
//            var regimeTva = nodePec.SelectSingleNode(DossierXmlTag.RegimeTvaOf.ToTagName());
//            var mtCpForm = nodePec.SelectSingleNode(DossierXmlTag.MtCpFormationD.ToTagName());
//            var dateDebut = TryParseDate(nodePec.SelectSingleNode(DossierXmlTag.DateDebut.ToTagName()));
//            var dateFin = TryParseDate(nodePec.SelectSingleNode(DossierXmlTag.DateFin.ToTagName()));
//            var duree = TryParseDecimal(nodePec.SelectSingleNode(DossierXmlTag.DureeD.ToTagName()));
//            return new XmlData(
//                   refEtt,
//                   stagiaireNode,
//                   indFacDir,
//                   regimeTva,
//                   mtCpForm,
//                   dateDebut,
//                   dateFin,
//                   duree
//               );
//        }

//        private XmlNodeList? ObtenirNoeudStagiaire(XmlNode nodePec, string typeDossier)
//        {
//            string? stagiaireXPath;
//            if (typeDossier == FileTypeTag.DossierPlan.ToTagName())
//                stagiaireXPath = DossierXmlTag.StagiairePec.ToTagName();
//            else if (typeDossier == FileTypeTag.DossierFpe.ToTagName())
//                stagiaireXPath = DossierXmlTag.StagiaireFpe.ToTagName();
//            else if (typeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
//                stagiaireXPath = DossierXmlTag.StagiaireFspiCDII.ToTagName();
//            else
//                stagiaireXPath = null;
//            return stagiaireXPath != null ? nodePec.SelectNodes(stagiaireXPath) : null;
//        }

//        private EdiDossier? RechercherDossierEdi(string refEtt, string sftpChemin)
//        {
//            return _contextImportEDI.EdiDossiers
//                .Include(x => x.EdiStagiaires)
//                .Where(x => (!x.IndTraiteDr.HasValue || !x.IndTraiteDr.Value)
//                    && (x.TypeDossier == FileTypeTag.DossierPlan.ToTagName() || x.TypeDossier == FileTypeTag.DossierFpe.ToTagName() || x.TypeDossier == FileTypeTag.DossierFspiCdii.ToTagName())
//                    && string.IsNullOrEmpty(x.UidCodeDr)
//                    && x.RefDossierEtt == refEtt
//                    && x.NomFichier == sftpChemin)
//                .FirstOrDefault();
//        }

//        private bool TraiterAnomalieDossier(EdiDossier dossierEdi)
//        {
//            if (!string.IsNullOrEmpty(dossierEdi.Anomalie) && !dossierEdi.IndTraite.HasValue)
//            {
//                dossierEdi.IndTraite = true;
//                _contextImportEDI.Update(dossierEdi);
//                _contextImportEDI.SaveChanges();
//                return false;
//            }
//            return true;
//        }

//        private DisDossier? RechercherDisDossier(EdiDossier dossierEdi)
//        {
//            // Récupération du CodeDossierSor
//            if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
//            {
//                _recupUidService.RecuperationResultatsEnvoiDossier(dossierEdi, out _);

//                if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
//                {
//                    dossierEdi.CodeDossierSor = _contextSorAkto.DisDossiers
//                        .FirstOrDefault(x => x.IdWeb == $"EDI-{dossierEdi.Id}")?.IdExterne;
//                }
//            }

//            if (string.IsNullOrEmpty(dossierEdi.CodeDossierSor))
//                return null;

//            return _contextSorAkto.DisDossiers
//                .Where(x => x.IdExterne == dossierEdi.CodeDossierSor)
//                .Include(x => x.DisDossierStagiaires)
//                .Include(x => x.DisDossierModules)
//                .Include(x => x.DisDossierDemandeRemboursementFrais)
//                .FirstOrDefault();
//        }       
//        private List<FraisDR> TraiterFraisDR(XmlNode nodePec, XmlData xmlData, DisDossier disDossier, EdiDossier dossierEdi, string typeDossier, out List<AttestationDR> attestationDRs)
//        {
//            int idModule = Convert.ToInt32(disDossier.DisDossierModules.FirstOrDefault()?.Id ?? 0);
//            var listFraisDR = _financialImportService.GetListeFraisDRFromBaliseStagiaire(xmlData.StagiaireNode, typeDossier, disDossier, idModule, dossierEdi.EdiStagiaires.ToList(), out attestationDRs);

//            _financialImportService.TraiterMontantCp(nodePec, listFraisDR, disDossier, idModule);
//            _financialImportService.RemplirDatesAttestation(
//                attestationDRs,
//                xmlData.DateDebut,
//                xmlData.DateFin,
//                xmlData.Duree);

//            return listFraisDR;
//        }

//        private DemandeRemboursement ConstruireDemandeRemboursement(DisDossier disDossier, EdiDossier dossierEdi, XmlData xmlData, List<FraisDR> listFraisDR, List<AttestationDR> attestationDRs, string typeDossier)
//        {
//            var siret = ObtenerSiretEtablissement(disDossier);

//            return new DemandeRemboursement
//            {
//                EtablissementPrincipal = new EtablissementDR
//                {
//                    IdEtablissement = disDossier.IdAdhEtablissementDossier ?? 0,
//                    Siret = siret
//                },
//                Attestations = attestationDRs,
//                IdDossier = disDossier.Id,
//                Id = dossierEdi.Id.ToString() + "-DR2",
//                Frais = listFraisDR,
//                Code = dossierEdi.CodeDossierSor,
//                Reference = xmlData.RefEtt,
//                DispositifE = DispositifEnum.AF,
//                IdGuhDossier = typeDossier == FileTypeTag.DossierPlan.ToTagName() ? disDossier.IdOrgSiteAffecte : 587,
//                AvecSimplificationAdministrative = "Fichier"
//            };
//        }

//        private string ObtenerSiretEtablissement(DisDossier disDossier)
//        {
//            return _contextSorAkto.AdhEtablissements
//                .Include(a => a.IdEntrepriseNavigation)
//                .Where(a => a.Id == disDossier.IdAdhEtablissementDossier)
//                .Select(a => a.IdEntrepriseNavigation.Siren + a.Nic)
//                .FirstOrDefault() ?? "";
//        }

//        private bool EnvoyerDemandeRemboursement(DemandeRemboursement demandeRemboursement, EdiDossier dossierEdi)
//        {
//            if (!demandeRemboursement.VerifierChampsObligatoires(out var sMessage))
//            {
//                dossierEdi.Anomalie = sMessage;
//                dossierEdi.IndTraite = true;
//                _contextImportEDI.Update(dossierEdi);
//                _contextImportEDI.SaveChanges();
//                return true;
//            }

//            var jSonDR = JsonConvert.SerializeObject(demandeRemboursement);
//            var retour = _apiMessage.CallAsync(jSonDR, Core.Models.MessageApiEndpoint.Remboursement, Core.Models.MessageApiMethod.Post).GetAwaiter().GetResult();

//            dossierEdi.JsonDrenvoye = jSonDR;
//            dossierEdi.DateEnvoiDr = DateTime.Now;
//            dossierEdi.IndTraite = true;

//            if (!string.IsNullOrEmpty(retour.Uid))
//                dossierEdi.UidCodeDr = retour.Uid;
//            else if (!string.IsNullOrEmpty(retour.Message))
//                dossierEdi.Anomalie = retour.Message;

//            _contextImportEDI.Update(dossierEdi);
//            _contextImportEDI.SaveChanges();

//            return true;
//        }

//        private DateOnly? TryParseDate(XmlNode? node)
//        {
//            if (node == null || string.IsNullOrEmpty(node.InnerText))
//                return null;

//            return DateTime.TryParse(node.InnerText, out var result) ? DateOnly.FromDateTime(result) : null;
//        }

//        private decimal? TryParseDecimal(XmlNode? node)
//        {
//            if (node == null || string.IsNullOrEmpty(node.InnerText))
//                return null;

//            return decimal.TryParse(node.InnerText.Replace(".", ","), out var result) ? result : null;
//        }
//    }
//}