//namespace EDIImportSOR.Utils;

///// <summary>
///// Application constants for EDI import operations.
///// </summary>
//internal static class Constants
//{
//    // File Types
//    public const string Etablissement = "Etablissement";
//    public const string DossierFspi = "DossierFspi";
//    public const string DossierFpe = "DossierFpe";
//    public const string DossierPlan = "DossierPlan";
//    public const string DossierFspiCdii = "DossierFspiCdii";
//    public const string DossierPro = "AtpPro";
//    public const string DossierCdpi = "AtpCdpi";
//    public const string DossierCipi = "AtpCipi";
//    public const string Objet = "Objet";
//    public const string Nombre = "Nombre";
//    public const string ObjetImport = "ObjetImport";   
//    public const string DebNomFichierLog = "EdiImport"; 

//    // Dossier
//    public const string ReferenceEtt = "ReferenceETT";
//    public const string ReferenceFaftt = "ReferenceFAFTT";
//    public const string IdDepassement = "IdDepassement";
//    public const string DureeD = "Duree";
//    public const string DateDebut = "DatDeb";
//    public const string DateFin = "DatFin";
//    public const string DateFinSign = "DateFin";
//    public const string IntituleFormation = "IntituleFormation";
//    public const string TypeFspi = "TypeFspi";
//    public const string TypFormation = "TypeFormation";
//    public const string NbrStagiaire = "NbrStagiaire";
//    public const string IndFactureDirecte = "IndFactureDirecte";
//    public const string Adherent = "Adherent";
//    public const string RegimeTvaOf = "IdRegimeTvaOF";
//    public const string MtCpFormationD = "MtCpFormation";
//    public const string MtSalaireFormateurD = "MtSalaireFormateur";
//    public const string MtFraisFormateurD = "MtFraisFormateur";
//    public const string MtFraisDiversD = "MtFraisDivers";
//    public const string CommentaireD = "Commentaires";
//    public const string Prestataire = "Prestataire";
//    public const string StagiaireFspi = "FspiStagiaire";
//    public const string StagiaireFspiCDII = "FspiCdiiStagiaire";
//    public const string StagiaireFpe = "FpeStagiaire";
//    public const string StagiairePec = "PlanStagiaire";
//    public const string StagiaireCPF = "CpfStagiaire";
//    public const string Contact = "Contact";
//    public const string Anomalie = "Anomalie";   
//    public const string ModalitePedagogique = "ModalitePedagogique";
//    public const string TypeFormation = "TypeFormation";
//    public const string DureeFOAD = "DureeFOAD";
//    public const string QualificationVisee = "QualificationVisee";
//    public const string Certifiant = "Certifiant";
//    public const string RNCP = "RNCP";
//    public const string Formacode = "Formacode";
//    public const string Domaine = "Domaine";
//    public const string NiveauVise = "NiveauVise";
//    public const string ObjectifOf = "ObjectifOf";
//    public const string ObjectifFormation = "ObjectifFormation";

//    // Adhérent
//    public const string SiretA = "SiretEtt";
//    public const string AdresseA = "Adresse";
//    public const string DrDo = "DrDo";

//    // Prestataire
//    public const string Siret = "Siret";
//    public const string SiretP = "SiretPrestataire";
//    public const string LibLong = "LibLong";
//    public const string NomCommercial = "NomCommercial";
//    public const string NumeroActivite = "NumeroActivite";
//    public const string CommentaireP = "Commentaires";
//    public const string AdresseP = "Adresse";
//    public const string AdresseLieuFormation = "AdresseLieuFormation";

//    // Stagiaire
//    public const string RefStagiaire = "ReferenceStagiaire";
//    public const string Insee = "NumeroINSEE";
//    public const string NirTemporaire = "NirTemporaire";
//    public const string NomS = "NomStagiaire";
//    public const string PrenomS = "PrenomStagiaire";
//    public const string NomJeuneFille = "NomJeuneFillestagiaire";
//    public const string Sexe = "Sexe";
//    public const string Civilite = "Civilite";
//    public const string Datenaissance = "DateNaissance";
//    public const string IdCps = "IdCsp";
//    public const string Public = "PublicStagiaire";
//    public const string DureeS = "Duree";
//    public const string DureeSHtt = "DureeHtt";
//    public const string TauxHorsCP = "TauxHorsCp";
//    public const string TauxAvecCP = "TauxAvecCp";
//    public const string MontantHorsCP = "MtHorsCp";
//    public const string MontantAvecCP = "MtAvecCp";
//    public const string TauxCharge = "TauxCharge";
//    public const string MtTotalRemu = "MtTotalRemu";
//    public const string MtAllocation = "MtAllocation";
//    public const string MtRepas = "MtRepas";
//    public const string NbrRepas = "NbrRepas";
//    public const string MtNuit = "MtNuit";
//    public const string NbrNuit = "NbrNuit";
//    public const string MtPtDej = "MtPetitDej";
//    public const string NbrPtDej = "NbrPetitDej";
//    public const string MtTransport = "MtTransport";
//    public const string MtCpFormationS = "MtCpFormation";
//    public const string MtFraisFormateurS = "MtFraisFormateur";
//    public const string MtFraisDiversS = "MtFraisDivers";  
//    public const string DiagnosticPrealable = "DiagnosticPrealable";
//    public const string BOETH = "BOETH";
//    public const string DureeRealisation = "DureeRealisation";
//    public const string MtPrimeConges = "MtPrimeCongés";
//    public const string MtSalaireFormateurS = "MtSalaireFormateur";
//    public const string NiveauFormation = "NiveauFormation";
//    public const string ObentionCertification = "ObentionCertification";
//    public const string AdresseS = "Adresse";
//    public const string ResteACharge = "ResteACharge";
//    public const string CtrtTravail = "CtrtTravail";

