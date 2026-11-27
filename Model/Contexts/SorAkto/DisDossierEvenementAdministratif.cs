using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisDossierEvenementAdministratif
{
    public long Id { get; set; }

   
    public long IdDossier { get; set; }
    public int NumVersion { get; set; }
    public int? IdMotifAdministratif { get; set; }   
    public virtual DisDossier? IdDossierNavigation { get; set; }    
   
}
