using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.Enums;
using EDIImportSOR.Services;
using EDIImportSOR.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;
using System.Xml;


namespace EDIImportSOR.Service
{
    internal class EDIImportRecupUidService : IEDIImportRecupUidService
    {
        private readonly IXmlPathsProvider _xmlPathsProvider;
        private readonly ImportEdiContext _contextImportEDI;
        private readonly ContextSorBackOffice _contextSorBackOffice;
        private readonly IXmlImportService _xmlElementService;
        private readonly IUtilsService _utilsService;
        private readonly ISftpClientFactory _sftpClientFactory;
        private readonly ISftpClientOperations _sftpClientOperations;
        private readonly IMessageApiClient _apiMessage;
        private readonly ILogService _logService;

        public EDIImportRecupUidService(
            ImportEdiContext contextImportEDI,
            ContextSorBackOffice contextSorBackOffice,
            IXmlImportService xmlElementService,
            IUtilsService utilsService,
            ISftpClientFactory sftpClientFactory,
            ISftpClientOperations sftpClientOperations,
            IXmlPathsProvider xmlPathsProvider,
            IMessageApiClient apiMessage,
            ILogService logService)
        {
            _contextImportEDI = contextImportEDI;
            _contextSorBackOffice = contextSorBackOffice;
            _xmlElementService = xmlElementService;
            _utilsService = utilsService;
            _sftpClientFactory = sftpClientFactory;
            _sftpClientOperations = sftpClientOperations;
            _xmlPathsProvider = xmlPathsProvider;
            _apiMessage = apiMessage;
            _logService = logService;
        }

        #region Methodes
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool RecuperationResultatsEnvoiDossier(EdiDossier ediDossier, out string anomalie)
        {
            anomalie = string.Empty;

            try
            {
                var retour = _apiMessage.CallAsync(ediDossier.UidCode, MessageApiEndpoint.Status, MessageApiMethod.Get).GetAwaiter().GetResult();
                var numeroDossier = retour.NumeroDossier;
                anomalie = retour.Message ?? string.Empty;

                ediDossier.CodeDossierSor = numeroDossier;
                ediDossier.IndTraite = true;
                _contextImportEDI.Update(ediDossier);
                _contextImportEDI.SaveChanges();

                if (!string.IsNullOrEmpty(anomalie) &&
                    anomalie.Contains("CreateEtablissementAdherentIfNotExists"))
                {
                    anomalie = "Une erreur s'est produite lors de la création de l'établissement";
                }

                return !string.IsNullOrEmpty(numeroDossier);
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                anomalie = ex.Message;
                return false;
            }
        }

