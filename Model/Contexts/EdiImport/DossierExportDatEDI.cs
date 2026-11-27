

using EDIImportSOR.Model.Af.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDIImportSOR.Model.Contexts.EdiImport
{
    public class DossierExportDatEDI : EdiDossierExport
    {
        public string? CodeDossierSor_Formate { get { return (CodeDossierSor ?? "").Substring(0, Math.Min(15, (CodeDossierSor ?? "").Length)).PadRight(15, ' '); } }
        public string? RefDossierEtt_Formate
        {
            get
            {
                return int.TryParse(RefDossierEtt ?? "", out int value)
                                    ? (RefDossierEtt ?? "").Substring(0, Math.Min(10, (RefDossierEtt ?? "").Length)).PadLeft(10, '0')
                                    : (RefDossierEtt ?? "").Substring(0, Math.Min(10, (RefDossierEtt ?? "").Length)).PadRight(10, '0');
            }
        }
        public string? NumVirement_Formate { get { return (NumVirement ?? "").Substring(0, Math.Min(40, (NumVirement ?? "").Length)).PadRight(40, ' '); } }
        public string? DateDeb_Formate { get { return DateDeb.HasValue ? DateDeb.Value.ToString("yyyyMMdd") : ""; } }
        public string? DateFin_Formate { get { return DateFin.HasValue ? DateFin.Value.ToString("yyyyMMdd") : ""; } }
        public string? UO { get; set; }
        public string? UO_Formate { get { return (UO ?? "").Substring(0, Math.Min(30, (UO ?? "").Length)).PadRight(30, ' '); } }
        public string? IntituleFormation_Formate { get { return (IntituleFormation ?? string.Empty).PadRight(50, ' ').Substring(0, 50); } }

        public string? FACTURE_DIRECTE { get; set; }
        public string? FACTURE_DIRECTE_Formate { get { return (FACTURE_DIRECTE ?? " ").Substring(0, 1).PadRight(1, ' '); } }
        public decimal? DUREE { get; set; }
        public string? DUREE_Formate
        {
            get
            {
                return (DUREE.HasValue ? Convert.ToInt32(Math.Round(DUREE.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public decimal? MT_CP { get; set; }
        public string? MT_CP_Formate
        {
            get
            {
                return (MT_CP.HasValue ? Convert.ToInt32(Math.Round(MT_CP.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public decimal? MT_REMU { get; set; }
        public string? MT_REMU_Formate
        {
            get
            {
                return (MT_REMU.HasValue ? Convert.ToInt32(Math.Round(MT_REMU.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public decimal? MT_FA { get; set; }
        public string? MT_FA_Formate
        {
            get
            {
                return (MT_FA.HasValue ? Convert.ToInt32(Math.Round(MT_FA.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public decimal? MT_FD { get; set; }
        public string? MT_FD_Formate
        {
            get
            {
                return (MT_FD.HasValue ? Convert.ToInt32(Math.Round(MT_FD.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public decimal? MT_CP_TTC { get; set; }
        public decimal? MT_REMU_TTC { get; set; }
        public decimal? MT_FA_TTC { get; set; }
        public decimal? MT_FD_TTC { get; set; }
        public decimal? MT_DEPASSEMENT_TTC { get; set; }
        public decimal? MT_DEPASSEMENT { get; set; }
       
        public string? MT_DEPASSEMENT_Formate
        {
            get
            {
                return (MT_DEPASSEMENT.HasValue ? Convert.ToInt32(Math.Round(MT_DEPASSEMENT.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public decimal? MT_STC_P4 { get; set; }
        public string? MT_STC_P4_Formate
        {
            get
            {
                return "0".PadRight(15, ' ');
            }
        }
        //public decimal? MT_REGLE_HT { get; set; }
        public string? MT_REGLE_HT_Formate
        {
            get
            {
                return (MontantRemb.HasValue ? Convert.ToInt32(Math.Round(MontantRemb.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public decimal? MT_REGLE_TTC { get; set; }
        public string? MT_REGLE_TTC_Formate
        {
            get
            {
                return (MT_REGLE_TTC.HasValue ? Convert.ToInt32(Math.Round(MT_REGLE_TTC.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
            }
        }
        public string? TYPE_BUDGET { get; set; }
        public string? TYPE_BUDGET_Formate { get { return (TYPE_BUDGET ?? "").Substring(0, Math.Min(20, (TYPE_BUDGET ?? "").Length)).PadRight(20, ' '); } }
        public string? ANNEE_BUDGET { get; set; }
        public int? MT_DEPASSEMENT_CPF { get; set; }
        public string? MT_DEPASSEMENT_CPF_Formate
        {
            get
            {
                return "0".PadRight(15, ' ');
            }
        }
        public string? TRI { get; set; }
        public string? ANNEE { get; set; }
        public string? NomEntreprise { get; set; }
        public ResteChargeContributionEnum? ResteChargeContributionEnum { get; set; }
        public long? IdModule { get; set; }
    }
}
