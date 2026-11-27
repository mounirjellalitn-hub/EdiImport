using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Xml;


namespace EDIImportSOR.Infrastructure.Services
{
    public sealed class EdiExportQueryService : IEdiExportQueryService
    {
        private readonly ContextSorBackOffice _contextSorAkto;
        private readonly ImportEdiContext _contextEdiImport;
        private readonly ILogService _logService;
        private readonly ITextEncodingService _textEncodingService;

        public EdiExportQueryService(
            ContextSorBackOffice contextSorAkto,
            ImportEdiContext contextEdiImport,
            ILogService logService,
            ITextEncodingService textEncodingService)
        {
            _contextSorAkto = contextSorAkto;
            _contextEdiImport = contextEdiImport;
            _logService = logService;
            _textEncodingService = textEncodingService;
        }

        public List<CheminSftpExport> GetXmlExportPaths() => _contextEdiImport.CheminSftpExports
            .Where(x => x.IndActif == true && !string.IsNullOrEmpty(x.Siren) &&
                x.TypeFlux == TypeFluxEnum.EXPORT.ToString() &&
                (x.TypeFichier == TypeFichierEnum.XML.ToString() || x.TypeFichier == TypeFichierEnum.ZIP.ToString()))
            .ToList();

        public List<CheminSftpExport> GetXmlGroupExportPaths() => _contextEdiImport.CheminSftpExports
            .Where(x => x.IndActif == true && x.IdGroupe.HasValue &&
                x.TypeFichier == TypeFichierEnum.XML.ToString())
            .ToList();

        public List<CheminSftpExport> GetDatExportPaths() => _contextEdiImport.CheminSftpExports
            .Where(x => x.IndActif == true && !string.IsNullOrEmpty(x.Siren) &&
                x.TypeFlux == TypeFluxEnum.EXPORT.ToString() &&
                x.TypeFichier == TypeFichierEnum.DAT.ToString())
            .ToList();

        public List<EdiDossierExport> GetDossierExportEDIs(List<string?> sirenList)
        {
            try
            {
                //faire un distinct ?               
                List<EdiDossierExport> listAExporter = (from dossier in _contextSorAkto.DisDossiers
                                                        join adh in _contextSorAkto.AdhEtablissements on dossier.IdAdhEtablissementDossier equals adh.Id
                                                        join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                                        join mdl in _contextSorAkto.DisDossierModules on dossier.Id equals mdl.IdDossier
                                                        join stg in _contextSorAkto.DisDossierStagiaires on dossier.Id equals stg.IdDossier
                                                        join ind in _contextSorAkto.IndIndividuAdhEtablissements on stg.IdIndividuAdhEtablissement equals ind.Id
                                                        //join reg in _contextSorAkto.dISREGLEMENT on new { stg.IDINDIVIDUADHETABLISSEMENT, mdl.Id } equals new { reg.IDINDIVIDUADHETABLISSEMENT, reg.IDDOSSIERMODULE }
                                                        join reg in _contextSorAkto.DisReglements on ind.Id equals reg.IdIndividuAdhEtablissement
                                                        join pai in _contextSorAkto.DisPaiements on reg.IdPaiement equals pai.Id
                                                        where dossier.IdSource == 38 /*EDI TT*/ && dossier.IdTypeDossier == 1 && reg.IdDossierModule == mdl.Id
                                                        && reg.MontantHt > 0
                                                        && pai.DatePaiement.HasValue && pai.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10) && sirenList.Contains(ent.Siren)
                                                        select new EdiDossierExport()
                                                        {
                                                            ReferenceStagiaire = ind.Matricule,
                                                            IdIndividuAdhEtablissement = ind.Id,
                                                            DateRemboursement = pai.DatePaiement,
                                                            CommentRemb = pai.Commentaire,
                                                            NumVirement = pai.ReferencePaiement,
                                                            NomStagiaire = (stg.Nom ?? string.Empty).ToUpper(),
                                                            RefDossierEtt = mdl.Reference,
                                                            CodeDossierSor = dossier.IdExterne,
                                                            IntituleFormation = mdl.Libelle,
                                                            DateDeb = mdl.DateDebut,
                                                            DateFin = mdl.DateFin,
                                                            Siren = ent.Siren,
                                                            MontantRemb = reg.MontantHt,
                                                            IdEntreprise = ent.Id,
                                                            IdSupport = dossier.IdSupport,
                                                            IdNatureModule = mdl.IdNatureModule,
                                                            TypeDossier = new int?[] { 10, 113, 169, 4, 24, 73, 68, 168 }.Contains(dossier.IdSupport) ? FileTypeTag.DossierPlan.ToTagName()
                                                            : (new int?[] { 73, 25, 106 }.Contains(dossier.IdSupport) && mdl.IdNatureModule == 3 ? FileTypeTag.DossierFspiCdii.ToTagName()
                                                            : (new int?[] { 73, 25, 106 }.Contains(dossier.IdSupport) && mdl.IdNatureModule != 3 ? FileTypeTag.DossierFpe.ToTagName()
                                                            : ""))
                                                        }).ToList();
                listAExporter = GetDossierExportEDIGroupBy(listAExporter);
                var existingExports = _contextEdiImport.EdiDossierExports
                .Select(x => new { x.NumVirement, x.ReferenceAtp, x.DateRemboursement, x.RefDossierEtt, x.CodeDossierSor, x.Siren })
                .AsEnumerable()
                .ToHashSet();

                return listAExporter
                    .Where(s => !existingExports.Any(e =>
                        e.NumVirement == s.NumVirement &&
                        e.ReferenceAtp == s.ReferenceAtp &&
                        e.DateRemboursement == s.DateRemboursement &&
                        e.RefDossierEtt == s.RefDossierEtt &&
                        e.CodeDossierSor == s.CodeDossierSor &&
                        e.Siren == s.Siren))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return new List<EdiDossierExport>();
            }
        }