        public bool RecuperationResultatsEnvoiDR(bool indSendIfAnomaly)
        {
            try
            {
                var cheminRepRetourFTP = Path.Combine(
                    _xmlPathsProvider.CheminFichiersXMLExport,
                    _xmlPathsProvider.CheminRepRetourFTP);

                var dossiersToProcess = _contextImportEDI.EdiDossiers
                    .Include(d => d.EdiStagiaires)
                    .Where(x => (!x.IndTraiteDr.HasValue || !x.IndTraiteDr.Value)
                                && ((x.IndTraite.HasValue && x.IndTraite.Value)
                                    || x.TypeDossier == Constants.DossierPro
                                    || x.TypeDossier == Constants.DossierCipi
                                    || x.TypeDossier == Constants.DossierCdpi))
                    .OrderBy(x => x.NomFichier)
                    .ToList();

                if (!dossiersToProcess.Any())
                    return true;

                using var sftp = _sftpClientFactory.CreateClient();
                sftp.Connect();

                try
                {
                    var groupesParFichier = dossiersToProcess.GroupBy(d => d.NomFichier);

                    foreach (var groupe in groupesParFichier)
                    {
                        var dossierEdiFich = groupe.Key;
                        string fileName = dossierEdiFich
                            .ToLowerInvariant()
                            .Replace(".xml", ".log")
                            .Split('/').Last();
                        var nomFichierComplet = Path.Combine(cheminRepRetourFTP, fileName);

                        if (!File.Exists(nomFichierComplet))
                        {
                            _logService.WriteLog($"Fichier introuvable : {nomFichierComplet} pour NomFichier = {dossierEdiFich}");
                            continue;
                        }

                        var xdocOutput = new XmlDocument();
                        xdocOutput.Load(nomFichierComplet);
                        var contenu = xdocOutput.DocumentElement;
                        bool xmlModifie = false;

                        // flag => si au moins un dossier du groupe a une anomalie, on ne doit PAS envoyer le .log et on ne mettra pas IndTraiteDr
                        bool groupHasAnomaly = false;

                        // Traiter chaque dossier lié au même fichier
                        foreach (var ediDossier in groupe)
                        {
                            string? codeDrSor = null;
                            string sMessageErr = string.Empty;

                            if (!string.IsNullOrEmpty(ediDossier.UidCodeDr))
                            {
                                var retour = _apiMessage.CallAsync(ediDossier.UidCodeDr, MessageApiEndpoint.Status, MessageApiMethod.Get)
                                    .GetAwaiter().GetResult();
                                codeDrSor = retour.NumeroDossier;
                                sMessageErr = retour.Message ?? string.Empty;
                                ediDossier.CodeDrsor = codeDrSor;

                                if (!string.IsNullOrEmpty(codeDrSor))
                                {
                                    sMessageErr = string.Empty;
                                }
                                else if (_contextSorBackOffice.DisDossiers
                                            .Where(x => x.IdExterne == ediDossier.CodeDossierSor)
                                            .Include(x => x.DisDossierDemandeRemboursementFrais)
                                            .Select(x => x.DisDossierDemandeRemboursementFrais)
                                            .Any())
                                {
                                    ediDossier.CodeDrsor = ediDossier.RefDossierEtt;
                                    sMessageErr = string.Empty;
                                }
                                else
                                {
                                    ediDossier.Anomalie = sMessageErr;
                                }
                            }
                            else
                            {
                                sMessageErr = ediDossier.Anomalie ?? "Erreur de récupération du dossier.";
                            }

                            // Si le dossier a une anomalie (existante ou trouvée), marquer le groupe
                            if (!string.IsNullOrEmpty(sMessageErr) || !string.IsNullOrEmpty(ediDossier.Anomalie))
                            {
                                groupHasAnomaly = true;
                            }

                            // Alimenter le XML pour les stagiaires du dossier (réutilise le même XmlDocument)
                            foreach (var stagiaire in ediDossier.EdiStagiaires)
                            {
                                if (!_xmlElementService.AlimenterXML(
                                    ref xdocOutput,
                                    ref contenu,
                                    ediDossier.RefDossierEtt,
                                    stagiaire.RefStagiaireEtt,
                                    ediDossier.CodeDossierSor,
                                    sMessageErr,
                                    ediDossier.TypeDossier))
                                {
                                    _logService.WriteLog(
                                        $"Erreur sur CreateBaliseContenus pour le fichier {nomFichierComplet}\n" +
                                        $"Appel à xmlElementService.AlimenterXML pour le dossier {ediDossier.RefDossierEtt}");
                                    return false;
                                }

                                xmlModifie = true;
                            }

                            // NOTE: on NE positionne PAS IndTraiteDr ici — on le fera après avoir examiné toutes les anomalies du groupe
                        }

                        // Sauvegarder le XML une seule fois si modifié
                        if (xmlModifie)
                        {
                            xdocOutput.Save(nomFichierComplet);
                        }

                        // Mettre à jour le log (recherche par égalité de nom de fichier)
                        var logFichier = _contextImportEDI.LogEdiImportFichiers
                            .FirstOrDefault(x => x.NomFichier == dossierEdiFich);

                        // Si le groupe contient au moins une anomalie, on n'envoie PAS le fichier sur le SFTP et on n'update pas IndTraiteDr
                        if (groupHasAnomaly && !indSendIfAnomaly)
                        {
                            _logService.WriteLog($"Upload SKIPPED pour {dossierEdiFich} car anomalies détectées dans les dossiers du fichier.");
                            //if (logFichier != null)
                            //{
                            //    logFichier.LogEdiImportEtapes.Add(new LogEdiImportEtape
                            //    {
                            //        DateCreation = DateTime.Now,
                            //        NomEtape = NomEtapeEnum.EnvoiLog.ToString(),
                            //        StatutEtape = StatutEtapeEnum.Failed.ToString() // marque failed / skipped
                            //    });
                            //}

                            // Sauvegarder les modifications sur CodeDrsor / Anomalie éventuelle (mais pas IndTraiteDr)
                            _contextImportEDI.SaveChanges();
                            // Ne pas continuer l'upload pour ce fichier : passer au suivant
                            continue;
                        }

                        // Aucun anomaly dans le groupe -> on effectue l'upload puis on marque IndTraiteDr = true pour tous les dossiers du groupe
                        bool uploadOk = _sftpClientOperations.UploadAndArchive(sftp, dossierEdiFich, nomFichierComplet);

                        if (logFichier != null)
                        {
                            logFichier.LogEdiImportEtapes.Add(new LogEdiImportEtape
                            {
                                DateCreation = DateTime.Now,
                                NomEtape = NomEtapeEnum.EnvoiLog.ToString(),
                                StatutEtape = uploadOk ? StatutEtapeEnum.Completed.ToString() : StatutEtapeEnum.Failed.ToString()
                            });
                        }

                        // marquer IndTraiteDr = true seulement si upload réussi
                        if (uploadOk)
                        {
                            foreach (var ediDossier in groupe)
                            {
                                ediDossier.IndTraiteDr = true;
                                _contextImportEDI.Update(ediDossier);
                            }
                        }
                        else
                        {
                            _logService.WriteLog($"Upload failed for {dossierEdiFich} (GenFilesEttFtp returned false). IndTraiteDr not set.");
                        }

                        _contextImportEDI.SaveChanges();
                    }
                }
                finally
                {
                    if (sftp.IsConnected)
                        sftp.Disconnect();
                }

                return true;
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.ToString());
                return false;
            }
        }

        #endregion
    }
}