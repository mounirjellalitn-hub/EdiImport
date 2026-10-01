using System;
using System.Collections.Generic;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class DisFactureAttestation
{
    public long Id { get; set; }

    public long IdAttestation { get; set; }

    public long IdFacture { get; set; }
  
    public virtual DisFacture IdFactureNavigation { get; set; } = null!;

    public virtual DisAttestation IdAttestationNavigation { get; set; } = null!;
    
}
