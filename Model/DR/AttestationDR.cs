
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Enums;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

namespace EDIImportSOR.Model.DR;

public class AttestationDR
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int IdModule { get; set; }
    public int IdSalarie { get; set; }
    public DateOnly? DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }
    public decimal? Duree { get; set; }


}