        public List<EdiDossierExport> GetATPExportEDIs(List<string?> sirenList)
        {
            try
            {
                List<EdiDossierExport> listAExporter = (from dr in _contextSorAkto.DisDemandeRemboursementFrais
                                                        join ddr in _contextSorAkto.DisDossierDemandeRemboursementFrais on dr.Id equals ddr.IdDemandeRemboursementFrais
                                                        join dratp in _contextSorAkto.DisDemandeRemboursementFraisAttestations on dr.Id equals dratp.IdDemandeRemboursementFrais
                                                        join atp in _contextSorAkto.DisAttestations on dratp.IdAttestation equals atp.Id
                                                        join dossier in _contextSorAkto.DisDossiers on ddr.IdDossier equals dossier.Id
                                                        join adh in _contextSorAkto.AdhEtablissements on dossier.IdAdhEtablissementDossier equals adh.Id
                                                        join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                                        join mdl in _contextSorAkto.DisDossierModules on dossier.Id equals mdl.IdDossier
                                                        join stg in _contextSorAkto.DisDossierStagiaires on dossier.Id equals stg.IdDossier
                                                        join ind in _contextSorAkto.IndIndividuAdhEtablissements on stg.IdIndividuAdhEtablissement equals ind.Id
                                                        join drfct in _contextSorAkto.DisDemandeRemboursementFactures on dr.Id equals drfct.IdDemandeRemboursementFrais
                                                        join fct in _contextSorAkto.DisFactures on drfct.IdFacture equals fct.Id
                                                        join reg in _contextSorAkto.DisReglements on fct.Id equals reg.IdFacture
                                                        join pai in _contextSorAkto.DisPaiements on reg.IdPaiement equals pai.Id
                                                        where dr.IdSource == 38 && (dossier.IdTypeDossier == 2 || dossier.IdTypeDossier == 7)
                                                         && mdl.Id == reg.IdDossierModule && ddr.IdDossierModule == mdl.Id && atp.IdDossierModule == ddr.IdDossierModule
                                                        && reg.MontantHt > 0
                                                        && pai.DatePaiement.HasValue && pai.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10) && sirenList.Contains(ent.Siren)
                                                        select new EdiDossierExport()
                                                        {
                                                            ReferenceStagiaire = ind.Matricule,
                                                            IdIndividuAdhEtablissement = ind.Id,
                                                            DateRemboursement = pai.DatePaiement,
                                                            CommentRemb = pai.Commentaire,
                                                            NumVirement = pai.ReferencePaiement,
                                                            NomStagiaire = (stg.Nom ?? string.Empty).ToUpper(),
                                                            RefDossierEtt = mdl.Reference,
                                                            CodeDossierSor = dossier.IdExterne,
                                                            IntituleFormation = mdl.Libelle,
                                                            DateDeb = atp.DateDebut,
                                                            DateFin = atp.DateFin,
                                                            Duree = atp.Duree,
                                                            Siren = ent.Siren,
                                                            MontantRemb = reg.MontantHt,
                                                            IdEntreprise = ent.Id,
                                                            IdSupport = dossier.IdSupport,
                                                            IdNatureModule = mdl.IdNatureModule,
                                                            ReferenceAtp = dr.ReferenceExterne,
                                                            LibelleDRSor = dr.Libelle ?? "",
                                                            TypeDossier = FileTypeTag.DossierPro.ToTagName()
                                                        }).ToList();

                var existingExports = _contextEdiImport.EdiDossierExports
                .Select(x => new { x.NumVirement, x.ReferenceAtp, x.DateRemboursement, x.RefDossierEtt, x.CodeDossierSor, x.Siren })
                .AsEnumerable()
                .ToHashSet();

                return listAExporter
                    .Where(s => !existingExports.Any(e =>
                        e.NumVirement == s.NumVirement &&
                        e.ReferenceAtp == s.ReferenceAtp &&
                        e.DateRemboursement == s.DateRemboursement &&
                        e.RefDossierEtt == s.RefDossierEtt &&
                        e.CodeDossierSor == s.CodeDossierSor &&
                        e.Siren == s.Siren))
                    .ToList();

            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return new List<EdiDossierExport>();
            }

        }

        public List<EdiDossierExport> GetDossierExportEDIs(List<int?> idGroupList)
        {
            try
            {
                List<EdiDossierExport> listAExporter = (from dossier in _contextSorAkto.DisDossiers
                                                        join adh in _contextSorAkto.AdhEtablissements on dossier.IdAdhEtablissementDossier equals adh.Id
                                                        join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                                        join eta in (
                                                            // Première partie du UNION
                                                            (from agf in _contextSorAkto.AdhEtablissementGfs
                                                             join etaPpal in _contextSorAkto.AdhEtablissements
                                                                 on agf.IdEtablissement equals etaPpal.Id
                                                             where idGroupList.Contains(agf.IdGroupeFinancier) && etaPpal.Principal
                                                             join eta2 in _contextSorAkto.AdhEtablissements
                                                                 on etaPpal.IdEntreprise equals eta2.IdEntreprise
                                                             select new { IdEtablissement = eta2.Id, IdGroupe = agf.IdGroupeFinancier })
                                                            .Union(
                                                            // Deuxième partie du UNION
                                                            from agf in _contextSorAkto.AdhEtablissementGfs
                                                            join eta3 in _contextSorAkto.AdhEtablissements
                                                                on agf.IdEtablissement equals eta3.Id
                                                            where idGroupList.Contains(agf.IdGroupeFinancier)
                                                            select new { IdEtablissement = eta3.Id, IdGroupe = agf.IdGroupeFinancier })
                                                        ) on dossier.IdAdhEtablissementDossier equals eta.IdEtablissement
                                                        join mdl in _contextSorAkto.DisDossierModules on dossier.Id equals mdl.IdDossier
                                                        join stg in _contextSorAkto.DisDossierStagiaires on dossier.Id equals stg.IdDossier
                                                        join ind in _contextSorAkto.IndIndividuAdhEtablissements on stg.IdIndividuAdhEtablissement equals ind.Id
                                                        join reg in _contextSorAkto.DisReglements on ind.Id equals reg.IdIndividuAdhEtablissement
                                                        join pai in _contextSorAkto.DisPaiements on reg.IdPaiement equals pai.Id
                                                        where dossier.IdSource == 38 /*EDI TT*/ && dossier.IdTypeDossier == 1 && reg.IdDossierModule == mdl.Id
                                                        && reg.MontantHt > 0
                                                        && pai.DatePaiement.HasValue && pai.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10)
                                                        select new EdiDossierExport()
                                                        {
                                                            IdGroupe = eta.IdGroupe,
                                                            ReferenceStagiaire = ind.Matricule,
                                                            IdIndividuAdhEtablissement = ind.Id,
                                                            DateRemboursement = pai.DatePaiement,
                                                            CommentRemb = pai.Commentaire,
                                                            NumVirement = pai.ReferencePaiement,
                                                            NomStagiaire = (stg.Nom ?? string.Empty).ToUpper(),
                                                            RefDossierEtt = mdl.Reference,
                                                            CodeDossierSor = dossier.IdExterne,
                                                            IntituleFormation = mdl.Libelle,
                                                            DateDeb = mdl.DateDebut,
                                                            DateFin = mdl.DateFin,
                                                            Siren = ent.Siren,
                                                            MontantRemb = reg.MontantHt,
                                                            IdEntreprise = ent.Id,
                                                            IdSupport = dossier.IdSupport,
                                                            IdNatureModule = mdl.IdNatureModule,
                                                            TypeDossier = new int?[] { 10, 113, 169, 4, 24, 73, 68, 168 }.Contains(dossier.IdSupport) ? FileTypeTag.DossierPlan.ToTagName()
                                                            : (new int?[] { 73, 25, 106 }.Contains(dossier.IdSupport) && mdl.IdNatureModule == 3 ? FileTypeTag.DossierFspiCdii.ToTagName()
                                                            : (new int?[] { 73, 25, 106 }.Contains(dossier.IdSupport) && mdl.IdNatureModule != 3 ? FileTypeTag.DossierFpe.ToTagName()
                                                            : ""))
                                                        }).Distinct().ToList();
                listAExporter = GetDossierExportEDIGroupBy(listAExporter);
                var existingExports = _contextEdiImport.EdiDossierExports
                 .Select(x => new { x.NumVirement, x.ReferenceAtp, x.DateRemboursement, x.RefDossierEtt, x.CodeDossierSor, x.Siren })
                 .AsEnumerable()
                 .ToHashSet();
                //return listAExporter;
                return listAExporter
                    .Where(s => !existingExports.Any(e =>
                        e.NumVirement == s.NumVirement &&
                        e.ReferenceAtp == s.ReferenceAtp &&
                        e.DateRemboursement == s.DateRemboursement &&
                        e.RefDossierEtt == s.RefDossierEtt &&
                        e.CodeDossierSor == s.CodeDossierSor &&
                        e.Siren == s.Siren))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return new List<EdiDossierExport>();
            }
        }

        public List<EdiDossierExport> GetATPExportEDIs(List<int?> idGroupList)
        {
            try
            {
                List<EdiDossierExport> listAExporter = (from dr in _contextSorAkto.DisDemandeRemboursementFrais
                                                        join ddr in _contextSorAkto.DisDossierDemandeRemboursementFrais on dr.Id equals ddr.IdDemandeRemboursementFrais
                                                        join dratp in _contextSorAkto.DisDemandeRemboursementFraisAttestations on dr.Id equals dratp.IdDemandeRemboursementFrais
                                                        join atp in _contextSorAkto.DisAttestations on dratp.IdAttestation equals atp.Id
                                                        join dossier in _contextSorAkto.DisDossiers on ddr.IdDossier equals dossier.Id
                                                        join adh in _contextSorAkto.AdhEtablissements on dossier.IdAdhEtablissementDossier equals adh.Id
                                                        join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                                        join eta in (
                                                            // Première partie du UNION
                                                            (from agf in _contextSorAkto.AdhEtablissementGfs
                                                             join etaPpal in _contextSorAkto.AdhEtablissements on agf.IdEtablissement equals etaPpal.Id
                                                             where idGroupList.Contains(agf.IdGroupeFinancier) && etaPpal.Principal
                                                             join eta2 in _contextSorAkto.AdhEtablissements on etaPpal.IdEntreprise equals eta2.IdEntreprise
                                                             select new { IdEtablissement = eta2.Id, IdGroupe = agf.IdGroupeFinancier })
                                                            .Union(
                                                            // Deuxième partie du UNION
                                                            from agf in _contextSorAkto.AdhEtablissementGfs
                                                            join eta3 in _contextSorAkto.AdhEtablissements on agf.IdEtablissement equals eta3.Id
                                                            where idGroupList.Contains(agf.IdGroupeFinancier)
                                                            select new { IdEtablissement = eta3.Id, IdGroupe = agf.IdGroupeFinancier })
                                                        ) on dossier.IdAdhEtablissementDossier equals eta.IdEtablissement
                                                        join mdl in _contextSorAkto.DisDossierModules on dossier.Id equals mdl.IdDossier
                                                        join stg in _contextSorAkto.DisDossierStagiaires on dossier.Id equals stg.IdDossier
                                                        join ind in _contextSorAkto.IndIndividuAdhEtablissements on stg.IdIndividuAdhEtablissement equals ind.Id
                                                        join drfct in _contextSorAkto.DisDemandeRemboursementFactures on dr.Id equals drfct.IdDemandeRemboursementFrais
                                                        join fct in _contextSorAkto.DisFactures on drfct.IdFacture equals fct.Id
                                                        join reg in _contextSorAkto.DisReglements on fct.Id equals reg.IdFacture
                                                        join pai in _contextSorAkto.DisPaiements on reg.IdPaiement equals pai.Id
                                                        where dr.IdSource == 38
                                                          && (dossier.IdTypeDossier == 2 || dossier.IdTypeDossier == 7)
                                                          && mdl.Id == reg.IdDossierModule && ddr.IdDossierModule == mdl.Id && atp.IdDossierModule == ddr.IdDossierModule
                                                          && reg.MontantHt > 0
                                                         && pai.DatePaiement.HasValue && pai.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10)
                                                        select new EdiDossierExport()
                                                        {
                                                            ReferenceStagiaire = ind.Matricule,
                                                            IdIndividuAdhEtablissement = ind.Id,
                                                            DateRemboursement = pai.DatePaiement,
                                                            CommentRemb = pai.Commentaire,
                                                            NumVirement = pai.ReferencePaiement,
                                                            NomStagiaire = (stg.Nom ?? string.Empty).ToUpper(),
                                                            RefDossierEtt = mdl.Reference,
                                                            CodeDossierSor = dossier.IdExterne,
                                                            IntituleFormation = mdl.Libelle,
                                                            DateDeb = atp.DateDebut,
                                                            DateFin = atp.DateFin,
                                                            Duree = atp.Duree,
                                                            Siren = ent.Siren,
                                                            IdGroupe = eta.IdGroupe,
                                                            MontantRemb = reg.MontantHt,
                                                            IdEntreprise = ent.Id,
                                                            IdSupport = dossier.IdSupport,
                                                            IdNatureModule = mdl.IdNatureModule,
                                                            ReferenceAtp = dr.ReferenceExterne,
                                                            LibelleDRSor = dr.Libelle ?? "",
                                                            TypeDossier = FileTypeTag.DossierPro.ToTagName()
                                                        }).ToList();

                var existingExports = _contextEdiImport.EdiDossierExports
                .Select(x => new { x.NumVirement, x.ReferenceAtp, x.DateRemboursement, x.RefDossierEtt, x.CodeDossierSor, x.Siren })
                .AsEnumerable()
                .ToHashSet();
                //return listAExporter;
                return listAExporter
                    .Where(s => !existingExports.Any(e =>
                        e.NumVirement == s.NumVirement &&
                        e.ReferenceAtp == s.ReferenceAtp &&
                        e.DateRemboursement == s.DateRemboursement &&
                        e.RefDossierEtt == s.RefDossierEtt &&
                        e.CodeDossierSor == s.CodeDossierSor &&
                        e.Siren == s.Siren))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return new List<EdiDossierExport>();
            }

        }

        public List<EdiDossierExport> GetDossierExportEDIGroupBy(List<EdiDossierExport> EdiDossierExports)
        {
            try
            {
                var resultatGroupe = EdiDossierExports
                   .GroupBy(x => new
                   {
                       x.ReferenceStagiaire,
                       x.IdIndividuAdhEtablissement,
                       x.DateRemboursement,
                       x.CommentRemb,
                       x.NumVirement,
                       x.NomStagiaire,
                       x.RefDossierEtt,
                       x.CodeDossierSor,
                       x.IntituleFormation,
                       x.DateDeb,
                       x.DateFin,
                       x.Siren,
                       x.IdGroupe,
                       x.IdEntreprise,
                       x.IdSupport,
                       x.IdNatureModule,
                       x.TypeDossier
                   })
                   .Select(x => new
                   {
                       MontantRemb = x.Sum(b => b.MontantRemb),
                       DossierExportEDI = x.Key

                   })
                   .ToList();
                return (from res in resultatGroupe
                        select new EdiDossierExport
                        {
                            ReferenceStagiaire = res.DossierExportEDI.ReferenceStagiaire,
                            IdIndividuAdhEtablissement = res.DossierExportEDI.IdIndividuAdhEtablissement,
                            DateRemboursement = res.DossierExportEDI.DateRemboursement,
                            CommentRemb = res.DossierExportEDI.CommentRemb,
                            NumVirement = res.DossierExportEDI.NumVirement,
                            NomStagiaire = res.DossierExportEDI.NomStagiaire,
                            RefDossierEtt = res.DossierExportEDI.RefDossierEtt,
                            CodeDossierSor = res.DossierExportEDI.CodeDossierSor,
                            IntituleFormation = res.DossierExportEDI.IntituleFormation,
                            DateDeb = res.DossierExportEDI.DateDeb,
                            DateFin = res.DossierExportEDI.DateFin,
                            Siren = res.DossierExportEDI.Siren,
                            IdGroupe = res.DossierExportEDI.IdGroupe,
                            IdEntreprise = res.DossierExportEDI.IdEntreprise,
                            IdSupport = res.DossierExportEDI.IdSupport,
                            IdNatureModule = res.DossierExportEDI.IdNatureModule,
                            TypeDossier = res.DossierExportEDI.TypeDossier,
                            MontantRemb = res.MontantRemb
                        }
                        ).ToList();
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
                return new List<EdiDossierExport>();
            }
        }
        public List<DossierExportDatEDI> GetDossierExportDatEDIs(List<string?> sirenList)
        {
            try
            {
                List<DossierExportDatEDI> dossierExportDatEDIs = new List<DossierExportDatEDI>();
                var typesCout = _contextEdiImport.TypeCouts.ToList();
                var remuTypeCoutIds = typesCout
                            .Where(x => x.TypeCoutGlobal == TypeCoutEnum.REMU.ToString())
                            .Select(x => x.IdTypeCoutSor)
                            .ToList();
                var cpTypeCoutIds = typesCout
                           .Where(x => x.TypeCoutGlobal == TypeCoutEnum.CP.ToString())
                           .Select(x => x.IdTypeCoutSor)
                           .ToList();
                var faTypeCoutIds = typesCout
                           .Where(x => x.TypeCoutGlobal == TypeCoutEnum.FA.ToString())
                           .Select(x => x.IdTypeCoutSor)
                           .ToList();
                var fdTypeCoutIds = typesCout
                           .Where(x => x.TypeCoutGlobal == TypeCoutEnum.FD.ToString())
                           .Select(x => x.IdTypeCoutSor)
                           .ToList();
                var tagFspiCdii = FileTypeTag.DossierFspiCdii.ToTagName();
                var tagFpe = FileTypeTag.DossierFpe.ToTagName();
                var tagPlan = FileTypeTag.DossierPlan.ToTagName();

                var dossierRemb = (from fact in _contextSorAkto.DisFactures
                                   join fdc in (from fdcgrp in _contextSorAkto.DisFactureDossierChiffrages
                                                .GroupBy(x => new { x.IdFacture, x.IdFinancement, x.IdDossierModule, x.IdIndividuAdhEtablissement })
                                                .Select(x => new { x.Key, MontantHt = x.Sum(b => b.MontantHt), MontantTtc = x.Sum(b => b.MontantTtc) })
                                                select fdcgrp) on fact.Id equals fdc.Key.IdFacture
                                   join mdl in _contextSorAkto.DisDossierModules on fdc.Key.IdDossierModule equals mdl.Id
                                   join dossier in _contextSorAkto.DisDossiers on mdl.IdDossier equals dossier.Id
                                   join supp in _contextSorAkto.RefSupports on dossier.IdSupport equals supp.Id
                                   join adh in _contextSorAkto.AdhEtablissements on dossier.IdAdhEtablissementDossier equals adh.Id
                                   join ent in _contextSorAkto.AdhEntreprises on adh.IdEntreprise equals ent.Id
                                   join fpf in _contextSorAkto.FinPlanFinancements on fdc.Key.IdFinancement equals fpf.Id
                                   join reg in (from reggrp in _contextSorAkto.DisReglements
                                                .GroupBy(x => new { x.IdFacture, x.IdFinancement, x.IdDossierModule, x.IdIndividuAdhEtablissement, x.IdPaiement })
                                                .Select(x => new { x.Key, MontantHt = x.Sum(b => b.MontantHt), MontantTtc = x.Sum(b => b.MontantTtc) })
                                                select reggrp) on fact.Id equals reg.Key.IdFacture
                                   join pai in _contextSorAkto.DisPaiements on reg.Key.IdPaiement equals pai.Id
                                   join tbud in _contextSorAkto.RefTypeBudgets on fpf.IdTypeBudget equals tbud.Id into tbud1
                                   from tbud in tbud1.DefaultIfEmpty()
                                   join nval in _contextSorAkto.TraNomenclatureValeurs.Where(x => x.TypePere == "A" && x.CodeNomenclature == "UO") on adh.Id.ToString() equals nval.IdPere into uo
                                   from nval in uo.DefaultIfEmpty()
                                   where
                                        dossier.IdTypeDossier == 1
                                        && dossier.IdRefTypeAction == 3 // intérimaire
                                                                        // && dossier.IdSource  == 38
                                       && reg.Key.IdDossierModule == mdl.Id
                                       && reg.Key.IdIndividuAdhEtablissement == fdc.Key.IdIndividuAdhEtablissement
                                       && reg.Key.IdFinancement == fpf.Id
                                       && reg.MontantHt > 0
                                       && pai.DatePaiement.HasValue && pai.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10)
                                       && fact.IdAdhEtablissement.HasValue
                                    && sirenList.Contains(ent.Siren)
                                   //to do exclure les signatures déjà envoyées 
                                   select new DossierExportDatEDI()
                                   {
                                       CodeDossierSor = dossier.IdExterne.ToString(),
                                       RefDossierEtt = mdl.Reference,
                                       UO = nval.ValeurVarchar,
                                       FACTURE_DIRECTE = fact.IdAdhEtablissement.HasValue ? "N" : (fact.IdOfEtablissement.HasValue ? "O" : ""),//à valider ne pas intégrer les factures OF
                                       DUREE = mdl.DureeHeure,
                                       DateDeb = mdl.DateDebut,
                                       DateFin = mdl.DateFin,
                                       IntituleFormation = mdl.Libelle,
                                       IdModule = mdl.Id,
                                       MT_REMU = remuTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantHt : 0, //A valider 
                                       MT_CP = cpTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantHt : 0,//A valider 
                                       MT_FA = faTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantHt : 0,//A valider 
                                       MT_FD = fdTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantHt : 0,//A valider 
                                       //MT_DEPASSEMENT = new List<int> {2, 7 }.Contains(dossier.IdTypeDossier) ? reg.MontantHt : 0,
                                       MT_REMU_TTC = remuTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantTtc : 0, //A valider 
                                       MT_CP_TTC = cpTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantTtc : 0,//A valider 
                                       MT_FA_TTC = faTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantTtc : 0,//A valider 
                                       MT_FD_TTC = fdTypeCoutIds.Contains(fpf.IdTypeCout ?? 0) ? reg.MontantTtc : 0,//A valider 
                                       //MT_DEPASSEMENT_TTC = new List<int> { 2, 7 }.Contains(dossier.IdTypeDossier) ? reg.MontantTtc : 0,
                                       ANNEE = "du " + (pai.DatePaiement.HasValue ? pai.DatePaiement.GetValueOrDefault().ToString("yyyyMMdd") : ""),
                                       ANNEE_BUDGET = fpf.AnneeFiscale != null ? fpf.AnneeFiscale.ToString() : "",
                                       NumVirement = pai.ReferencePaiement,
                                       DateRemboursement = pai.DatePaiement,
                                       Siren = ent.Siren,
                                       TRI = adh.Libelle + " " + (!string.IsNullOrEmpty(nval.ValeurVarchar) ? nval.ValeurVarchar : "") + " " + dossier.Id.ToString(),//à valider
                                       TYPE_BUDGET = new List<int?> { 12, 87 }.Contains(tbud.Id) ? "VOLONTAIRE" :
                                                           (dossier.IdSource == 38 || (new List<int?> { 168, 170 }.Contains(tbud.Id)) ? "C/C ETT FPE" :
                                                            (new List<int?> { 171, 173 }.Contains(tbud.Id) ? "FSPI CDII" : "AUTRES")),
                                       IdEntreprise = ent.Id,
                                       NomEntreprise = adh.Libelle,
                                       TypeDossier = new int?[] { 173, 25, 106, 45 }.Contains(dossier.IdSupport)? (mdl.IdNatureModule == 3 ? tagFspiCdii : tagFpe) : tagPlan

                                   }).ToList();
                var existingExports = _contextEdiImport.EdiDossierExports
                .Select(x => new { x.NumVirement, x.ReferenceAtp, x.DateRemboursement, x.RefDossierEtt, x.CodeDossierSor, x.Siren })
                .AsEnumerable()
                .ToHashSet();

                dossierRemb = dossierRemb
                    .Where(s => !existingExports.Any(e =>
                        e.NumVirement == s.NumVirement &&
                        e.ReferenceAtp == s.ReferenceAtp &&
                        e.DateRemboursement == s.DateRemboursement &&
                        e.RefDossierEtt == s.RefDossierEtt &&
                        e.CodeDossierSor == s.CodeDossierSor &&
                        e.Siren == s.Siren))
                    .ToList();
                foreach (var dr in dossierRemb)
                {
                    dr.MontantRemb = dossierRemb.Where(x => x.CodeDossierSor == dr.CodeDossierSor && x.TYPE_BUDGET == dr.TYPE_BUDGET && x.IdModule == dr.IdModule).Sum(x => x.MT_REMU + x.MT_CP + x.MT_FA + x.MT_FD);
                    dr.MT_REGLE_TTC = dossierRemb.Where(x => x.CodeDossierSor == dr.CodeDossierSor && x.TYPE_BUDGET == dr.TYPE_BUDGET && x.IdModule == dr.IdModule).Sum(x => x.MT_REMU_TTC + x.MT_CP_TTC + x.MT_FA_TTC + x.MT_FD_TTC);
                }
                var resultatGroupe = dossierRemb
                    .GroupBy(x => new
                    {
                        x.CodeDossierSor,
                        x.RefDossierEtt,
                        x.UO,
                        x.FACTURE_DIRECTE,
                        x.IntituleFormation,
                        x.IdModule,
                        x.DUREE,
                        x.DateDeb,
                        x.DateFin,
                        x.ANNEE,
                        x.ANNEE_BUDGET,
                        x.NumVirement,
                        x.DateRemboursement,
                        x.TRI,
                        x.TYPE_BUDGET,
                        x.Siren,
                        x.IdEntreprise,
                        x.NomEntreprise,
                        x.MontantRemb,
                        x.MT_REGLE_TTC,
                        x.TypeDossier
                    })
                    .Select(x => new
                    {
                        MT_CP = x.Sum(b => b.MT_CP),
                        MT_REMU = x.Sum(b => b.MT_REMU),
                        MT_FA = x.Sum(b => b.MT_FA),
                        MT_FD = x.Sum(b => b.MT_FD),
                        DossierExportDatEDI = x.Key

                    })
                    .ToList();

                return (from res in resultatGroupe
                        select new DossierExportDatEDI
                        {
                            CodeDossierSor = res.DossierExportDatEDI.CodeDossierSor,
                            RefDossierEtt = res.DossierExportDatEDI.RefDossierEtt,
                            UO = res.DossierExportDatEDI.UO,
                            IntituleFormation = res.DossierExportDatEDI.IntituleFormation,
                            IdModule = res.DossierExportDatEDI.IdModule,
                            FACTURE_DIRECTE = res.DossierExportDatEDI.FACTURE_DIRECTE,
                            DUREE = res.DossierExportDatEDI.DUREE,
                            DateDeb = res.DossierExportDatEDI.DateDeb,
                            DateFin = res.DossierExportDatEDI.DateFin,
                            ANNEE = res.DossierExportDatEDI.ANNEE,
                            ANNEE_BUDGET = res.DossierExportDatEDI.ANNEE_BUDGET,
                            NumVirement = res.DossierExportDatEDI.NumVirement,
                            DateRemboursement = res.DossierExportDatEDI.DateRemboursement,
                            TRI = res.DossierExportDatEDI.TRI,
                            TYPE_BUDGET = res.DossierExportDatEDI.TYPE_BUDGET,
                            Siren = res.DossierExportDatEDI.Siren,
                            MontantRemb = res.DossierExportDatEDI.MontantRemb,
                            MT_REGLE_TTC = res.DossierExportDatEDI.MT_REGLE_TTC,
                            TypeDossier = res.DossierExportDatEDI.TypeDossier,
                            IdEntreprise = res.DossierExportDatEDI.IdEntreprise,
                            NomEntreprise = res.DossierExportDatEDI.NomEntreprise,
                            MT_CP = res.MT_CP,
                            MT_FA = res.MT_FA,
                            MT_REMU = res.MT_REMU,
                            MT_FD = res.MT_FD
                        }
                         ).ToList();
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return new List<DossierExportDatEDI>();
            }
        }
        public List<DossierExportDatEDI> GetATPResteAChargeExportDatEDIs(List<string?> sirenList)
        {
            try
            {
                var atpRemb = (
                    from pai in _contextSorAkto.DisPaiements
                    join reg in _contextSorAkto.DisReglements on pai.Id equals reg.IdPaiement
                    join fac in _contextSorAkto.DisFactures on reg.IdFacture equals fac.Id
                    join modu in _contextSorAkto.DisDossierModules on reg.IdDossierModule equals modu.Id
                    join dos in _contextSorAkto.DisDossiers on modu.IdDossier equals dos.Id
                    join etb in _contextSorAkto.AdhEtablissements on dos.IdAdhEtablissementDossier equals etb.Id
                    join ent in _contextSorAkto.AdhEntreprises on etb.IdEntreprise equals ent.Id
                    join bud in _contextSorAkto.FinBudgets on reg.IdBudget equals bud.Id into budg
                    from budOpt in budg.DefaultIfEmpty()
                    join tbud in _contextSorAkto.RefTypeBudgets on budOpt.IdTypeBudget equals tbud.Id into tbuj
                    from tbuOpt in tbuj.DefaultIfEmpty()
                    join pfi in _contextSorAkto.FinPlanFinancements on reg.IdFinancement equals pfi.Id into pfij
                    from pfiOpt in pfij.DefaultIfEmpty()
                    join env in _contextSorAkto.FinEnveloppes on pfiOpt.IdEnveloppe equals env.Id into envj
                    from envOpt in envj.DefaultIfEmpty()
                    join ten in _contextSorAkto.RefTypeEnveloppes on envOpt.IdTypeEnveloppe equals ten.Id into tenj
                    from tenOpt in tenj.DefaultIfEmpty()
                    join nval in _contextSorAkto.TraNomenclatureValeurs.Where(x => x.TypePere == "A" && x.CodeNomenclature == "UO") on etb.Id.ToString() equals nval.IdPere into uo
                    from nval in uo.DefaultIfEmpty()
                    where (dos.IdTypeDossier == 2 || dos.IdTypeDossier == 7)
                               // && dossier.IdSource == 38                              
                               && pai.DatePaiement.HasValue && pai.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10) 
                               && reg.MontantHt > 0
                               && sirenList.Contains(ent.Siren)
                               && (tbuOpt.Id > 0 || !new List<int?> { 231, 261, 413, 411 }.Contains(envOpt.IdTypeEnveloppe))
                    select new DossierExportDatEDI()
                    {
                        CodeDossierSor = dos.IdExterne.ToString(),
                        RefDossierEtt = modu.Reference,
                        UO = nval.ValeurVarchar,
                        IntituleFormation = modu.Libelle,
                        DUREE = modu.DureeHeure,
                        DateDeb = modu.DateDebut,
                        DateFin = modu.DateFin,
                        MT_DEPASSEMENT = reg.MontantHt,
                        MT_DEPASSEMENT_TTC = reg.MontantTtc,
                        MT_REGLE_TTC = reg.MontantTtc,
                        MontantRemb = reg.MontantHt,
                        ANNEE = "du " + (pai.DatePaiement.HasValue ? pai.DatePaiement.Value.ToString("yyyyMMdd") : ""),
                        ANNEE_BUDGET = pfiOpt.AnneeFiscale != null ? pfiOpt.AnneeFiscale.ToString() : "",
                        NumVirement = pai.ReferencePaiement,
                        DateRemboursement = pai.DatePaiement,
                        Siren = ent.Siren,
                        TRI = etb.Libelle + " " + (!string.IsNullOrEmpty(nval.ValeurVarchar) ? nval.ValeurVarchar : "") + " " + dos.Id.ToString(),
                        TYPE_BUDGET = new List<int?> { 12, 87 }.Contains(tbuOpt.Id) ? "VOLONTAIRE" :
                                                           (dos.IdSource == 38 || (new List<int?> { 168, 170 }.Contains(tbuOpt.Id)) ? "C/C ETT FPE" :
                                                            (new List<int?> { 171, 173 }.Contains(tbuOpt.Id) ? "FSPI CDII" : "AUTRES")),
                        ResteChargeContributionEnum = new List<int?> { 168, 170 }.Contains(tbuOpt.Id) || new List<int?> { 63, 61, 67, 68 }.Contains(tenOpt.IdDispositif) ? ResteChargeContributionEnum.FPE :
                                                (new List<int?> { 171, 173 }.Contains(tbuOpt.Id) ? ResteChargeContributionEnum.FPE10PourcentCDII : ResteChargeContributionEnum.Investissement),
                        IdEntreprise = ent.Id,
                        NomEntreprise = etb.Libelle,
                        TypeDossier = dos.IdSupport == 32 ? FileTypeTag.DossierPro.ToTagName()
                                                          : (dos.IdSupport == 42 ? FileTypeTag.DossierCipi.ToTagName()
                                                          : FileTypeTag.DossierCdpi.ToTagName())

                    }).Distinct().ToList();
                atpRemb = atpRemb
                    .GroupBy(x => new
                    {
                        x.CodeDossierSor,
                        x.RefDossierEtt,
                        x.UO,
                        x.IntituleFormation,
                        x.DUREE,
                        x.DateDeb,
                        x.DateFin,
                        x.ANNEE,
                        x.ANNEE_BUDGET,
                        x.NumVirement,
                        x.DateRemboursement,
                        x.Siren,
                        x.TRI,
                        x.TYPE_BUDGET,
                        x.ResteChargeContributionEnum,
                        x.IdEntreprise,
                        x.NomEntreprise,
                        x.TypeDossier
                    })
                    .Select(g => new DossierExportDatEDI()
                    {
                        CodeDossierSor = g.Key.CodeDossierSor,
                        RefDossierEtt = g.Key.RefDossierEtt,
                        UO = g.Key.UO,
                        IntituleFormation = g.Key.IntituleFormation,
                        DUREE = g.Key.DUREE,
                        DateDeb = g.Key.DateDeb,
                        DateFin = g.Key.DateFin,
                        MT_DEPASSEMENT = g.Sum(x => x.MT_DEPASSEMENT),
                        MT_DEPASSEMENT_TTC = g.Sum(x => x.MT_DEPASSEMENT_TTC),
                        MontantRemb = g.Sum(x => x.MontantRemb),
                        MT_REGLE_TTC = g.Sum(x => x.MT_REGLE_TTC),
                        ANNEE = g.Key.ANNEE,
                        ANNEE_BUDGET = g.Key.ANNEE_BUDGET,
                        NumVirement = g.Key.NumVirement,
                        DateRemboursement = g.Key.DateRemboursement,
                        Siren = g.Key.Siren,
                        TRI = g.Key.TRI,
                        TYPE_BUDGET = g.Key.TYPE_BUDGET,
                        ResteChargeContributionEnum = g.Key.ResteChargeContributionEnum,
                        IdEntreprise = g.Key.IdEntreprise,
                        NomEntreprise = g.Key.NomEntreprise,
                        TypeDossier = g.Key.TypeDossier
                    })
                    .ToList();
                var existingExports = _contextEdiImport.EdiDossierExports
               .Select(x => new { x.NumVirement, x.ReferenceAtp, x.DateRemboursement, x.RefDossierEtt, x.CodeDossierSor, x.Siren })
               .AsEnumerable()
               .ToHashSet();

                return atpRemb
                    .Where(s => !existingExports.Any(e =>
                        e.NumVirement == s.NumVirement &&
                        e.ReferenceAtp == s.ReferenceAtp &&
                        e.DateRemboursement == s.DateRemboursement &&
                        e.RefDossierEtt == s.RefDossierEtt &&
                        e.CodeDossierSor == s.CodeDossierSor &&
                        e.Siren == s.Siren))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return new List<DossierExportDatEDI>();
            }
        }
        public List<ATPExportDatEDI> GetATPExportDatEDIs(List<string?> sirenList)
        {
            try
            {
                var atpRemb = (from pai in _contextSorAkto.DisPaiements
                               join reg in _contextSorAkto.DisReglements on pai.Id equals reg.IdPaiement
                               join fac in _contextSorAkto.DisFactures on reg.IdFacture equals fac.Id
                               join drfct in _contextSorAkto.DisDemandeRemboursementFactures on fac.Id equals drfct.IdFacture into drfctj
                               from drfctOpt in drfctj.DefaultIfEmpty()
                               join dr in _contextSorAkto.DisDemandeRemboursementFrais on drfctOpt.IdDemandeRemboursementFrais equals dr.Id into drj
                               from drOpt in drj.DefaultIfEmpty()
                               join modu in _contextSorAkto.DisDossierModules on reg.IdDossierModule equals modu.Id
                               join dossier in _contextSorAkto.DisDossiers on modu.IdDossier equals dossier.Id
                               join stg in _contextSorAkto.DisDossierStagiaires on dossier.Id equals stg.IdDossier
                               join etb in _contextSorAkto.AdhEtablissements on dossier.IdAdhEtablissementDossier equals etb.Id
                               join ent in _contextSorAkto.AdhEntreprises on etb.IdEntreprise equals ent.Id
                               join pfi in _contextSorAkto.FinPlanFinancements on reg.IdFinancement equals pfi.Id //into pfij
                               join env in _contextSorAkto.FinEnveloppes on pfi.IdEnveloppe equals env.Id into envj
                               from envOpt in envj.DefaultIfEmpty()
                               join ten in _contextSorAkto.RefTypeEnveloppes on envOpt.IdTypeEnveloppe equals ten.Id into tenj
                               from tenOpt in tenj.DefaultIfEmpty()
                               join nval in _contextSorAkto.TraNomenclatureValeurs.Where(x => x.TypePere == "A" && x.CodeNomenclature == "UO") on etb.Id.ToString() equals nval.IdPere into uo
                               from nval in uo.DefaultIfEmpty()
                               where (dossier.IdTypeDossier == 2 || dossier.IdTypeDossier == 7)
                               // && dossier.IdSource == 38
                               && new List<int?> { 231, 261, 413, 411 }.Contains(envOpt.IdTypeEnveloppe)
                              && pai.DatePaiement.HasValue && pai.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10)
                               && pai.ReferencePaiement != null && !(pai.ReferencePaiement ?? string.Empty).Contains("OV")
                               && reg.MontantHt > 0
                               && sirenList.Contains(ent.Siren)
                               select new ATPExportDatEDI()
                               {
                                   CodeDossierSor = dossier.IdExterne,
                                   ReferenceAtp = drOpt.ReferenceExterne,
                                   UO = nval.ValeurVarchar,
                                   NomStagiaire = !string.IsNullOrEmpty(stg.Nom) ? _textEncodingService.RemoveAccents(stg.Nom) : "",
                                   PRENOM = !string.IsNullOrEmpty(stg.Prenom) ? _textEncodingService.RemoveAccents(stg.Prenom) : "",
                                   IND_PERMANENT = (dossier.IdRefTypeAction == 4),
                                   MontantRemb = reg.MontantHt,
                                   MT_REGLE_TTC = reg.MontantTtc,
                                   NumVirement = pai.ReferencePaiement,
                                   DateRemboursement = pai.DatePaiement,
                                   IdFacture = fac.Id,
                                   Siren = ent.Siren,
                                   IdEntreprise = ent.Id,
                                   TypeDossier = dossier.IdSupport == 32 ? FileTypeTag.DossierPro.ToTagName()
                                                          : (dossier.IdSupport == 42 ? FileTypeTag.DossierCipi.ToTagName()
                                                          : FileTypeTag.DossierCdpi.ToTagName())

                               }).ToList();
                atpRemb = atpRemb
                   .GroupBy(x => new
                   {
                       x.CodeDossierSor,
                       x.ReferenceAtp,
                       x.UO,
                       x.NomStagiaire,
                       x.PRENOM,
                       x.IND_PERMANENT,
                       x.NumVirement,
                       x.DateRemboursement,
                       x.IdFacture,
                       x.Siren,
                       x.IdEntreprise,
                       x.TypeDossier
                   })
                   .Select(g => new ATPExportDatEDI()
                   {
                       CodeDossierSor = g.Key.CodeDossierSor,
                       ReferenceAtp = g.Key.ReferenceAtp,
                       UO = g.Key.UO,
                       NomStagiaire = g.Key.NomStagiaire,
                       PRENOM = g.Key.PRENOM,
                       IND_PERMANENT = g.Key.IND_PERMANENT,
                       MontantRemb = g.Sum(x => x.MontantRemb),
                       MT_REGLE_TTC = g.Sum(x => x.MT_REGLE_TTC),
                       NumVirement = g.Key.NumVirement,
                       DateRemboursement = g.Key.DateRemboursement,
                       IdFacture = g.Key.IdFacture,
                       Siren = g.Key.Siren,
                       IdEntreprise = g.Key.IdEntreprise,
                       TypeDossier = g.Key.TypeDossier
                   })
                   .ToList();

                var atpDuree = (from d in _contextSorAkto.DisPaiements
                                join d0 in _contextSorAkto.DisReglements on d.Id equals d0.IdPaiement
                                join d1 in _contextSorAkto.DisFactures on d0.IdFacture equals d1.Id
                                join d2 in _contextSorAkto.DisDemandeRemboursementFactures on d1.Id equals d2.IdFacture
                                join d3 in _contextSorAkto.DisDemandeRemboursementFrais on d2.IdDemandeRemboursementFrais equals d3.Id
                                join d5 in _contextSorAkto.DisFactureAttestations on d1.Id equals d5.IdFacture
                                join d6 in _contextSorAkto.DisAttestations on d5.IdAttestation equals d6.Id
                                join d7 in _contextSorAkto.DisDossierModules on d0.IdDossierModule equals d7.Id
                                join d8 in _contextSorAkto.DisDossiers on d7.IdDossier equals d8.Id
                                join d9 in _contextSorAkto.DisDossierStagiaires on d8.Id equals d9.IdDossier
                                join a in _contextSorAkto.AdhEtablissements on d8.IdAdhEtablissementDossier equals a.Id
                                join a0 in _contextSorAkto.AdhEntreprises on a.IdEntreprise equals a0.Id
                                where (d8.IdTypeDossier == 2 || d8.IdTypeDossier == 7)
                                && d.DatePaiement.HasValue && d.DatePaiement.Value.Date >= DateTime.Now.Date.AddDays(-10)
                                && d.ReferencePaiement != null
                                && !(d.ReferencePaiement ?? string.Empty).Contains("OV")
                                select new
                                {
                                    d8.IdExterne,
                                    d3.ReferenceExterne,
                                    Duree = d6.Duree.HasValue ? d6.Duree : d7.DureeHeure,
                                    d.ReferencePaiement,
                                    d.DatePaiement,
                                    IdFacture = d1.Id,
                                    a0.Siren,
                                    IdEntreprise = a0.Id,
                                    d8.IdSupport,
                                    DateDeb = d6.DateDebut != null ? d6.DateDebut : d7.DateDebut,
                                    DateFin = d6.DateFin != null ? d6.DateFin : d7.DateFin
                                }).Distinct()
             // GROUPEMENT
             .GroupBy(x => new
             {
                 x.IdExterne,
                 x.ReferenceExterne,
                 //Duree = x.Duree.HasValue ? x.Duree : x.DureeHeure ,
                 x.ReferencePaiement,
                 x.DatePaiement,
                 x.IdFacture,
                 x.Siren,
                 x.IdEntreprise,
                 x.IdSupport
             })
             .Select(g => new ATPExportDatEDI
             {
                 CodeDossierSor = g.Key.IdExterne,
                 ReferenceAtp = g.Key.ReferenceExterne,
                 DateDeb = g.Min(x => x.DateDeb),
                 DateFin = g.Max(x => x.DateFin),
                 Duree = g.Sum(x => x.Duree),
                 NumVirement = g.Key.ReferencePaiement,
                 DateRemboursement = g.Key.DatePaiement,
                 IdFacture = g.Key.IdFacture,
                 Siren = g.Key.Siren,
                 IdEntreprise = g.Key.IdEntreprise,
                 TypeDossier = g.Key.IdSupport == 32 ? "AtpPro"
                             : g.Key.IdSupport == 42 ? "AtpCipi"
                             : "AtpCdpi"
             })

             .ToList();
                //
                var resultat = (from a in atpRemb
                                join b in atpDuree on new { a.CodeDossierSor, a.IdFacture } equals new { b.CodeDossierSor, b.IdFacture } into b1
                                from b in b1.DefaultIfEmpty()
                                select new ATPExportDatEDI
                                {
                                    CodeDossierSor = a.CodeDossierSor,
                                    ReferenceAtp = a.ReferenceAtp,
                                    UO = a.UO,
                                    NomStagiaire = a.NomStagiaire,
                                    PRENOM = a.PRENOM,
                                    IND_PERMANENT = a.IND_PERMANENT,
                                    NumVirement = a.NumVirement,
                                    DateRemboursement = a.DateRemboursement,
                                    Siren = a.Siren,
                                    IdEntreprise = a.IdEntreprise,
                                    TypeDossier = a.TypeDossier,
                                    MontantRemb = a.MontantRemb,
                                    MT_REGLE_TTC = a.MT_REGLE_TTC,
                                    DateDeb = b != null ? b.DateDeb ?? a.DateDeb : a.DateDeb,
                                    DateFin = b != null ? b.DateFin ?? a.DateFin : a.DateFin,
                                    Duree = b != null ? b.Duree ?? a.Duree : a.Duree,
                                }).ToList();

                var existingExports = _contextEdiImport.EdiDossierExports
                  .Select(x => new { x.NumVirement, x.ReferenceAtp, x.DateRemboursement, x.RefDossierEtt, x.CodeDossierSor, x.Siren })
                  .AsEnumerable()
                  .ToHashSet();

                return resultat
                    .Where(s => !existingExports.Any(e =>
                        e.NumVirement == s.NumVirement &&
                        e.ReferenceAtp == s.ReferenceAtp &&
                        e.DateRemboursement == s.DateRemboursement &&
                        e.RefDossierEtt == s.RefDossierEtt &&
                        e.CodeDossierSor == s.CodeDossierSor &&
                        e.Siren == s.Siren))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex);
                return new List<ATPExportDatEDI>();
            }
        }

        public void UpdateRefStagiaire(List<EdiDossierExport> EdiDossierExports)
        {
            try
            {
                var afTypesDossiers = new HashSet<string> { "DossierPlan", "DossierFpe", "DossierFspiCdii" };
                if (EdiDossierExports == null || !EdiDossierExports.Any())
                    return;

                // 1. Extraire les identifiants uniques en mémoire pour cibler la recherche en BDD
                var idsIndividu = EdiDossierExports
                    .Select(x => x.IdIndividuAdhEtablissement)
                    .Where(id => id != null)
                    .Distinct()
                    .ToList();

                var codesDossierSor = EdiDossierExports
                    .Select(x => x.CodeDossierSor)
                    .Where(code => !string.IsNullOrEmpty(code))
                    .Distinct()
                    .ToList();

                // 2. Récupérer les correspondances depuis la BDD (filtrées sur nos identifiants)
                var stagiairesQuery = from b in _contextEdiImport.EdiStagiaires
                                      join d in _contextEdiImport.EdiDossiers on b.IdDossier equals d.Id
                                      where idsIndividu.Contains(b.IdIndividuAdhEtablissement)
                                         && codesDossierSor.Contains(d.CodeDossierSor)
                                      select new
                                      {
                                          b.IdIndividuAdhEtablissement,
                                          d.CodeDossierSor,
                                          DossierIdStr = "EDI-" + d.Id.ToString(),
                                          b.RefStagiaireEtt,
                                          d.TypeDossier
                                      };

                var stagiairesData = stagiairesQuery.ToList();

                // 3. Mettre à jour la liste en mémoire
                foreach (var export in EdiDossierExports)
                {
                    //if (string.IsNullOrEmpty(export.LibelleDRSor) || string.IsNullOrEmpty(export.CodeDossierSor))
                    //    continue;

                    // Recherche de la correspondance correspondante aux critères
                    var match = stagiairesData.FirstOrDefault(s =>
                        s.IdIndividuAdhEtablissement == export.IdIndividuAdhEtablissement &&
                        s.CodeDossierSor == export.CodeDossierSor &&
                       (afTypesDossiers.Contains(s.TypeDossier) || export.LibelleDRSor.Contains(s.DossierIdStr))
                    );

                    if (match != null)
                    {
                        export.ReferenceStagiaire = match.RefStagiaireEtt;
                    }
                }
                //var stagiaireMap = _contextEdiImport.EdiDossiers
                //    .Include(x => x.EdiStagiaires)
                //    .Where(x => x.TypeDossier != null /*&& validTypeDossiers.Contains(x.TypeDossier)*/)
                //    .SelectMany(d => d.EdiStagiaires, (dossier, stagiaire) => new
                //    {
                //        dossier.CodeDossierSor,
                //        stagiaire.IdIndividuAdhEtablissement,
                //        stagiaire.RefStagiaireEtt
                //    })
                //    .AsEnumerable()
                //    .GroupBy(x => (x.CodeDossierSor, x.IdIndividuAdhEtablissement))
                //    .ToDictionary(g => g.Key, g => g.First().RefStagiaireEtt);

                //foreach (var ediDossierExport in EdiDossierExports.Where(x => x.CodeDossierSor != null))
                //{
                //    var key = (ediDossierExport.CodeDossierSor, ediDossierExport.IdIndividuAdhEtablissement);
                //    if (stagiaireMap.TryGetValue(key, out var refStagiaire))
                //    {
                //        ediDossierExport.ReferenceStagiaire = refStagiaire;
                //    }
                //}
            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
            }
        }
       
    }
}