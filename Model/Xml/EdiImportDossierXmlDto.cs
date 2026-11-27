//using System;
//using System.Collections.Generic;
//using System.Xml.Serialization;

//namespace EDIImportSOR.Model.Xml
//{
//    [XmlRoot("ImportDossier")]
//    public class EdiImportDossierXmlDto
//    {
//        [XmlElement("Header")]
//        public EdiHeaderXmlDto? Header { get; set; }

//        [XmlElement("DossierAF")]
//        public List<EdiAfDossierXmlDto> DossiersAF { get; set; } = new();

//        [XmlElement("DossierATP")]
//        public List<EdiAtpDossierXmlDto> DossiersATP { get; set; } = new();

//        [XmlElement("DemandeRemboursement")]
//        public List<EdiDemandeRemboursementXmlDto> DemandesRemboursement { get; set; } = new();
//    }

//    public class EdiHeaderXmlDto
//    {
//        public string Source { get; set; } = "";
//        public DateTime DateCreation { get; set; }
//    }

//    public class EdiAfDossierXmlDto
//    {
//        public string NumDossier { get; set; } = "";
//        public string Statut { get; set; } = "";
//        public decimal MontantTotal { get; set; }
//        // Ajouter ici les propriétés spécifiques aux dossiers AF
//    }

//    public class EdiAtpDossierXmlDto
//    {
//        public string NumDossier { get; set; } = "";
//        public string Statut { get; set; } = "";
//        // Ajouter ici les propriétés spécifiques aux dossiers ATP
//    }

//    public class EdiDemandeRemboursementXmlDto
//    {
//        public string NumDemande { get; set; } = "";
//        public decimal MontantHT { get; set; }
//        public decimal TauxTVA { get; set; }
//        public decimal MontantTVA { get; set; }
//        public string NumDossierAssocie { get; set; } = "";
//    }
//}