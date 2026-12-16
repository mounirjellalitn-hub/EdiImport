using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Xml;

namespace EDIImportSOR.Infrastructure.Services;

/// <summary>
/// Reconciles the Message API delivery status of previously sent dossiers
/// and demandes de remboursement (DR) against the local EDI database.
/// </summary>
public sealed class EdiRecupUidService : IEdiRecupUidService
{
    private readonly IConfiguration _configuration;
    private readonly ImportEdiContext _contextImportEdi;
    private readonly ContextSorBackOffice _contextSorBackOffice;
    private readonly IXmlImportDocumentFactory _xmlImportDocumentFactory;
    private readonly ISftpService _sftpService;
    private readonly IMessageApiClient _messageApiClient;
    private readonly ILogService _logService;

    public EdiRecupUidService(
        IConfiguration configuration,
        ImportEdiContext contextImportEdi,
        ContextSorBackOffice contextSorBackOffice,
        IXmlImportDocumentFactory xmlImportDocumentFactory,
        ISftpService sftpService,
        IMessageApiClient messageApiClient,
        ILogService logService)
    {
        _configuration = configuration;
        _contextImportEdi = contextImportEdi;
        _contextSorBackOffice = contextSorBackOffice;
        _xmlImportDocumentFactory = xmlImportDocumentFactory;
        _sftpService = sftpService;
        _messageApiClient = messageApiClient;
        _logService = logService;
    }