//    // Contact
//    public const string NomC = "NomContact";
//    public const string PrenomC = "PrenomContact";
//    public const string Mail = "MailContact";
//    public const string CiviliteC = "CiviliteContact";

//    // Adresse
//    public const string CplAdr1 = "CplAdr";
//    public const string CplAdr2 = "CplAdr2";
//    public const string NumVoie = "NumVoie";
//    public const string BisTer = "BisTer";
//    public const string TypVoie = "TypVoie";
//    public const string NomVoie = "NomVoie";
//    public const string CP = "CP";
//    public const string Ville = "Ville";
//    public const string Pays = "Pays";
//    public const string MentionPart = "MentionParticuliere";
//    public const string Localisation = "Localisation";
//    public const string CommentaireA = "Commentaires";

//    // Atp PRO
//    public const string ReferenceAtp = "ReferenceAtp";
//    public const string CommentairesAtp = "Commentaires";

//    // Atp Contrat
//    public const string AtpContrat = "AtpContrat";
//    public const string ReferenceStagiaireAtp = "ReferenceStagiaire";
//    public const string ReferenceContratAtp = "ReferenceContrat";
//    public const string ReferenceEttAtp = "ReferenceETT";
//    public const string ReferenceFafttAtp = "ReferenceFAFTT";
//    public const string NomStagiaireAtp = "NomStagiaire";
//    public const string PrenomStagiaireAtp = "PrenomStagiaire";
//    public const string DateNaissAtp = "DateNaissance";

//    // Détail Atp PRO
//    public const string DetailAtpPro = "DetailAtpPro";
//    public const string DetailCoutsReels = "DetailCoutsReels";
//    public const string DateDebutDetAtp = "DatDeb";
//    public const string DateFinDetAtp = "DatFin";
//    public const string DureeFormExtDetAtp = "DureeFormExt";
//    public const string DureeFormEntDetAtp = "DureeFormEnt";
//    public const string DureeBilanDetAtp = "DureeBilan";
//    public const string DureeSfiDetAtp = "DureeSfi";
//    public const string DureeAccExtDetAtp = "DureeAccExt";
//    public const string DureeAccIntDetAtp = "DureeAccInt";
//    public const string DureeEvalExtDetAtp = "DureeEvalExt";
//    public const string DureeEvalIntDetAtp = "DureeEvalInt";

//    // Prestataire Atp
//    public const string PrestataireAtp = "PrestataireAtp";
//    public const string SiretPrestataireAtp = "SiretPrestataire";
//    public const string LibLongPrestataireAtp = "LibLong";
//    public const string NumeroActivitePrestataireAtp = "NumeroActivite";
//    public const string CommentairesPrestataireAtp = "Commentaires";

//    // Etablissement
//    public const string EtablissementSiret = "Siret";
//    public const string EtablissementTelephone = "Telephone";
//    public const string EtablissementMail = "Mail";
//    public const string EtablissementDrDo = "DrDo";
//    public const string EtablissementIntitule = "Intitule";
//    public const string EtablissementAdresse = "Adresse";

//    // Autres balises
//    public const string Transmission = "Transmission";
//    public const string Emetteur = "Emetteur";
//    public const string Emetteurs = "Emetteurs";

//    // Generic 
//    public const string ErreurImport = "Erreur";   

//    // Logging
//    public const string LogFonctionnel = "Fonctionnel";
//    public const string LogAppelApi = "Appel API";

//    //device type  
//    public const string Fpe = "FPE";
//    public const string Fspi = "FSPI";
//    public const string Plan = "PLAN";
//    public const string Pro = "PRO";

//    // Data fields
//    public const string NomStagiaire = "NomStagiaire";
//    public const string ReferenceContrat = "ReferenceContrat";
//    public const string ReferenceETT = "ReferenceETT";
//    public const string ReferenceFAF = "ReferenceFAFTT";
//    public const string ReferenceStagiaire = "ReferenceStagiaire";
//    public const string Motifs = "Motifs";

//    // Date fields
//    public const string DateDeb = "DateDeb";
//    public const string DateRemb = "DateRemb";

//    // Formation fields
//    public const string DureeFormExt = "DureeFormExt";
//    public const string DureeFormEnt = "DureeFormEnt";
//    public const string DureeBilan = "DureeBilan";

//    // Financial fields
//    public const string MontantRemb = "MontantRemb";
//    public const string MontantRembCPF = "MontantRembCPF";
//    public const string MontantRembFAF = "MontantRembFAF";
//    public const string CommentRemb = "CommentRemb";
//    public const string NumVirement = "NumVirement";

//}