using System.ComponentModel.DataAnnotations;

namespace EDIImportSOR.Model.Af.Enums;


public enum NiveauDiplomeEnum
{

    [Display(Name = "Niveau 8 - Doctorat, etc ...", Description = "Doctorat, habilitation à diriger des recherches")]
    Doctorat = 8,

    [Display(Name = "Niveau 7 - Grade master", Description = "Master, diplôme d'études approfondies, diplôme d'études supérieures spécialisées, diplôme d'ingénieur")]
    Bac5EtPlus = 7,

    [Display(Name = "Niveau 6 - Licence, master 1", Description = "Licence, licence professionnelle, BUT, Maîtrise")]
    Bac3Et4 = 6,

    [Display(Name = "Niveau 5 - BTS, DUT, etc ...", Description = "DEUG, BTS, DUT, DEUST")]
    Bac2 = 5,

    [Display(Name = "Niveau 4 - BP, BT, bac prof ou techno", Description = "Baccalauréat")]
    Bac = 4,

    [Display(Name = "Niveau 3 - CAP, BEP, ...", Description = "CAP, BEP")]
    CAPBEP = 3,

    [Display(Name = "Niveau 2 - Sans diplôme ou Diplôme national du Brevet")]
    AucunDiplome = 2,

    [Display(Name = "Niveau 1 - Sans niveau spécifique")]
    SansNiveauSpecifique = 1
}