    public bool RecuperationResultatsEnvoiDossier(EdiDossier ediDossier, out string anomalie)
    {
        anomalie = string.Empty;

        try
        {
            if (ediDossier.UidCode is null)
            {
                throw new InvalidOperationException("Le code UID du dossier est absent.");
            }

            var retour = _messageApiClient
                .CallAsync(ediDossier.UidCode, MessageApiEndpoint.Status, MessageApiMethod.Get)
                .GetAwaiter().GetResult();

            var numeroDossier = retour.NumeroDossier;
            anomalie = retour.Message ?? string.Empty;

            ediDossier.CodeDossierSor = numeroDossier;
            ediDossier.IndTraite = true;
            _contextImportEdi.Update(ediDossier);
            _contextImportEdi.SaveChanges();

            if (!string.IsNullOrEmpty(anomalie) && anomalie.Contains("CreateEtablissementAdherentIfNotExists"))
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
                _configuration.GetValue<string>("CheminReseau:CheminFichiersXMLExport") ?? string.Empty,
                _configuration.GetValue<string>("CheminReseau:cheminRepRetourFTP") ?? string.Empty);

            var dossiersToProcess = _contextImportEdi.EdiDossiers
                .Include(d => d.EdiStagiaires)
                .Include(d => d.IdImportFichierNavigation)
                .Where(x => (!x.IndTraiteDr.HasValue || !x.IndTraiteDr.Value)
                            && ((x.IndTraite.HasValue && x.IndTraite.Value)
                                || x.TypeDossier == Core.Xml.FileTypeTag.DossierPro.ToTagName()
                                || x.TypeDossier == Core.Xml.FileTypeTag.DossierCipi.ToTagName()
                                || x.TypeDossier == Core.Xml.FileTypeTag.DossierCdpi.ToTagName()))
                .OrderBy(x => x.IdImportFichierNavigation != null ? x.IdImportFichierNavigation.NomFichier : null)
                .ToList();

            if (!dossiersToProcess.Any())
            {
                return true;
            }

            var groupesParFichier = dossiersToProcess.GroupBy(d => d.IdImportFichierNavigation?.NomFichier);

            foreach (var groupe in groupesParFichier)
            {
                var dossierEdiFich = groupe.Key;
                if (dossierEdiFich is null)
                {
                    _logService.WriteLog("Nom de fichier absent pour un groupe de dossiers EDI.");
                    return false;
                }

                var fileName = dossierEdiFich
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
                if (contenu is null)
                {
                    _logService.WriteLog($"Document XML sans élément racine : {nomFichierComplet}");
                    return false;
                }
                var xmlModifie = false;
                var groupHasAnomaly = false;

                foreach (var ediDossier in groupe)
                {
                    string? codeDrSor = null;
                    var sMessageErr = string.Empty;

                    if (!string.IsNullOrEmpty(ediDossier.UidCodeDr))
                    {
                        var retour = _messageApiClient
                            .CallAsync(ediDossier.UidCodeDr, MessageApiEndpoint.Status, MessageApiMethod.Get)
                            .GetAwaiter().GetResult();
                        codeDrSor = retour.NumeroDossier;
                        sMessageErr = retour.Message ?? string.Empty;
                        ediDossier.CodeDrsor = codeDrSor;

                        if (!string.IsNullOrEmpty(codeDrSor))
                        {
                            sMessageErr = string.Empty;
                        }
                        else
                        {
                            var existe = (
                              from demande in _contextSorBackOffice.DisDossierDemandeRemboursementFrais
                              join dossier in _contextSorBackOffice.DisDossiers
                                  on demande.IdDossier equals dossier.Id
                              where dossier.IdExterne == ediDossier.CodeDossierSor
                              select demande.Id
                            ).Any();
                            if (existe)
                            {
                                ediDossier.CodeDrsor = ediDossier.RefDossierEtt;
                                sMessageErr = string.Empty;
                            }
                            else
                            {
                                ediDossier.Anomalie = sMessageErr;
                            }
                        }

                    }
                    else
                    {
                        sMessageErr = ediDossier.Anomalie ?? "Erreur de récupération du dossier.";
                    }

                    if (!string.IsNullOrEmpty(sMessageErr) || !string.IsNullOrEmpty(ediDossier.Anomalie))
                    {
                        groupHasAnomaly = true;
                    }

                    foreach (var stagiaire in ediDossier.EdiStagiaires)
                    {
                        if (ediDossier.TypeDossier is null)
                        {
                            _logService.WriteLog($"Type de dossier absent pour {ediDossier.RefDossierEtt}.");
                            return false;
                        }

                        if (!_xmlImportDocumentFactory.AlimenterXML(
                            ref xdocOutput,
                            ref contenu,
                            ediDossier.RefDossierEtt ?? string.Empty,
                            stagiaire.RefStagiaireEtt ?? string.Empty,
                            ediDossier.CodeDossierSor,
                            sMessageErr,
                            ediDossier.TypeDossier))
                        {
                            _logService.WriteLog(
                                $"Erreur sur CreateBaliseContenus pour le fichier {nomFichierComplet}\n" +
                                $"Appel à xmlImportDocumentFactory.AlimenterXML pour le dossier {ediDossier.RefDossierEtt}");
                            return false;
                        }

                        xmlModifie = true;
                    }
                }

                if (xmlModifie)
                {
                    xdocOutput.Save(nomFichierComplet);
                }

                var logFichier = _contextImportEdi.LogEdiImportFichiers
                    .FirstOrDefault(x => x.NomFichier == dossierEdiFich);

                if (groupHasAnomaly && !indSendIfAnomaly)
                {
                    _logService.WriteLog($"Upload SKIPPED pour {dossierEdiFich} car anomalies détectées dans les dossiers du fichier.");
                    _contextImportEdi.SaveChanges();
                    continue;
                }

                //var uploadOk = _sftpService.UploadFile(nomFichierComplet, dossierEdiFich);
                var uploadOk = _sftpService.UploadAndArchive(dossierEdiFich, nomFichierComplet);

                logFichier?.LogEdiImportEtapes.Add(new LogEdiImportEtape
                {
                    DateCreation = DateTime.Now,
                    NomEtape = NomEtapeEnum.EnvoiLog.ToString(),
                    StatutEtape = uploadOk ? StatutEtapeEnum.Completed.ToString() : StatutEtapeEnum.Failed.ToString()
                });

                if (uploadOk)
                {
                    foreach (var ediDossier in groupe)
                    {
                        ediDossier.IndTraiteDr = true;
                        _contextImportEdi.Update(ediDossier);
                    }

                    if (logFichier is not null)
                    {
                        var suiviFichier = _contextImportEdi.EdiSuiviFichiers.Local
                            .FirstOrDefault(x => x.IdImportFichier == logFichier.Id)
                            ?? _contextImportEdi.EdiSuiviFichiers
                                .FirstOrDefault(x => x.IdImportFichier == logFichier.Id);

                        if (suiviFichier is not null)
                        {
                            suiviFichier.IndFichierImporte = true;
                        }
                    }
                }
                else
                {
                    _logService.WriteLog($"Upload failed for {dossierEdiFich} (UploadFile returned false). IndTraiteDr not set.");
                }

                _contextImportEdi.SaveChanges();
            }

            return true;
        }
        catch (Exception ex)
        {
            _logService.WriteLog(ex.ToString());
            return false;
        }
    }
}