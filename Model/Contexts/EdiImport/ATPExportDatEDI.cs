
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDIImportSOR.Model.Contexts.EdiImport
{
    public class ATPExportDatEDI : EdiDossierExport
    {
        //public string? CodeDossierSor_Formate { get { return (CodeDossierSor?.Replace("TT","") ?? "").Substring(0, Math.Min(20, (CodeDossierSor?.Replace("TT", "") ?? "").Length)).PadRight(20, ' '); } }
        public string CodeDossierSor_Formate
        {
            get
            {
                string baseStr = CodeDossierSor ?? string.Empty;

                // Si la chaîne se termine par "TT", on enlève uniquement ces 2 caractères à la fin
                if (baseStr.EndsWith("TT", StringComparison.Ordinal))
                {
                    baseStr = baseStr.Substring(0, baseStr.Length - 2);
                }

                // On tronque à 20 max, puis on complète avec des espaces à droite jusqu'à 20
                string truncated = baseStr.Length > 20 ? baseStr.Substring(0, 20) : baseStr;
                return truncated.PadRight(20, ' ');
            }
        }
        public bool IND_PERMANENT { get; set; }
        public string? ReferenceATP_Formate
        {
            get
            {
                return IND_PERMANENT ? "   " + (ReferenceAtp ?? "").Substring(0, Math.Min(7, (ReferenceAtp ?? "").Length)).PadRight(7, ' ') :
                    int.TryParse(ReferenceAtp ?? "", out int value)
                                    ? (ReferenceAtp ?? "").Substring(0, Math.Min(10, (ReferenceAtp ?? "").Length)).PadLeft(10, '0')
                                    : (ReferenceAtp ?? "").Substring(0, Math.Min(10, (ReferenceAtp ?? "").Length)).PadRight(10, '0');
            }
        }
        public string? UO { get; set; }
        public string? UO_Formate { get { return (UO ?? "").Substring(0, Math.Min(30, (UO ?? "").Length)).PadRight(30, ' '); } }
        public string? NOM_Formate { get { return (NomStagiaire ?? "").Substring(0, Math.Min(30, (NomStagiaire?.ToUpper() ?? "").Length)).PadRight(30, ' '); } }
        public string? PRENOM { get; set; }
        public string? PRENOM_Formate { get { return (PRENOM ?? "").Substring(0, Math.Min(20, (PRENOM?.ToUpper() ?? "").Length)).PadRight(20, ' '); } }
        public string? DateDeb_Formate { get { return DateDeb.HasValue ? DateDeb.Value.ToString("yyyyMMdd") : ""; } }
        public string? DateFin_Formate { get { return DateFin.HasValue ? DateFin.Value.ToString("yyyyMMdd") : ""; } }        
        public string? DUREE_Formate
        {
            get
            {
                return (Duree.HasValue ? Convert.ToInt32(Math.Round(Duree.Value, 2) * 100) : 0).ToString().PadLeft(15, '0');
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
        public string? NumVirement_Formate { get { return (NumVirement ?? "").Substring(0, Math.Min(40, (NumVirement ?? "").Length)).PadRight(40, ' '); } }
        public long? IdFacture { get; set; }
    }
}
