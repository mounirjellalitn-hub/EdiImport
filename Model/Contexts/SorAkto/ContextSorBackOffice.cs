using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EDIImportSOR.Model.Contexts.SorAkto;

public partial class ContextSorBackOffice : DbContext
{

    public ContextSorBackOffice()
    {
    }

    public ContextSorBackOffice(DbContextOptions<ContextSorBackOffice> options)
        : base(options)
    {
    }

    public virtual DbSet<AdhEntreprise> AdhEntreprises { get; set; }

    public virtual DbSet<AdhEtablissement> AdhEtablissements { get; set; }

    public virtual DbSet<AdhEtablissementGf> AdhEtablissementGfs { get; set; }
    public virtual DbSet<OfEntreprise> OfEntreprises { get; set; }

    public virtual DbSet<OfEtablissement> OfEtablissements { get; set; }

    public virtual DbSet<DisAttestation> DisAttestations { get; set; }

    public virtual DbSet<DisDemandeRemboursementFacture> DisDemandeRemboursementFactures { get; set; }

    public virtual DbSet<DisDemandeRemboursementFrai> DisDemandeRemboursementFrais { get; set; }

    public virtual DbSet<DisDemandeRemboursementFraisAttestation> DisDemandeRemboursementFraisAttestations { get; set; }

    public virtual DbSet<DisDossier> DisDossiers { get; set; }

    public virtual DbSet<DisDossierDemandeRemboursementFrai> DisDossierDemandeRemboursementFrais { get; set; }

    public virtual DbSet<DisDossierModule> DisDossierModules { get; set; }
    public virtual DbSet<DisDossierChiffrage> DisDossierChiffrages { get; set; }
    public virtual DbSet<DisDossierChiffrageDuree> DisDossierChiffrageDurees { get; set; }

    public virtual DbSet<DisDossierStagiaire> DisDossierStagiaires { get; set; }

    public virtual DbSet<DisFacture> DisFactures { get; set; }
    public virtual DbSet<DisFactureAttestation> DisFactureAttestations { get; set; }

    public virtual DbSet<DisFactureDossierChiffrage> DisFactureDossierChiffrages { get; set; }

    public virtual DbSet<DisPaiement> DisPaiements { get; set; }

    public virtual DbSet<DisReglement> DisReglements { get; set; }

    public virtual DbSet<FinBudget> FinBudgets { get; set; }

    public virtual DbSet<FinEnveloppe> FinEnveloppes { get; set; }

    public virtual DbSet<FinPlanFinancement> FinPlanFinancements { get; set; }

    public virtual DbSet<IndIndividuAdhEtablissement> IndIndividuAdhEtablissements { get; set; }

    public virtual DbSet<RefSupport> RefSupports { get; set; }

    public virtual DbSet<RefTypeBudget> RefTypeBudgets { get; set; }

    public virtual DbSet<RefTypeEnveloppe> RefTypeEnveloppes { get; set; }

    public virtual DbSet<TraNomenclatureValeur> TraNomenclatureValeurs { get; set; }

    public virtual DbSet<RefTauxTva> RefTauxTvas { get; set; }
    public virtual DbSet<DisDossierEvenementAdministratif> DisDossierEvenementAdministratifs { get; set; }
  
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdhEntreprise>(entity =>
        {
            entity.ToTable("ADH_ENTREPRISE");

            entity.HasIndex(e => e.GestionEntreprise, "IX_ADH_ENTREPRISE_GESTION_ENTREPRISE");

            entity.HasIndex(e => new { e.Siren, e.IdSituationEconomique }, "IX_ADH_ENTREPRISE_SIREN_ID_SITUATION_ECONOMIQUE").HasFillFactor(80);

            entity.HasIndex(e => e.Actif, "IX_AUTO_ADH_ENTREPRISE");

            entity.HasIndex(e => e.CodeUtilisateurCreation, "IX_AUTO_ADH_ENTREPRISE_1").HasFillFactor(80);

            entity.HasIndex(e => e.IdBranche, "IX_AUTO_ADH_ENTREPRISE_2");

            entity.HasIndex(e => e.IdBranche, "IX_AUTO_ADH_ENTREPRISE_3").HasFillFactor(80);

            entity.HasIndex(e => e.IdSegment, "IX_AUTO_ADH_ENTREPRISE_4");

            entity.HasIndex(e => e.Siren, "ix_adh_entreprise2").HasFillFactor(80);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.AdhOpca).HasColumnName("ADH_OPCA");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.ConditionsGenerales).HasColumnName("CONDITIONS_GENERALES");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateAdhesion)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ADHESION");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DateSituationEconomique)
                .HasColumnType("datetime")
                .HasColumnName("DATE_SITUATION_ECONOMIQUE");
            entity.Property(e => e.GestionEntreprise).HasColumnName("GESTION_ENTREPRISE");
            entity.Property(e => e.IdAssujettissementTa).HasColumnName("ID_ASSUJETTISSEMENT_TA");
            entity.Property(e => e.IdBranche).HasColumnName("ID_BRANCHE");
            entity.Property(e => e.IdBrancheSecteur).HasColumnName("ID_BRANCHE_SECTEUR");
            entity.Property(e => e.IdGroupe).HasColumnName("ID_GROUPE");
            entity.Property(e => e.IdOpacifRattachement).HasColumnName("ID_OPACIF_RATTACHEMENT");
            entity.Property(e => e.IdOpcaBranche).HasColumnName("ID_OPCA_BRANCHE");
            entity.Property(e => e.IdOrigine).HasColumnName("ID_ORIGINE");
            entity.Property(e => e.IdSegment).HasColumnName("ID_SEGMENT");
            entity.Property(e => e.IdSituationEconomique).HasColumnName("ID_SITUATION_ECONOMIQUE");
            entity.Property(e => e.IdTypeEntreprise).HasColumnName("ID_TYPE_ENTREPRISE");
            entity.Property(e => e.Siren)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SIREN");
            entity.Property(e => e.SiteWeb)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("SITE_WEB");
        });

        modelBuilder.Entity<AdhEtablissement>(entity =>
        {
            entity.ToTable("ADH_ETABLISSEMENT");

            entity.HasIndex(e => e.Actif, "IX_ADH_ETABLISSEMENT_ACTIF").HasFillFactor(80);

            entity.HasIndex(e => e.IdEntreprise, "IX_ADH_ETABLISSEMENT_ID_ENTREPRISE").HasFillFactor(80);

            entity.HasIndex(e => e.Principal, "IX_ADH_ETABLISSEMENT_PRINCIPAL").HasFillFactor(80);

            entity.HasIndex(e => new { e.Principal, e.Actif }, "IX_ADH_ETABLISSEMENT_PRINCIPAL_ACTIF").HasFillFactor(80);

            entity.HasIndex(e => new { e.Principal, e.Actif, e.Nic }, "IX_ADH_ETABLISSEMENT_PRINCIPAL_ACTIF_NIC").HasFillFactor(80);

            entity.HasIndex(e => e.Id, "idx_adh_etablissement_id");

            entity.HasIndex(e => e.IdEntreprise, "idx_adh_etablissement_id_entreprise").HasFillFactor(80);

            entity.HasIndex(e => new { e.IdExterne, e.Id }, "ix_ADH_ETABLISSEMENT_id_externe").HasFillFactor(80);

            entity.HasIndex(e => e.Actif, "ix_adh_etablissement1").HasFillFactor(80);

            entity.HasIndex(e => e.Principal, "ix_adh_etablissement2").HasFillFactor(80);

            entity.HasIndex(e => e.IdAdressePrincipale, "ix_paja_adh_etablissement_adresse").HasFillFactor(80);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.CoefficientApplique)
                .HasColumnType("decimal(12, 4)")
                .HasColumnName("COEFFICIENT_APPLIQUE");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateEtatEtablissement)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ETAT_ETABLISSEMENT");
            entity.Property(e => e.DateFermeture)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FERMETURE");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.Enseigne)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ENSEIGNE");
            entity.Property(e => e.EstEnSimplificationAdministratives).HasColumnName("EST_EN_SIMPLIFICATION_ADMINISTRATIVES");
            entity.Property(e => e.IdAdressePrincipale).HasColumnName("ID_ADRESSE_PRINCIPALE");
            entity.Property(e => e.IdBranche).HasColumnName("ID_BRANCHE");
            entity.Property(e => e.IdBrancheSecteur).HasColumnName("ID_BRANCHE_SECTEUR");
            entity.Property(e => e.IdContactPrincipal).HasColumnName("ID_CONTACT_PRINCIPAL");
            entity.Property(e => e.IdEntreprise).HasColumnName("ID_ENTREPRISE");
            entity.Property(e => e.IdEtatEtablissement).HasColumnName("ID_ETAT_ETABLISSEMENT");
            entity.Property(e => e.IdExterne)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ID_EXTERNE");
            entity.Property(e => e.IdFederationProfessionnelle).HasColumnName("ID_FEDERATION_PROFESSIONNELLE");
            entity.Property(e => e.IdGroupe).HasColumnName("ID_GROUPE");
            entity.Property(e => e.IdIdcc)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ID_IDCC");
            entity.Property(e => e.IdIdccApplique)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ID_IDCC_APPLIQUE");
            entity.Property(e => e.IdNaf)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ID_NAF");
            entity.Property(e => e.IdOpcoBranche).HasColumnName("ID_OPCO_BRANCHE");
            entity.Property(e => e.IdOrigine).HasColumnName("ID_ORIGINE");
            entity.Property(e => e.IdTauxTva).HasColumnName("ID_TAUX_TVA");
            entity.Property(e => e.Libelle)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.MotDePasseWeb)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MOT_DE_PASSE_WEB");
            entity.Property(e => e.Nic)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("NIC");
            entity.Property(e => e.NumeroTvaIntracommunautaire)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("NUMERO_TVA_INTRACOMMUNAUTAIRE");
            entity.Property(e => e.NumeroUrssaf)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMERO_URSSAF");
            entity.Property(e => e.Particulier).HasColumnName("PARTICULIER");
            entity.Property(e => e.Principal).HasColumnName("PRINCIPAL");
            entity.Property(e => e.Sigle)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("SIGLE");
            entity.Property(e => e.TauxTvaApplique)
                .HasColumnType("decimal(12, 4)")
                .HasColumnName("TAUX_TVA_APPLIQUE");
            entity.Property(e => e.Tva).HasColumnName("TVA");

            entity.HasOne(d => d.IdEntrepriseNavigation).WithMany(p => p.AdhEtablissements)
                .HasForeignKey(d => d.IdEntreprise)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ADH_ETABLISSEMENT_ADH_ENTREPRISE");
        });

        modelBuilder.Entity<AdhEtablissementGf>(entity =>
        {
            entity.HasKey(e => new { e.IdEtablissement, e.IdGroupeFinancier, e.AnneeFisc, e.IdVolet, e.IdTailleEntreprise });

            entity.ToTable("ADH_ETABLISSEMENT_GF");

            entity.Property(e => e.IdEtablissement).HasColumnName("ID_ETABLISSEMENT");
            entity.Property(e => e.IdGroupeFinancier).HasColumnName("ID_GROUPE_FINANCIER");
            entity.Property(e => e.AnneeFisc).HasColumnName("ANNEE_FISC");
            entity.Property(e => e.IdVolet).HasColumnName("ID_VOLET");
            entity.Property(e => e.IdTailleEntreprise).HasColumnName("ID_TAILLE_ENTREPRISE");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Montant)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT");
            entity.Property(e => e.OrdreGroupe).HasColumnName("ORDRE_GROUPE");
            entity.Property(e => e.OrdreVolet).HasColumnName("ORDRE_VOLET");
            entity.Property(e => e.Taux)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TAUX");
        });
        modelBuilder.Entity<OfEntreprise>(entity =>
        {
            entity.ToTable("OF_ENTREPRISE");

            entity.HasIndex(e => new { e.Siren, e.Actif }, "ix_of_entreprise1");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdCategorieInstitutionnelle).HasColumnName("ID_CATEGORIE_INSTITUTIONNELLE");
            entity.Property(e => e.IdSousCategorieInstitutionnelle).HasColumnName("ID_SOUS_CATEGORIE_INSTITUTIONNELLE");
            entity.Property(e => e.Siren)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SIREN");
            entity.Property(e => e.SiteWeb)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("SITE_WEB");
        });

        modelBuilder.Entity<OfEtablissement>(entity =>
        {
            entity.ToTable("OF_ETABLISSEMENT");

            entity.HasIndex(e => e.Actif, "IX_OF_ETABLISSEMENT_ACTIF");

            entity.HasIndex(e => new { e.Actif, e.Principal, e.Nic }, "IX_OF_ETABLISSEMENT_ACTIF_PRINCIPAL_NIC");

            entity.HasIndex(e => e.IdEntreprise, "IX_OF_ETABLISSEMENT_ID_ENTREPRISE");

            entity.HasIndex(e => new { e.IdEntreprise, e.Principal }, "IX_OF_ETABLISSEMENT_ID_ENTREPRISE_PRINCIPAL");

            entity.HasIndex(e => new { e.IdEntreprise, e.Principal }, "IX_OF_ETABLISSEMENT_ID_ENTREPRISE_PRINCIPAL_2");

            entity.HasIndex(e => new { e.Nic, e.Libelle }, "IX_OF_ETABLISSEMENT_NIC_LIBELLE_ID_ID_ENTREPRISE");

            entity.HasIndex(e => e.Principal, "IX_OF_ETABLISSEMENT_PRINCIPAL_ID_ID_ENTREPRISE_NIC");

            entity.HasIndex(e => new { e.Actif, e.IdEntreprise }, "IX_TEC_ANOMALIE_LISTER_OF_ETABLISSEMENT_NIC");

            entity.HasIndex(e => e.Actif, "ix_of_etablissement1");

            entity.HasIndex(e => e.IdAdressePrincipale, "ix_paja_of_etablissement_adresse");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.ContratConfiance).HasColumnName("CONTRAT_CONFIANCE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateCreationOf)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION_OF");
            entity.Property(e => e.DateEnregistrementDa)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ENREGISTREMENT_DA");
            entity.Property(e => e.DateEtatAdministratif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ETAT_ADMINISTRATIF");
            entity.Property(e => e.DateFermeture)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FERMETURE");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.EligibleTa).HasColumnName("ELIGIBLE_TA");
            entity.Property(e => e.Enseigne)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ENSEIGNE");
            entity.Property(e => e.EstEnSimplificationAdministratives).HasColumnName("EST_EN_SIMPLIFICATION_ADMINISTRATIVES");
            entity.Property(e => e.IdAdressePrincipale).HasColumnName("ID_ADRESSE_PRINCIPALE");
            entity.Property(e => e.IdContactPrincipal).HasColumnName("ID_CONTACT_PRINCIPAL");
            entity.Property(e => e.IdEntreprise).HasColumnName("ID_ENTREPRISE");
            entity.Property(e => e.IdEtatAdministratif).HasColumnName("ID_ETAT_ADMINISTRATIF");
            entity.Property(e => e.IdEtatEtablissement).HasColumnName("ID_ETAT_ETABLISSEMENT");
            entity.Property(e => e.IdEtatNumeroActivite).HasColumnName("ID_ETAT_NUMERO_ACTIVITE");
            entity.Property(e => e.IdExterne)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("ID_EXTERNE");
            entity.Property(e => e.IdGroupe).HasColumnName("ID_GROUPE");
            entity.Property(e => e.IdOrigine).HasColumnName("ID_ORIGINE");
            entity.Property(e => e.IdSituationEconomique).HasColumnName("ID_SITUATION_ECONOMIQUE");
            entity.Property(e => e.IdTauxTva).HasColumnName("ID_TAUX_TVA");
            entity.Property(e => e.IdTypeOf).HasColumnName("ID_TYPE_OF");
            entity.Property(e => e.IdTypePrestataire).HasColumnName("ID_TYPE_PRESTATAIRE");
            entity.Property(e => e.Libelle)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.Nic)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("NIC");
            entity.Property(e => e.NumDeclar)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("NUM_DECLAR");
            entity.Property(e => e.NumeroTvaIntracommunautaire)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("NUMERO_TVA_INTRACOMMUNAUTAIRE");
            entity.Property(e => e.Principal).HasColumnName("PRINCIPAL");
            entity.Property(e => e.Sigle)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("SIGLE");
            entity.Property(e => e.Tva).HasColumnName("TVA");
            entity.Property(e => e.Uai)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UAI");
            entity.Property(e => e.UaiSite)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UAI_SITE");

            entity.HasOne(d => d.IdEntrepriseNavigation).WithMany(p => p.OfEtablissements)
                .HasForeignKey(d => d.IdEntreprise)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OF_ETABLISSEMENT_OF_ENTREPRISE");

            entity.HasOne(d => d.IdTauxTvaNavigation).WithMany(p => p.OfEtablissements)
                .HasForeignKey(d => d.IdTauxTva)
                .HasConstraintName("FK_OF_ETABLISSEMENT_REF_TAUX_TVA");
        });
        modelBuilder.Entity<DisAttestation>(entity =>
        {
            entity.ToTable("DIS_ATTESTATION");

            entity.HasIndex(e => e.CodeUtilisateurModification, "IX_DIS_ATTESTATION_CODE_UTILISATEUR_MODIFICATION_ID");

            entity.HasIndex(e => new { e.IdDossierModule, e.IdIndividuAdhEtablissement }, "IX_DIS_ATTESTATION_ID_DOSSIER_MODULE_ID_INDIVIDU_ADH_ETABLISSEMENT");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateDebut)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.Duree)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE");
            entity.Property(e => e.DureeAbs)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_ABS");
            entity.Property(e => e.DureeAfest)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_AFEST");
            entity.Property(e => e.DureeCpf)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_CPF");
            entity.Property(e => e.DureeCpfAbondee)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_CPF_ABONDEE");
            entity.Property(e => e.DureeDif)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_DIF");
            entity.Property(e => e.DureeFoad)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_FOAD");
            entity.Property(e => e.DureeMoisFctTut)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_MOIS_FCT_TUT");
            entity.Property(e => e.DureePp)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PP");
            entity.Property(e => e.DureeProa)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PROA");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdIndividuAdhEtablissement).HasColumnName("ID_INDIVIDU_ADH_ETABLISSEMENT");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisAttestations)
                .HasForeignKey(d => d.IdDossierModule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_ATTESTATION_DIS_DOSSIER_MODULE");

            entity.HasOne(d => d.IdIndividuAdhEtablissementNavigation).WithMany(p => p.DisAttestations)
                .HasForeignKey(d => d.IdIndividuAdhEtablissement)
                .HasConstraintName("FK_DIS_ATTESTATION_IND_INDIVIDU_ADH_ETABLISSEMENT");
        });

        modelBuilder.Entity<DisDemandeRemboursementFacture>(entity =>
        {
            entity.ToTable("DIS_DEMANDE_REMBOURSEMENT_FACTURE");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdDemandeRemboursementFrais).HasColumnName("ID_DEMANDE_REMBOURSEMENT_FRAIS");
            entity.Property(e => e.IdFacture).HasColumnName("ID_FACTURE");
            entity.Property(e => e.Libelle)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.LibelleReduit)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("LIBELLE_REDUIT");

            entity.HasOne(d => d.IdDemandeRemboursementFraisNavigation).WithMany(p => p.DisDemandeRemboursementFactures)
                .HasForeignKey(d => d.IdDemandeRemboursementFrais)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FACTURE_DIS_DEMANDE_REMBOURSEMENT_FRAIS");

            entity.HasOne(d => d.IdFactureNavigation).WithMany(p => p.DisDemandeRemboursementFactures)
                .HasForeignKey(d => d.IdFacture)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FACTURE_DIS_FACTURE");
        });

        modelBuilder.Entity<DisDemandeRemboursementFrai>(entity =>
        {
            entity.ToTable("DIS_DEMANDE_REMBOURSEMENT_FRAIS");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.CommentaireExtranet)
                .HasMaxLength(2800)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE_EXTRANET");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateDemande)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEMANDE");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdEtablissement).HasColumnName("ID_ETABLISSEMENT");
            entity.Property(e => e.IdEtatDemandeRemboursementFrais).HasColumnName("ID_ETAT_DEMANDE_REMBOURSEMENT_FRAIS");
            entity.Property(e => e.IdFacture).HasColumnName("ID_FACTURE");
            entity.Property(e => e.IdLot).HasColumnName("ID_LOT");
            entity.Property(e => e.IdNatureDemandeRemboursementFrais).HasColumnName("ID_NATURE_DEMANDE_REMBOURSEMENT_FRAIS");
            entity.Property(e => e.IdOrgSiteAffecte).HasColumnName("ID_ORG_SITE_AFFECTE");
            entity.Property(e => e.IdOrgSiteInitiateur).HasColumnName("ID_ORG_SITE_INITIATEUR");
            entity.Property(e => e.IdSource).HasColumnName("ID_SOURCE");
            entity.Property(e => e.IdTransaction).HasColumnName("ID_TRANSACTION");
            entity.Property(e => e.Libelle)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.MontantDemande)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("MONTANT_DEMANDE");
            entity.Property(e => e.MontantTtc)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_TTC");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REFERENCE");
            entity.Property(e => e.ReferenceExterne)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("REFERENCE_EXTERNE");

            entity.HasOne(d => d.IdEtablissementNavigation).WithMany(p => p.DisDemandeRemboursementFrais)
                .HasForeignKey(d => d.IdEtablissement)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FRAIS_ADH_ETABLISSEMENT");

            entity.HasOne(d => d.IdFactureNavigation).WithMany(p => p.DisDemandeRemboursementFrais)
                .HasForeignKey(d => d.IdFacture)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FRAIS_DIS_FACTURE");
        });

        modelBuilder.Entity<DisDemandeRemboursementFraisAttestation>(entity =>
        {
            entity.HasKey(e => new { e.IdDemandeRemboursementFrais, e.IdDossierModule, e.IdIndividuAdhEtablissement, e.IdAttestation });

            entity.ToTable("DIS_DEMANDE_REMBOURSEMENT_FRAIS_ATTESTATION");

            entity.Property(e => e.IdDemandeRemboursementFrais).HasColumnName("ID_DEMANDE_REMBOURSEMENT_FRAIS");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdIndividuAdhEtablissement).HasColumnName("ID_INDIVIDU_ADH_ETABLISSEMENT");
            entity.Property(e => e.IdAttestation).HasColumnName("ID_ATTESTATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");

            entity.HasOne(d => d.IdAttestationNavigation).WithMany(p => p.DisDemandeRemboursementFraisAttestations)
                .HasForeignKey(d => d.IdAttestation)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FRAIS_ATTESTATION_DIS_ATTESTATION");

            entity.HasOne(d => d.IdDemandeRemboursementFraisNavigation).WithMany(p => p.DisDemandeRemboursementFraisAttestations)
                .HasForeignKey(d => d.IdDemandeRemboursementFrais)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FRAIS_ATTESTATION_DIS_DEMANDE_REMBOURSEMENT_FRAIS");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisDemandeRemboursementFraisAttestations)
                .HasForeignKey(d => d.IdDossierModule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FRAIS_ATTESTATION_DIS_DOSSIER_MODULE");

            entity.HasOne(d => d.IdIndividuAdhEtablissementNavigation).WithMany(p => p.DisDemandeRemboursementFraisAttestations)
                .HasForeignKey(d => d.IdIndividuAdhEtablissement)
                .HasConstraintName("FK_DIS_DEMANDE_REMBOURSEMENT_FRAIS_ATTESTATION_IND_INDIVIDU_ADH_ETABLISSEMENT");
        });

        modelBuilder.Entity<DisDossier>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.NumVersion });

            entity.ToTable("DIS_DOSSIER");

            entity.HasIndex(e => e.CodeUtilisateurCreation, "IX_DIS_DOSSIER_CODE_UTILISATEUR_CREATION_ID");

            entity.HasIndex(e => e.IdDossierModule, "IX_DIS_DOSSIER_ID_DOSSIER_MODULE");

            entity.HasIndex(e => new { e.IdEtat, e.DatePremierEngagement }, "IX_DIS_DOSSIER_ID_ETAT_DATE_PREMIER_ENGAGEMENT");

            entity.HasIndex(e => new { e.IdSupport, e.IdSource }, "IX_DIS_DOSSIER_ID_SUPPORT_ID_SOURCE");

            entity.HasIndex(e => e.IdSupport, "IX_DIS_DOSSIER_ID_SUPPORT_INCLUDE");

            entity.HasIndex(e => e.IdTypeDossier, "IX_DIS_DOSSIER_ID_TYPE_DOSSIER");

            entity.HasIndex(e => e.IdTypeDossier, "IX_DIS_DOSSIER_ID_TYPE_DOSSIER_INCLUDE");

            entity.HasIndex(e => new { e.IdOfEtablissementDossier, e.IdSupport }, "ix_DIS_DOSSIER_ID_OF_ETB_ID_SUPPORT");

            entity.HasIndex(e => e.IdSupport, "ix_DIS_DOSSIER_ID_SUPPORT");

            entity.HasIndex(e => new { e.IdEtat, e.IdSupport }, "ix_DIS_DOSSIER_ID_SUPPORT_ETAT");

            entity.HasIndex(e => e.CodeUtilisateurModification, "ix_dis_dossier1");

            entity.HasIndex(e => e.IdTypeDossier, "ix_dis_dossier_1");

            entity.HasIndex(e => e.IdExterne, "ix_dis_dossier_2");

            entity.HasIndex(e => e.IdAdhEtablissementDossier, "ix_dis_dossier_3");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.NumVersion).HasColumnName("NUM_VERSION");
            entity.Property(e => e.AttestationEmpFormInterne).HasColumnName("ATTESTATION_EMP_FORM_INTERNE");
            entity.Property(e => e.CodePostalFormation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODE_POSTAL_FORMATION");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.CommentaireExtranet)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE_EXTRANET");
            entity.Property(e => e.Compteur).HasColumnName("COMPTEUR");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateDebutModule)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_MODULE");
            entity.Property(e => e.DateDebutModuleAnnee).HasColumnName("DATE_DEBUT_MODULE_ANNEE");
            entity.Property(e => e.DateFinModule)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN_MODULE");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DatePremierEngagement)
                .HasColumnType("datetime")
                .HasColumnName("DATE_PREMIER_ENGAGEMENT");
            entity.Property(e => e.DateReception)
                .HasColumnType("datetime")
                .HasColumnName("DATE_RECEPTION");
            entity.Property(e => e.DateReceptionAnnee).HasColumnName("DATE_RECEPTION_ANNEE");
            entity.Property(e => e.DateSignature)
                .HasColumnType("datetime")
                .HasColumnName("DATE_SIGNATURE");
            entity.Property(e => e.DossierAnticipeChiffrageAuto).HasColumnName("DOSSIER_ANTICIPE_CHIFFRAGE_AUTO");
            entity.Property(e => e.FonctionSignataire)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FONCTION_SIGNATAIRE");
            entity.Property(e => e.IdAdhEtablissementDossier).HasColumnName("ID_ADH_ETABLISSEMENT_DOSSIER");
            entity.Property(e => e.IdAdhEtablissementPrincipal).HasColumnName("ID_ADH_ETABLISSEMENT_PRINCIPAL");
            entity.Property(e => e.IdCommission).HasColumnName("ID_COMMISSION");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdDossierOrigine).HasColumnName("ID_DOSSIER_ORIGINE");
            entity.Property(e => e.IdDossierPrincipal).HasColumnName("ID_DOSSIER_PRINCIPAL");
            entity.Property(e => e.IdEtat).HasColumnName("ID_ETAT");
            entity.Property(e => e.IdExterne)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID_EXTERNE");
            entity.Property(e => e.IdExterneImport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID_EXTERNE_IMPORT");
            entity.Property(e => e.IdFormationInterne).HasColumnName("ID_FORMATION_INTERNE");
            entity.Property(e => e.IdIndividuPrincipal).HasColumnName("ID_INDIVIDU_PRINCIPAL");
            entity.Property(e => e.IdLotTraitementEnMasse).HasColumnName("ID_LOT_TRAITEMENT_EN_MASSE");
            entity.Property(e => e.IdOfEtablissementDossier).HasColumnName("ID_OF_ETABLISSEMENT_DOSSIER");
            entity.Property(e => e.IdOfEtablissementPrincipal).HasColumnName("ID_OF_ETABLISSEMENT_PRINCIPAL");
            entity.Property(e => e.IdOrgSiteAffecte).HasColumnName("ID_ORG_SITE_AFFECTE");
            entity.Property(e => e.IdOrgSiteInitiateur).HasColumnName("ID_ORG_SITE_INITIATEUR");
            entity.Property(e => e.IdOrgUtilisateurGestionnaire)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("ID_ORG_UTILISATEUR_GESTIONNAIRE");
            entity.Property(e => e.IdRefTypeAction).HasColumnName("ID_REF_TYPE_ACTION");
            entity.Property(e => e.IdSource).HasColumnName("ID_SOURCE");
            entity.Property(e => e.IdSupport).HasColumnName("ID_SUPPORT");
            entity.Property(e => e.IdTypeDossier).HasColumnName("ID_TYPE_DOSSIER");
            entity.Property(e => e.IdWeb)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID_WEB");
            entity.Property(e => e.IntituleQualification)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("INTITULE_QUALIFICATION");
            entity.Property(e => e.LieuFormation)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LIEU_FORMATION");
            entity.Property(e => e.LieuSignature)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LIEU_SIGNATURE");
            entity.Property(e => e.NbrOf).HasColumnName("NBR_OF");
            entity.Property(e => e.NomSignataire)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_SIGNATAIRE");
            entity.Property(e => e.NumArchivage)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NUM_ARCHIVAGE");
            entity.Property(e => e.NumVersionOrigine).HasColumnName("NUM_VERSION_ORIGINE");
            entity.Property(e => e.NumVersionPrincipal).HasColumnName("NUM_VERSION_PRINCIPAL");
            entity.Property(e => e.VersionCourante).HasColumnName("VERSION_COURANTE");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisDossiers)
                .HasForeignKey(d => d.IdDossierModule)
                .HasConstraintName("FK_DIS_DOSSIER_DIS_DOSSIER_MODULE");

            entity.HasOne(d => d.IdSupportNavigation).WithMany(p => p.DisDossiers)
                .HasForeignKey(d => d.IdSupport)
                .HasConstraintName("FK_DIS_DOSSIER_REF_SUPPORT");
            
        });
            
        modelBuilder.Entity<DisDossier>().HasMany(d => d.DisDossierDemandeRemboursementFrais)
             .WithOne(r => r.DisDossier) // ou la propriété inverse correspondante
             .HasForeignKey(r => r.IdDossier);
        modelBuilder.Entity<DisDossierDemandeRemboursementFrai>(entity =>
        {
            entity.ToTable("DIS_DOSSIER_DEMANDE_REMBOURSEMENT_FRAIS");

            entity.HasIndex(e => e.IdDemandeRemboursementFrais, "IX_DIS_DOSSIER_DEMANDE_REMBOURSEMENT_FRAIS_ID_DOSSIER");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdDemandeRemboursementFrais).HasColumnName("ID_DEMANDE_REMBOURSEMENT_FRAIS");
            entity.Property(e => e.IdDossier).HasColumnName("ID_DOSSIER");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdTypeCout).HasColumnName("ID_TYPE_COUT");
            entity.Property(e => e.MontantEngage)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("MONTANT_ENGAGE");
            entity.Property(e => e.MontantPaye)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("MONTANT_PAYE");
            entity.Property(e => e.MontantSaisie)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("MONTANT_SAISIE");
            entity.Property(e => e.MontantTtc)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("MONTANT_TTC");
            entity.Property(e => e.NumVersion).HasColumnName("NUM_VERSION");
            entity.Property(e => e.ResteAPaye)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("RESTE_A_PAYE");

            entity.HasOne(d => d.IdDemandeRemboursementFraisNavigation).WithMany(p => p.DisDossierDemandeRemboursementFrais)
                .HasForeignKey(d => d.IdDemandeRemboursementFrais)
                .HasConstraintName("FK_DIS_DOSSIER_DEMANDE_REMBOURSEMENT_FRAIS_DIS_DEMANDE_REMBOURSEMENT_FRAIS");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisDossierDemandeRemboursementFrais)
                .HasForeignKey(d => d.IdDossierModule)
                .HasConstraintName("FK_DIS_DOSSIER_DEMANDE_REMBOURSEMENT_FRAIS_DIS_DOSSIER_MODULE");

            entity.HasOne(d => d.DisDossier).WithMany(p => p.DisDossierDemandeRemboursementFrais)
                .HasForeignKey(d => new { d.IdDossier, d.NumVersion })
                .HasConstraintName("FK_DIS_DOSSIER_DEMANDE_REMBOURSEMENT_FRAIS_DIS_DOSSIER");
        });

        modelBuilder.Entity<DisDossierModule>(entity =>
        {
            entity.ToTable("DIS_DOSSIER_MODULE");

            entity.HasIndex(e => e.IdAdresseRealisation, "<ADRESSE, Module,>");

            entity.HasIndex(e => e.IdContexteSpecifique, "IX_DIS_DOSSIER_MODULE_ID_CONTEXTE_SPECIFIQUE_INCLUDE");

            entity.HasIndex(e => new { e.IdOfEtablissement, e.IdPere }, "IX_DIS_DOSSIER_MODULE_ID_OF_ETABLISSEMENT_ID_PERE_INCLUDE");

            entity.HasIndex(e => e.IdOfStageFormation, "IX_DIS_DOSSIER_MODULE_ID_OF_STAGE_FORMATION_INCLUDE");

            entity.HasIndex(e => new { e.IdPere, e.CodeDiplome }, "IX_DIS_DOSSIER_MODULE_ID_PERE_DIPLOME");

            entity.HasIndex(e => e.IdSubro, "IX_DIS_DOSSIER_MODULE_ID_SUBRO");

            entity.HasIndex(e => new { e.IdSubro, e.IdOfEtablissement }, "IX_DIS_DOSSIER_MODULE_ID_SUBRO_ID_OF_ETABLISSEMENT");

            entity.HasIndex(e => new { e.IdPere, e.UaiOfEtablissementDossier }, "ix_DIS_DOSSIER_MODULE_ID_PERE_UAI");

            entity.HasIndex(e => new { e.Id, e.IdDossier, e.NumVersion }, "ix_dis_dossier_module");

            entity.HasIndex(e => new { e.IdDossier, e.NumVersion }, "ix_dis_dossier_module1");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccessibleWeb).HasColumnName("ACCESSIBLE_WEB");
            entity.Property(e => e.AdresseLieu)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("ADRESSE_LIEU");
            entity.Property(e => e.AllegementParcours).HasColumnName("ALLEGEMENT_PARCOURS");
            entity.Property(e => e.AnneeFormationEntreeContrat).HasColumnName("ANNEE_FORMATION_ENTREE_CONTRAT");
            entity.Property(e => e.AppliquerBareme).HasColumnName("APPLIQUER_BAREME");
            entity.Property(e => e.AttestationConventionConformeJson).HasColumnName("ATTESTATION_CONVENTION_CONFORME_JSON");
            entity.Property(e => e.AttestationConventionSignatureProbante).HasColumnName("ATTESTATION_CONVENTION_SIGNATURE_PROBANTE");
            entity.Property(e => e.AttestationConventionSigneeCfa).HasColumnName("ATTESTATION_CONVENTION_SIGNEE_CFA");
            entity.Property(e => e.AttestationConventionSigneeEntreprise).HasColumnName("ATTESTATION_CONVENTION_SIGNEE_ENTREPRISE");
            entity.Property(e => e.BureauDistribLieu)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BUREAU_DISTRIB_LIEU");
            entity.Property(e => e.BypassEcheanceSolde).HasColumnName("BYPASS_ECHEANCE_SOLDE");
            entity.Property(e => e.CandidatLibre).HasColumnName("CANDIDAT_LIBRE");
            entity.Property(e => e.CodeCertifInfo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CODE_CERTIF_INFO");
            entity.Property(e => e.CodeCpf)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("CODE_CPF");
            entity.Property(e => e.CodeDiplome)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("CODE_DIPLOME");
            entity.Property(e => e.CodePostalLieu)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODE_POSTAL_LIEU");
            entity.Property(e => e.CodePrestaCollective)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODE_PRESTA_COLLECTIVE");
            entity.Property(e => e.CodeRncp)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CODE_RNCP");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.CoefficientHierarchique)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("COEFFICIENT_HIERARCHIQUE");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.CommentairePec)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE_PEC");
            entity.Property(e => e.ContratDateConclusion)
                .HasColumnType("datetime")
                .HasColumnName("CONTRAT_DATE_CONCLUSION");
            entity.Property(e => e.CoutEquipement)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("COUT_EQUIPEMENT");
            entity.Property(e => e.CoutFormation)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("COUT_FORMATION");
            entity.Property(e => e.CoutMobilite)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("COUT_MOBILITE");
            entity.Property(e => e.CoutNuite)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("COUT_NUITE");
            entity.Property(e => e.CoutPedagogique)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("COUT_PEDAGOGIQUE");
            entity.Property(e => e.CoutRepas)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("COUT_REPAS");
            entity.Property(e => e.DatadockCertificationActionDeFormation)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DATADOCK_CERTIFICATION_ACTION_DE_FORMATION");
            entity.Property(e => e.DatadockCertificationActionDeFormationParApprentissage)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DATADOCK_CERTIFICATION_ACTION_DE_FORMATION_PAR_APPRENTISSAGE");
            entity.Property(e => e.DatadockCertificationBilanDeCompetence)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DATADOCK_CERTIFICATION_BILAN_DE_COMPETENCE");
            entity.Property(e => e.DatadockCertificationVae)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DATADOCK_CERTIFICATION_VAE");
            entity.Property(e => e.DatadockDateDesactive)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_DESACTIVE");
            entity.Property(e => e.DatadockDateEnCoursActionDeFormation)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_EN_COURS_ACTION_DE_FORMATION");
            entity.Property(e => e.DatadockDateEnCoursActionDeFormationParApprentissage)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_EN_COURS_ACTION_DE_FORMATION_PAR_APPRENTISSAGE");
            entity.Property(e => e.DatadockDateEnCoursBilanDeCompetence)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_EN_COURS_BILAN_DE_COMPETENCE");
            entity.Property(e => e.DatadockDateEnCoursVae)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_EN_COURS_VAE");
            entity.Property(e => e.DatadockDateReferencable)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_REFERENCABLE");
            entity.Property(e => e.DatadockDateReference)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_REFERENCE");
            entity.Property(e => e.DatadockDateStatut)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DATE_STATUT");
            entity.Property(e => e.DatadockDerniereDatePassageACertifieActionDeFormation)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_CERTIFIE_ACTION_DE_FORMATION");
            entity.Property(e => e.DatadockDerniereDatePassageACertifieActionDeFormationParApprentissage)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_CERTIFIE_ACTION_DE_FORMATION_PAR_APPRENTISSAGE");
            entity.Property(e => e.DatadockDerniereDatePassageACertifieBilanDeCompetence)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_CERTIFIE_BILAN_DE_COMPETENCE");
            entity.Property(e => e.DatadockDerniereDatePassageACertifieVae)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_CERTIFIE_VAE");
            entity.Property(e => e.DatadockDerniereDatePassageANonCertifieActionDeFormation)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_NON_CERTIFIE_ACTION_DE_FORMATION");
            entity.Property(e => e.DatadockDerniereDatePassageANonCertifieActionDeFormationParApprentissage)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_NON_CERTIFIE_ACTION_DE_FORMATION_PAR_APPRENTISSAGE");
            entity.Property(e => e.DatadockDerniereDatePassageANonCertifieBilanDeCompetence)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_NON_CERTIFIE_BILAN_DE_COMPETENCE");
            entity.Property(e => e.DatadockDerniereDatePassageANonCertifieVae)
                .HasColumnType("datetime")
                .HasColumnName("DATADOCK_DERNIERE_DATE_PASSAGE_A_NON_CERTIFIE_VAE");
            entity.Property(e => e.DatadockDesactive).HasColumnName("DATADOCK_DESACTIVE");
            entity.Property(e => e.DatadockIdReferenceOpca).HasColumnName("DATADOCK_ID_REFERENCE_OPCA");
            entity.Property(e => e.DatadockReferencable).HasColumnName("DATADOCK_REFERENCABLE");
            entity.Property(e => e.DatadockReference).HasColumnName("DATADOCK_REFERENCE");
            entity.Property(e => e.DatadockStatut)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("DATADOCK_STATUT");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateDebut)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT");
            entity.Property(e => e.DateExecutionNouveauContrat)
                .HasColumnType("datetime")
                .HasColumnName("DATE_EXECUTION_NOUVEAU_CONTRAT");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DateSignatureConvention)
                .HasColumnType("datetime")
                .HasColumnName("DATE_SIGNATURE_CONVENTION");
            entity.Property(e => e.DateSignatureNouveauContrat)
                .HasColumnType("datetime")
                .HasColumnName("DATE_SIGNATURE_NOUVEAU_CONTRAT");
            entity.Property(e => e.DateSortieFormation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_SORTIE_FORMATION");
            entity.Property(e => e.DontCoutMobiliteForfaitFacultatif)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DONT_COUT_MOBILITE_FORFAIT_FACULTATIF");
            entity.Property(e => e.DontCoutMobiliteForfaitObligatoire)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DONT_COUT_MOBILITE_FORFAIT_OBLIGATOIRE");
            entity.Property(e => e.DureeFoad)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("DUREE_FOAD");
            entity.Property(e => e.DureeHeure)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("DUREE_HEURE");
            entity.Property(e => e.DureeJour)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_JOUR");
            entity.Property(e => e.EquipementNature)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EQUIPEMENT_NATURE");
            entity.Property(e => e.FormationContactEmail)
                .HasMaxLength(320)
                .IsUnicode(false)
                .HasColumnName("FORMATION_CONTACT_EMAIL");
            entity.Property(e => e.FormationContactNom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FORMATION_CONTACT_NOM");
            entity.Property(e => e.FormationContactPrenom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FORMATION_CONTACT_PRENOM");
            entity.Property(e => e.FormationContactTelephone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FORMATION_CONTACT_TELEPHONE");
            entity.Property(e => e.FormationOuverteADistance).HasColumnName("FORMATION_OUVERTE_A_DISTANCE");
            entity.Property(e => e.FormationUaiSite)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FORMATION_UAI_SITE");
            entity.Property(e => e.HeuresPratiquesMax)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("HEURES_PRATIQUES_MAX");
            entity.Property(e => e.HeuresPratiquesMin)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("HEURES_PRATIQUES_MIN");
            entity.Property(e => e.HeuresTheoriquesMax)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("HEURES_THEORIQUES_MAX");
            entity.Property(e => e.HeuresTheoriquesMin)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("HEURES_THEORIQUES_MIN");
            entity.Property(e => e.IdAdresseRealisation).HasColumnName("ID_ADRESSE_REALISATION");
            entity.Property(e => e.IdCategorieAction).HasColumnName("ID_CATEGORIE_ACTION");
            entity.Property(e => e.IdConditionRealisation).HasColumnName("ID_CONDITION_REALISATION");
            entity.Property(e => e.IdContactReferent).HasColumnName("ID_CONTACT_REFERENT");
            entity.Property(e => e.IdContexteSpecifique).HasColumnName("ID_CONTEXTE_SPECIFIQUE");
            entity.Property(e => e.IdDomaineFormation).HasColumnName("ID_DOMAINE_FORMATION");
            entity.Property(e => e.IdDossier).HasColumnName("ID_DOSSIER");
            entity.Property(e => e.IdDossierModuleOrigine).HasColumnName("ID_DOSSIER_MODULE_ORIGINE");
            entity.Property(e => e.IdFormacode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ID_FORMACODE");
            entity.Property(e => e.IdIndicateurModule).HasColumnName("ID_INDICATEUR_MODULE");
            entity.Property(e => e.IdMotifReduction).HasColumnName("ID_MOTIF_REDUCTION");
            entity.Property(e => e.IdMotivation).HasColumnName("ID_MOTIVATION");
            entity.Property(e => e.IdNatureModule).HasColumnName("ID_NATURE_MODULE");
            entity.Property(e => e.IdNiveauFormationActuel).HasColumnName("ID_NIVEAU_FORMATION_ACTUEL");
            entity.Property(e => e.IdNiveauFormationVise).HasColumnName("ID_NIVEAU_FORMATION_VISE");
            entity.Property(e => e.IdOfEtablissement).HasColumnName("ID_OF_ETABLISSEMENT");
            entity.Property(e => e.IdOfEtablissementEnAttente).HasColumnName("ID_OF_ETABLISSEMENT_EN_ATTENTE");
            entity.Property(e => e.IdOfStageFormation).HasColumnName("ID_OF_STAGE_FORMATION");
            entity.Property(e => e.IdOfStageFormationEnAttente).HasColumnName("ID_OF_STAGE_FORMATION_EN_ATTENTE");
            entity.Property(e => e.IdPere).HasColumnName("ID_PERE");
            entity.Property(e => e.IdRncp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ID_RNCP");
            entity.Property(e => e.IdSanction).HasColumnName("ID_SANCTION");
            entity.Property(e => e.IdSousDomaineFormation).HasColumnName("ID_SOUS_DOMAINE_FORMATION");
            entity.Property(e => e.IdSpecialiteFormation)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ID_SPECIALITE_FORMATION");
            entity.Property(e => e.IdSpecialiteFormationDetail)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ID_SPECIALITE_FORMATION_DETAIL");
            entity.Property(e => e.IdSubro).HasColumnName("ID_SUBRO");
            entity.Property(e => e.IdTauxTva).HasColumnName("ID_TAUX_TVA");
            entity.Property(e => e.IdTypeCertificateur).HasColumnName("ID_TYPE_CERTIFICATEUR");
            entity.Property(e => e.IdTypeCritere).HasColumnName("ID_TYPE_CRITERE");
            entity.Property(e => e.IdTypeFormation).HasColumnName("ID_TYPE_FORMATION");
            entity.Property(e => e.IdTypePeojet).HasColumnName("ID_TYPE_PEOJET");
            entity.Property(e => e.IdTypePrestataire).HasColumnName("ID_TYPE_PRESTATAIRE");
            entity.Property(e => e.IdTypeQualification).HasColumnName("ID_TYPE_QUALIFICATION");
            entity.Property(e => e.IdsCadreModule)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("IDS_CADRE_MODULE");
            entity.Property(e => e.Imputable).HasColumnName("IMPUTABLE");
            entity.Property(e => e.ImputablePp).HasColumnName("IMPUTABLE_PP");
            entity.Property(e => e.Libelle)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.MajorationOutremer).HasColumnName("MAJORATION_OUTREMER");
            entity.Property(e => e.MandatEmployeur).HasColumnName("MANDAT_EMPLOYEUR");
            entity.Property(e => e.MntDeductionContrat)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_DEDUCTION_CONTRAT");
            entity.Property(e => e.MntMajorationHandicap)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_MAJORATION_HANDICAP");
            entity.Property(e => e.MobiliteDrom)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MOBILITE_DROM");
            entity.Property(e => e.MobiliteInternationale).HasColumnName("MOBILITE_INTERNATIONALE");
            entity.Property(e => e.MobiliteLieu).HasColumnName("MOBILITE_LIEU");
            entity.Property(e => e.MontantAChargeEmployeur)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_A_CHARGE_EMPLOYEUR");
            entity.Property(e => e.MontantCertification)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_CERTIFICATION");
            entity.Property(e => e.MontantFaSubroges)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_FA_SUBROGES");
            entity.Property(e => e.MontantMax)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_MAX");
            entity.Property(e => e.MontantMin)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_MIN");
            entity.Property(e => e.MontantNpec)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MONTANT_NPEC");
            entity.Property(e => e.MontantRqthAnnee1)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MONTANT_RQTH_ANNEE_1");
            entity.Property(e => e.MontantRqthAnnee2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MONTANT_RQTH_ANNEE_2");
            entity.Property(e => e.MontantRqthAnnee3)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MONTANT_RQTH_ANNEE_3");
            entity.Property(e => e.MontantRqthAnnee4)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MONTANT_RQTH_ANNEE_4");
            entity.Property(e => e.MontantSupport)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_SUPPORT");
            entity.Property(e => e.NbNuite).HasColumnName("NB_NUITE");
            entity.Property(e => e.NbRepas).HasColumnName("NB_REPAS");
            entity.Property(e => e.NbrGroupe)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("NBR_GROUPE");
            entity.Property(e => e.NbrKilometre)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("NBR_KILOMETRE");
            entity.Property(e => e.NbrStagiaire)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("NBR_STAGIAIRE");
            entity.Property(e => e.NiveauOuEchelon)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("NIVEAU_OU_ECHELON");
            entity.Property(e => e.NomFormateur)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("NOM_FORMATEUR");
            entity.Property(e => e.NombreHeuresEnDistanciel).HasColumnName("NOMBRE_HEURES_EN_DISTANCIEL");
            entity.Property(e => e.NumDeclarDossier)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("NUM_DECLAR_DOSSIER");
            entity.Property(e => e.NumVersion).HasColumnName("NUM_VERSION");
            entity.Property(e => e.NumeroModuleDossier).HasColumnName("NUMERO_MODULE_DOSSIER");
            entity.Property(e => e.ParticipationObligatoireEmployeur)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("PARTICIPATION_OBLIGATOIRE_EMPLOYEUR");
            entity.Property(e => e.PassageDiplome).HasColumnName("PASSAGE_DIPLOME");
            entity.Property(e => e.PoursuiteFormationSuiteRupture).HasColumnName("POURSUITE_FORMATION_SUITE_RUPTURE");
            entity.Property(e => e.PrenomFormateur)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("PRENOM_FORMATEUR");
            entity.Property(e => e.Principal).HasColumnName("PRINCIPAL");
            entity.Property(e => e.PublicPrioritaire).HasColumnName("PUBLIC_PRIORITAIRE");
            entity.Property(e => e.RatioHeuresEnDistanciel)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("RATIO_HEURES_EN_DISTANCIEL");
            entity.Property(e => e.Reference)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("REFERENCE");
            entity.Property(e => e.Rncp).HasColumnName("RNCP");
            entity.Property(e => e.SiretEmployeur)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("SIRET_EMPLOYEUR");
            entity.Property(e => e.TauxHoraireMax)
                .HasColumnType("decimal(12, 4)")
                .HasColumnName("TAUX_HORAIRE_MAX");
            entity.Property(e => e.TauxHoraireMin)
                .HasColumnType("decimal(12, 4)")
                .HasColumnName("TAUX_HORAIRE_MIN");
            entity.Property(e => e.UaiOfEtablissementDossier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UAI_OF_ETABLISSEMENT_DOSSIER");
            entity.HasOne(d => d.IdOfEtablissementNavigation).WithMany(p => p.DisDossierModules)
                .HasForeignKey(d => d.IdOfEtablissement)
                .HasConstraintName("FK_DIS_DOSSIER_MODULE_OF_ETABLISSEMENT");

            entity.HasOne(d => d.IdTauxTvaNavigation).WithMany(p => p.DisDossierModules)
                .HasForeignKey(d => d.IdTauxTva)
                .HasConstraintName("FK_DIS_DOSSIER_MODULE_REF_TAUX_TVA");
            entity.HasOne(d => d.DisDossier).WithMany(p => p.DisDossierModules)
                .HasForeignKey(d => new { d.IdDossier, d.NumVersion })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_DOSSIER_MODULE_DIS_DOSSIER");
        });

        modelBuilder.Entity<DisDossierChiffrage>(entity =>
        {
            entity.HasKey(e => new { e.IdDossier, e.NumVersion, e.IdDossierModule, e.IdTypeCout });

            entity.ToTable("DIS_DOSSIER_CHIFFRAGE");

            entity.HasIndex(e => e.IdDossierModule, "IX_DIS_DOSSIER_CHIFFRAGE_ID_DOSSIER_MODULE");

            entity.Property(e => e.IdDossier).HasColumnName("ID_DOSSIER");
            entity.Property(e => e.NumVersion).HasColumnName("NUM_VERSION");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdTypeCout).HasColumnName("ID_TYPE_COUT");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(600)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DureeCalculee)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_CALCULEE");
            entity.Property(e => e.DureeDemandee)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_DEMANDEE");
            entity.Property(e => e.DureeJour)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_JOUR");
            entity.Property(e => e.DureeJourCalculee)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_JOUR_CALCULEE");
            entity.Property(e => e.DureePec)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PEC");
            entity.Property(e => e.IdTypeDestinataire)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ID_TYPE_DESTINATAIRE");
            entity.Property(e => e.MntDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_DEMANDE");
            entity.Property(e => e.MntTauxHt)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("MNT_TAUX_HT");
            entity.Property(e => e.MntValeurHt)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_HT");
            entity.Property(e => e.MntValeurHtCalcule)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_HT_CALCULE");
            entity.Property(e => e.MntValeurHtDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_HT_DEMANDE");
            entity.Property(e => e.MntValeurHtPec)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_HT_PEC");
            entity.Property(e => e.MntValeurTtc)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_TTC");
            entity.Property(e => e.MntValeurTtcCalcule)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_TTC_CALCULE");
            entity.Property(e => e.MntValeurTtcDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_TTC_DEMANDE");
            entity.Property(e => e.MntValeurTtcPec)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MNT_VALEUR_TTC_PEC");
            entity.Property(e => e.TauxHtCalcule)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_HT_CALCULE");
            entity.Property(e => e.TauxHtDemande)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_HT_DEMANDE");
            entity.Property(e => e.TauxHtPec)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_HT_PEC");
            entity.Property(e => e.TauxTtcCalcule)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_TTC_CALCULE");
            entity.Property(e => e.TauxTtcDemande)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_TTC_DEMANDE");
            entity.Property(e => e.TauxTtcPec)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_TTC_PEC");
            entity.Property(e => e.TauxTva)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TAUX_TVA");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisDossierChiffrages)
                .HasForeignKey(d => d.IdDossierModule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_DOSSIER_CHIFFRAGE_DIS_DOSSIER_MODULE");
        });
        modelBuilder.Entity<DisDossierChiffrageDuree>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DIS_DOSSIER_CHIFFRAGE_DUREE_1");

            entity.ToTable("DIS_DOSSIER_CHIFFRAGE_DUREE");

            entity.HasIndex(e => new { e.IdDossierModule, e.IdIndividuAdhEtablissement, e.Actif }, "DIS_DOSSIER_CHIFFRAGE_DUREE_MODULE_INDIVIDU_ADH_ETABLISSEMENT_ACTIF");

            entity.HasIndex(e => new { e.IdDossierModule, e.IdIndividuAdhEtablissement }, "IX_DIS_DOSSIER_CHIFFRAGE_DUREE_MODULE_INDIVIDU_ADH_ETABLISSEMENT");

            entity.HasIndex(e => new { e.IdDossier, e.NumVersion, e.IdDossierModule, e.IdIndividuAdhEtablissement }, "ix_dis_dossier_chiff_duree_1");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(600)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DureeAfestDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_AFEST_DEMANDE");
            entity.Property(e => e.DureeAfestEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_AFEST_ENGAGE");
            entity.Property(e => e.DureeCpfDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_CPF_DEMANDE");
            entity.Property(e => e.DureeCpfEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_CPF_ENGAGE");
            entity.Property(e => e.DureeDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_DEMANDE");
            entity.Property(e => e.DureeDifDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_DIF_DEMANDE");
            entity.Property(e => e.DureeDifEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_DIF_ENGAGE");
            entity.Property(e => e.DureeEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_ENGAGE");
            entity.Property(e => e.DureeFoadDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_FOAD_DEMANDE");
            entity.Property(e => e.DureeFoadEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_FOAD_ENGAGE");
            entity.Property(e => e.DureeHttDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_HTT_DEMANDE");
            entity.Property(e => e.DureeHttEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_HTT_ENGAGE");
            entity.Property(e => e.DureePpDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PP_DEMANDE");
            entity.Property(e => e.DureePpEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PP_ENGAGE");
            entity.Property(e => e.DureeProaDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PROA_DEMANDE");
            entity.Property(e => e.DureeProaEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PROA_ENGAGE");
            entity.Property(e => e.DureeTotalCpfAbondeeDemande)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_TOTAL_CPF_ABONDEE_DEMANDE");
            entity.Property(e => e.DureeTotalCpfAbondeeEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_TOTAL_CPF_ABONDEE_ENGAGE");
            entity.Property(e => e.IdDossier).HasColumnName("ID_DOSSIER");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdIndividuAdhEtablissement).HasColumnName("ID_INDIVIDU_ADH_ETABLISSEMENT");
            entity.Property(e => e.IdOperation).HasColumnName("ID_OPERATION");
            entity.Property(e => e.IdOperationSouhaitee).HasColumnName("ID_OPERATION_SOUHAITEE");
            entity.Property(e => e.IdTransactionAjustement).HasColumnName("ID_TRANSACTION_AJUSTEMENT");
            entity.Property(e => e.NumVersion).HasColumnName("NUM_VERSION");
            entity.Property(e => e.TauxAfest)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_AFEST");
            entity.Property(e => e.TauxCpf)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_CPF");
            entity.Property(e => e.TauxCpfAbondee)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_CPF_ABONDEE");
            entity.Property(e => e.TauxCpro)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_CPRO");
            entity.Property(e => e.TauxCproAdh)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_CPRO_ADH");
            entity.Property(e => e.TauxCproOf)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_CPRO_OF");
            entity.Property(e => e.TauxDif)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_DIF");
            entity.Property(e => e.TauxFoad)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_FOAD");
            entity.Property(e => e.TauxFonctionTutorale)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_FONCTION_TUTORALE");
            entity.Property(e => e.TauxIndemniteTutorale)
                .HasColumnType("decimal(16, 2)")
                .HasColumnName("TAUX_INDEMNITE_TUTORALE");
            entity.Property(e => e.TauxPp)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_PP");
            entity.Property(e => e.TauxProa)
                .HasColumnType("decimal(16, 6)")
                .HasColumnName("TAUX_PROA");
            entity.Property(e => e.TauxProaAdh)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_PROA_ADH");
            entity.Property(e => e.TauxProaOf)
                .HasColumnType("decimal(14, 10)")
                .HasColumnName("TAUX_PROA_OF");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisDossierChiffrageDurees)
                .HasForeignKey(d => d.IdDossierModule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_DOSSIER_CHIFFRAGE_DUREE_DETAIL_DIS_DOSSIER_MODULE");
        });
        modelBuilder.Entity<DisDossierStagiaire>(entity =>
        {
            entity.HasKey(e => new { e.IdIndividu, e.IdIndividuAdhEtablissement, e.IdDossier, e.NumVersion });

            entity.ToTable("DIS_DOSSIER_STAGIAIRE");

            entity.HasIndex(e => e.IdEtatDossierCpf, "IX_DIS_DOSSIER_STAGIAIRE_COMPLET");

            entity.HasIndex(e => e.DateCreation, "IX_DIS_DOSSIER_STAGIAIRE_DATE_CREATION_MULTI");

            entity.HasIndex(e => e.DateDebutContrat, "IX_DIS_DOSSIER_STAGIAIRE_DATE_DEBUT_CONTRAT");

            entity.HasIndex(e => e.Id, "IX_DIS_DOSSIER_STAGIAIRE_ID");

            entity.HasIndex(e => e.DateDebut, "IX_DIS_DOSSIER_STAGIAIRE_ID_DOSSIER_ID_IND_INDIVIDU_ADH_ETAB");

            entity.HasIndex(e => e.Id, "IX_DIS_DOSSIER_STAGIAIRE_ID_INCLUDE_PK_DATES_NIR_ID_ETAT_DOSSIER_CPF");

            entity.HasIndex(e => new { e.IdDossier, e.NumVersion }, "IX_DIS_DOSSIER_STAGIAIRE_ID_INDIVIDU");

            entity.HasIndex(e => e.IdIndividuAdhEtablissement, "IX_DIS_DOSSIER_STAGIAIRE_ID_INDIVIDU_ADH_ETABLISSEMENT");

            entity.Property(e => e.IdIndividu).HasColumnName("ID_INDIVIDU");
            entity.Property(e => e.IdIndividuAdhEtablissement).HasColumnName("ID_INDIVIDU_ADH_ETABLISSEMENT");
            entity.Property(e => e.IdDossier).HasColumnName("ID_DOSSIER");
            entity.Property(e => e.NumVersion).HasColumnName("NUM_VERSION");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.Adresse1)
                .HasMaxLength(38)
                .IsUnicode(false)
                .HasColumnName("ADRESSE_1");
            entity.Property(e => e.Adresse2)
                .HasMaxLength(38)
                .IsUnicode(false)
                .HasColumnName("ADRESSE_2");
            entity.Property(e => e.Adresse3)
                .HasMaxLength(43)
                .IsUnicode(false)
                .HasColumnName("ADRESSE_3");
            entity.Property(e => e.Adresse4)
                .HasMaxLength(38)
                .IsUnicode(false)
                .HasColumnName("ADRESSE_4");
            entity.Property(e => e.Boeth).HasColumnName("BOETH");
            entity.Property(e => e.BureauDistrib)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BUREAU_DISTRIB");
            entity.Property(e => e.ClassificationEmploi)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CLASSIFICATION_EMPLOI");
            entity.Property(e => e.CodePostal)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODE_POSTAL");
            entity.Property(e => e.CodePostalNaissance)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODE_POSTAL_NAISSANCE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.CoefficientCcn)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COEFFICIENT_CCN");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.CommuneNaissance)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COMMUNE_NAISSANCE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateDebut)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT");
            entity.Property(e => e.DateDebutChomagePartiel)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_CHOMAGE_PARTIEL");
            entity.Property(e => e.DateDebutContrat)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_CONTRAT");
            entity.Property(e => e.DateDebutExecutionContrat)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_EXECUTION_CONTRAT");
            entity.Property(e => e.DateDebutHandicape)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_HANDICAPE");
            entity.Property(e => e.DateDebutIndemnisation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_INDEMNISATION");
            entity.Property(e => e.DateDebutVieActive)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_VIE_ACTIVE");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN");
            entity.Property(e => e.DateFinChomagePartiel)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN_CHOMAGE_PARTIEL");
            entity.Property(e => e.DateFinContrat)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN_CONTRAT");
            entity.Property(e => e.DateFinHandicape)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN_HANDICAPE");
            entity.Property(e => e.DateFinIndemnisation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN_INDEMNISATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DateNaissance)
                .HasColumnType("datetime")
                .HasColumnName("DATE_NAISSANCE");
            entity.Property(e => e.DateNaissanceEncoded)
                .HasColumnType("datetime")
                .HasColumnName("DATE_NAISSANCE_ENCODED");
            entity.Property(e => e.DepartementTravailCpf)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("DEPARTEMENT_TRAVAIL_CPF");
            entity.Property(e => e.Duree)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE");
            entity.Property(e => e.DureeAfest)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_AFEST");
            entity.Property(e => e.DureeCpf)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_CPF");
            entity.Property(e => e.DureeDif)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_DIF");
            entity.Property(e => e.DureeFoad)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_FOAD");
            entity.Property(e => e.DureeHebdomadaireTravailHeures)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_HEBDOMADAIRE_TRAVAIL_HEURES");
            entity.Property(e => e.DureeHebdomadaireTravailMinutes)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_HEBDOMADAIRE_TRAVAIL_MINUTES");
            entity.Property(e => e.DureeHtt)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_HTT");
            entity.Property(e => e.DureeMoisPoleEmploi)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_MOIS_POLE_EMPLOI");
            entity.Property(e => e.DureePeriodeEssai)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PERIODE_ESSAI");
            entity.Property(e => e.DureePp)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PP");
            entity.Property(e => e.DureeProa)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_PROA");
            entity.Property(e => e.DureeTotalCpfAbondee)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("DUREE_TOTAL_CPF_ABONDEE");
            entity.Property(e => e.EMail)
                .HasMaxLength(320)
                .IsUnicode(false)
                .HasColumnName("E_MAIL");
            entity.Property(e => e.EmploiOccupe)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EMPLOI_OCCUPE");
            entity.Property(e => e.EquivalenceJeune).HasColumnName("EQUIVALENCE_JEUNE");
            entity.Property(e => e.EstDpc).HasColumnName("EST_DPC");
            entity.Property(e => e.ExtensionBoe).HasColumnName("EXTENSION_BOE");
            entity.Property(e => e.Gsm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GSM");
            entity.Property(e => e.GuidDiplomePlusEleve)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GUID_DIPLOME_PLUS_ELEVE");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IdBeneficiaireHandicape).HasColumnName("ID_BENEFICIAIRE_HANDICAPE");
            entity.Property(e => e.IdCategorieAction).HasColumnName("ID_CATEGORIE_ACTION");
            entity.Property(e => e.IdCsp).HasColumnName("ID_CSP");
            entity.Property(e => e.IdDiplomeObtenu).HasColumnName("ID_DIPLOME_OBTENU");
            entity.Property(e => e.IdDiplomeVise).HasColumnName("ID_DIPLOME_VISE");
            entity.Property(e => e.IdDossierCpf)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("ID_DOSSIER_CPF");
            entity.Property(e => e.IdEtatDossierCpf).HasColumnName("ID_ETAT_DOSSIER_CPF");
            entity.Property(e => e.IdExterneIndividu)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("ID_EXTERNE_INDIVIDU");
            entity.Property(e => e.IdFamilleMetier).HasColumnName("ID_FAMILLE_METIER");
            entity.Property(e => e.IdHandicape).HasColumnName("ID_HANDICAPE");
            entity.Property(e => e.IdIndividuTuteur).HasColumnName("ID_INDIVIDU_TUTEUR");
            entity.Property(e => e.IdInscritPoleEmploi).HasColumnName("ID_INSCRIT_POLE_EMPLOI");
            entity.Property(e => e.IdMetier).HasColumnName("ID_METIER");
            entity.Property(e => e.IdNaf)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ID_NAF");
            entity.Property(e => e.IdNationalite).HasColumnName("ID_NATIONALITE");
            entity.Property(e => e.IdNationaliteDiplomePlusEleve).HasColumnName("ID_NATIONALITE_DIPLOME_PLUS_ELEVE");
            entity.Property(e => e.IdNatureContrat).HasColumnName("ID_NATURE_CONTRAT");
            entity.Property(e => e.IdNiveauDiplomePlusEleveObtenu).HasColumnName("ID_NIVEAU_DIPLOME_PLUS_ELEVE_OBTENU");
            entity.Property(e => e.IdNiveauFormation).HasColumnName("ID_NIVEAU_FORMATION");
            entity.Property(e => e.IdPays).HasColumnName("ID_PAYS");
            entity.Property(e => e.IdPublicSpecifique).HasColumnName("ID_PUBLIC_SPECIFIQUE");
            entity.Property(e => e.IdRomeDetail)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ID_ROME_DETAIL");
            entity.Property(e => e.IdSexe).HasColumnName("ID_SEXE");
            entity.Property(e => e.IdSituation).HasColumnName("ID_SITUATION");
            entity.Property(e => e.IdSituationHandicap).HasColumnName("ID_SITUATION_HANDICAP");
            entity.Property(e => e.IdSituationSpecifique).HasColumnName("ID_SITUATION_SPECIFIQUE");
            entity.Property(e => e.IdStatutSalarie).HasColumnName("ID_STATUT_SALARIE");
            entity.Property(e => e.IdTiersAccompagnateur).HasColumnName("ID_TIERS_ACCOMPAGNATEUR");
            entity.Property(e => e.IdTypeDuree).HasColumnName("ID_TYPE_DUREE");
            entity.Property(e => e.IdTypeMinimumSocial).HasColumnName("ID_TYPE_MINIMUM_SOCIAL");
            entity.Property(e => e.IdTypeStagiaire).HasColumnName("ID_TYPE_STAGIAIRE");
            entity.Property(e => e.IntituleDerniereCertification)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("INTITULE_DERNIERE_CERTIFICATION");
            entity.Property(e => e.LibelleFonction)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LIBELLE_FONCTION");
            entity.Property(e => e.Metier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("METIER");
            entity.Property(e => e.MontantSalaire)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_SALAIRE");
            entity.Property(e => e.MontantTotalTtcCpfAbonde)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_TOTAL_TTC_CPF_ABONDE");
            entity.Property(e => e.Nir)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("NIR");
            entity.Property(e => e.Nir13)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("NIR_13");
            entity.Property(e => e.NiveauCcn)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("NIVEAU_CCN");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM");
            entity.Property(e => e.NomEncoded)
                .HasMaxLength(255)
                .HasColumnName("NOM_ENCODED");
            entity.Property(e => e.NomNaissance)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_NAISSANCE");
            entity.Property(e => e.NomNaissanceRecherche)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_NAISSANCE_RECHERCHE");
            entity.Property(e => e.NomRecherche)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_RECHERCHE");
            entity.Property(e => e.NomService)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("NOM_SERVICE");
            entity.Property(e => e.NombreStagiairesFictifs).HasColumnName("NOMBRE_STAGIAIRES_FICTIFS");
            entity.Property(e => e.NumInscriptionPoleEmploi)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("NUM_INSCRIPTION_POLE_EMPLOI");
            entity.Property(e => e.NumRpps)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("NUM_RPPS");
            entity.Property(e => e.NumeroIde)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("NUMERO_IDE");
            entity.Property(e => e.ObtenuDiplomePlusEleve).HasColumnName("OBTENU_DIPLOME_PLUS_ELEVE");
            entity.Property(e => e.PrecisionSituationSpecifique)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRECISION_SITUATION_SPECIFIQUE");
            entity.Property(e => e.Prenom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRENOM");
            entity.Property(e => e.PrenomEncoded)
                .HasMaxLength(255)
                .HasColumnName("PRENOM_ENCODED");
            entity.Property(e => e.PrenomRecherche)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRENOM_RECHERCHE");
            entity.Property(e => e.Rome)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ROME");
            entity.Property(e => e.SalaireChargeHoraire)
                .HasColumnType("money")
                .HasColumnName("SALAIRE_CHARGE_HORAIRE");
            entity.Property(e => e.SalaireDateReference)
                .HasColumnType("datetime")
                .HasColumnName("SALAIRE_DATE_REFERENCE");
            entity.Property(e => e.TauxChargePatronale)
                .HasColumnType("decimal(9, 4)")
                .HasColumnName("TAUX_CHARGE_PATRONALE");
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TELEPHONE");
            entity.Property(e => e.TuteurEmploi)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TUTEUR_EMPLOI");

            entity.HasOne(d => d.IdIndividuAdhEtablissementNavigation).WithMany(p => p.DisDossierStagiaires)
                .HasForeignKey(d => d.IdIndividuAdhEtablissement)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_DOSSIER_STAGIAIRE_IND_INDIVIDU_ADH_ETABLISSEMENT");

            entity.HasOne(d => d.DisDossier).WithMany(p => p.DisDossierStagiaires)
                .HasForeignKey(d => new { d.IdDossier, d.NumVersion })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_DOSSIER_STAGIAIRE_DIS_DOSSIER");
        });

        modelBuilder.Entity<DisFacture>(entity =>
        {
            entity.ToTable("DIS_FACTURE");

            entity.HasIndex(e => e.CodeUtilisateurModification, "IX_DIS_FACTURE_CODE_UTILISATEUR_MODIFICATION_ID");

            entity.HasIndex(e => new { e.IdEtatFacture, e.IdOrgSiteAffecte }, "IX_DIS_FACTURE_ETAT_ET_GUH_MULTI");

            entity.HasIndex(e => e.IdAcompte, "IX_DIS_FACTURE_ID_ACOMPTE");

            entity.HasIndex(e => e.IdAdhEtablissement, "IX_DIS_FACTURE_ID_ADH_ETABLISSEMENT");

            entity.HasIndex(e => new { e.IdEtatFacture, e.DateCreation }, "IX_DIS_FACTURE_ID_ETAT_FACTURE_DATE_CREATION");

            entity.HasIndex(e => e.IdEtatFacture, "IX_DIS_FACTURE_ID_ETAT_FACTURE_INCLUDE");

            entity.HasIndex(e => e.IdFactureLiee, "IX_DIS_FACTURE_ID_FACTURE_LIEE");

            entity.HasIndex(e => e.IdMouvementDetail, "IX_DIS_FACTURE_ID_MOUVEMENT_DETAIL");

            entity.HasIndex(e => e.IdOfEtablissement, "IX_DIS_FACTURE_ID_OF_ETABLISSEMENT");

            entity.HasIndex(e => e.IdTypeFacture, "IX_DIS_FACTURE_ID_TYPE_FACTURE");

            entity.HasIndex(e => e.MontantTtc, "IX_DIS_FACTURE_MONTANT_TTC");

            entity.HasIndex(e => new { e.IdOrgSiteAffecte, e.Reference }, "ix_dis_facture_1");

            entity.HasIndex(e => e.IdAdresse, "ix_paja_facture_adresse");

            entity.HasIndex(e => e.IdTransaction, "ix_paja_facture_transaction");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.CommentaireExtranet)
                .HasMaxLength(2800)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE_EXTRANET");
            entity.Property(e => e.CompteBancaireSpecifique)
                .HasMaxLength(34)
                .IsUnicode(false)
                .HasColumnName("COMPTE_BANCAIRE_SPECIFIQUE");
            entity.Property(e => e.DateAvoir)
                .HasColumnType("datetime")
                .HasColumnName("DATE_AVOIR");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateFacture)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FACTURE");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DateReceptionAvoir)
                .HasColumnType("datetime")
                .HasColumnName("DATE_RECEPTION_AVOIR");
            entity.Property(e => e.DateReceptionFacture)
                .HasColumnType("datetime")
                .HasColumnName("DATE_RECEPTION_FACTURE");
            entity.Property(e => e.IbanGuh)
                .HasMaxLength(34)
                .IsUnicode(false)
                .HasColumnName("IBAN_GUH");
            entity.Property(e => e.IdAcompte).HasColumnName("ID_ACOMPTE");
            entity.Property(e => e.IdAdhEtablissement).HasColumnName("ID_ADH_ETABLISSEMENT");
            entity.Property(e => e.IdAdresse).HasColumnName("ID_ADRESSE");
            entity.Property(e => e.IdContact).HasColumnName("ID_CONTACT");
            entity.Property(e => e.IdEtatFacture).HasColumnName("ID_ETAT_FACTURE");
            entity.Property(e => e.IdFactureLiee).HasColumnName("ID_FACTURE_LIEE");
            entity.Property(e => e.IdIndividu).HasColumnName("ID_INDIVIDU");
            entity.Property(e => e.IdModerglt).HasColumnName("ID_MODERGLT");
            entity.Property(e => e.IdMouvementDetail).HasColumnName("ID_MOUVEMENT_DETAIL");
            entity.Property(e => e.IdOfEtablissement).HasColumnName("ID_OF_ETABLISSEMENT");
            entity.Property(e => e.IdOrgSiteAffecte).HasColumnName("ID_ORG_SITE_AFFECTE");
            entity.Property(e => e.IdOrgSiteInitiateur).HasColumnName("ID_ORG_SITE_INITIATEUR");
            entity.Property(e => e.IdRibBenef).HasColumnName("ID_RIB_BENEF");
            entity.Property(e => e.IdSource).HasColumnName("ID_SOURCE");
            entity.Property(e => e.IdSuiviPar)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("ID_SUIVI_PAR");
            entity.Property(e => e.IdTieEntiteTiers).HasColumnName("ID_TIE_ENTITE_TIERS");
            entity.Property(e => e.IdTransaction).HasColumnName("ID_TRANSACTION");
            entity.Property(e => e.IdTransactionCourrier).HasColumnName("ID_TRANSACTION_COURRIER");
            entity.Property(e => e.IdTypeFacture).HasColumnName("ID_TYPE_FACTURE");
            entity.Property(e => e.IdWeb)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID_WEB");
            entity.Property(e => e.MontantAvoirHt)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_AVOIR_HT");
            entity.Property(e => e.MontantAvoirTtc)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_AVOIR_TTC");
            entity.Property(e => e.MontantHt)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_HT");
            entity.Property(e => e.MontantTtc)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_TTC");
            entity.Property(e => e.NonPriseEnChargeAcompte).HasColumnName("NON_PRISE_EN_CHARGE_ACOMPTE");
            entity.Property(e => e.OrdreCheque)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ORDRE_CHEQUE");
            entity.Property(e => e.Reference)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REFERENCE");
            entity.Property(e => e.ReferenceAvoir)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REFERENCE_AVOIR");

            entity.HasOne(d => d.IdAdhEtablissementNavigation).WithMany(p => p.DisFactures)
                .HasForeignKey(d => d.IdAdhEtablissement)
                .HasConstraintName("FK_DIS_FACTURE_ADH_ETABLISSEMENT");

            entity.HasOne(d => d.IdFactureLieeNavigation).WithMany(p => p.InverseIdFactureLieeNavigation)
                .HasForeignKey(d => d.IdFactureLiee)
                .HasConstraintName("FK_DIS_FACTURE_DIS_FACTURE");
        });

        modelBuilder.Entity<DisFactureDossierChiffrage>(entity =>
        {
            entity.ToTable("DIS_FACTURE_DOSSIER_CHIFFRAGE");

            entity.HasIndex(e => e.IdFacture, "DIS_FACTURE_DOSSIER_CHIFFRAGE_FACTURE");

            entity.HasIndex(e => e.IdBudget, "IX_DIS_FACTURE_DOSSIER_CHIFFRAGE");

            entity.HasIndex(e => e.IdBudget, "IX_DIS_FACTURE_DOSSIER_CHIFFRAGE_ID_BUDGET");

            entity.HasIndex(e => e.IdBudget, "IX_DIS_FACTURE_DOSSIER_CHIFFRAGE_ID_BUDGET_MONTANT_HT");

            entity.HasIndex(e => e.IdFacture, "IX_DIS_FACTURE_DOSSIER_CHIFFRAGE_ID_FACTURE");

            entity.HasIndex(e => e.IdFacture, "IX_DIS_FACTURE_DOSSIER_CHIFFRAGE_ID_FACTURE_2");

            entity.HasIndex(e => e.IdFinancement, "IX_DIS_FACTURE_DOSSIER_CHIFFRAGE_ID_FINANCEMENT");

            entity.HasIndex(e => new { e.IdDossierModule, e.IdFinancement, e.IdIndividuAdhEtablissement, e.IdFacture }, "ix_dis_dossier_chiffrage_1");

            entity.HasIndex(e => new { e.IdFacture, e.IdDossierModule, e.IdIndividuAdhEtablissement, e.IdFinancement }, "ix_dis_fact_doss_chiffrage1");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdBudget).HasColumnName("ID_BUDGET");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdFacture).HasColumnName("ID_FACTURE");
            entity.Property(e => e.IdFinancement).HasColumnName("ID_FINANCEMENT");
            entity.Property(e => e.IdIndividuAdhEtablissement).HasColumnName("ID_INDIVIDU_ADH_ETABLISSEMENT");
            entity.Property(e => e.MontantHt)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_HT");
            entity.Property(e => e.MontantTtc)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_TTC");
            entity.Property(e => e.TauxTva)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TAUX_TVA");

            entity.HasOne(d => d.IdBudgetNavigation).WithMany(p => p.DisFactureDossierChiffrages)
                .HasForeignKey(d => d.IdBudget)
                .HasConstraintName("FK_DIS_FACTURE_DOSSIER_CHIFFRAGE_FIN_BUDGET");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisFactureDossierChiffrages)
                .HasForeignKey(d => d.IdDossierModule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_FACTURE_DOSSIER_CHIFFRAGE_DIS_DOSSIER_MODULE");

            entity.HasOne(d => d.IdFactureNavigation).WithMany(p => p.DisFactureDossierChiffrages)
                .HasForeignKey(d => d.IdFacture)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_FACTURE_DOSSIER_CHIFFRAGE_DIS_FACTURE");

            entity.HasOne(d => d.IdFinancementNavigation).WithMany(p => p.DisFactureDossierChiffrages)
                .HasForeignKey(d => d.IdFinancement)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_FACTURE_DOSSIER_CHIFFRAGE_FIN_PLAN_FINANCEMENT");

            entity.HasOne(d => d.IdIndividuAdhEtablissementNavigation).WithMany(p => p.DisFactureDossierChiffrages)
                .HasForeignKey(d => d.IdIndividuAdhEtablissement)
                .HasConstraintName("FK_DIS_FACTURE_DOSSIER_CHIFFRAGE_IND_INDIVIDU_ADH_ETABLISSEMENT");
        });

        modelBuilder.Entity<DisFactureAttestation>(entity =>
        {
            entity.ToTable("DIS_FACTURE_ATTESTATION");

            entity.HasIndex(e => e.IdAttestation, "IX_DIS_FACTURE_ATTESTATION_ID_ATTESTATION");
           
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdFacture).HasColumnName("ID_FACTURE");
            entity.Property(e => e.IdAttestation).HasColumnName("ID_ATTESTATION");
          
        });

        modelBuilder.Entity<DisPaiement>(entity =>
        {
            entity.ToTable("DIS_PAIEMENT");

            entity.HasIndex(e => e.MontantTtc, "IX_DIS_PAIEMENT_MONTANT_TTC");

            entity.HasIndex(e => new { e.NomFichier, e.MontantTtc }, "IX_DIS_PAIEMENT_NOM_FICHIER_MONTANT_TTC");

            entity.HasIndex(e => e.ReferencePaiement, "IX_DIS_PAIEMENT_REFERENCE_PAIEMENT_ID");

            entity.HasIndex(e => e.IdPaiementAnnul, "ix_dis_paiement_1");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CodeType)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("CODE_TYPE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(5000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateEncaissement)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ENCAISSEMENT");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DatePaiement)
                .HasColumnType("datetime")
                .HasColumnName("DATE_PAIEMENT");
            entity.Property(e => e.IbanEmetteurPaiement)
                .HasMaxLength(34)
                .IsUnicode(false)
                .HasColumnName("IBAN_EMETTEUR_PAIEMENT");
            entity.Property(e => e.IdPaiementAnnul).HasColumnName("ID_PAIEMENT_ANNUL");
            entity.Property(e => e.MontantTtc)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_TTC");
            entity.Property(e => e.NomFichier)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("NOM_FICHIER");
            entity.Property(e => e.ReferencePaiement)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("REFERENCE_PAIEMENT");

            entity.HasOne(d => d.IdPaiementAnnulNavigation).WithMany(p => p.InverseIdPaiementAnnulNavigation)
                .HasForeignKey(d => d.IdPaiementAnnul)
                .HasConstraintName("FK_FIN_PAIEMENT_FIN_PAIEMENT_ANNUL");
        });

        modelBuilder.Entity<DisReglement>(entity =>
        {
            entity.ToTable("DIS_REGLEMENT");

            entity.HasIndex(e => new { e.TypeBenef, e.IdBenef }, "IX_DIS_REGLEMENT_BENEF");

            entity.HasIndex(e => e.IdBudget, "IX_DIS_REGLEMENT_ID_BUDGET");

            entity.HasIndex(e => new { e.IdFacture, e.IdModerglt }, "IX_DIS_REGLEMENT_ID_FACTURE_ID_MODERGLT");

            entity.HasIndex(e => e.IdFinancement, "IX_DIS_REGLEMENT_ID_FINANCEMENT");

            entity.HasIndex(e => new { e.IdDossierModule, e.IdFinancement, e.IdIndividuAdhEtablissement }, "IX_DIS_REGLEMENT_ID_INDIVIDU");

            entity.HasIndex(e => e.IdIndividuAdhEtablissement, "IX_DIS_REGLEMENT_ID_INDIVIDU_ADH_ETABLISSEMENT_INCLUDE");

            entity.HasIndex(e => e.IdModerglt, "IX_DIS_REGLEMENT_ID_MODERGLT");

            entity.HasIndex(e => e.IdModerglt, "IX_DIS_REGLEMENT_ID_MODERGLT_ID_PAIEMENT");

            entity.HasIndex(e => new { e.IdPaiement, e.IdFacture, e.IdFinancement }, "IX_DIS_REGLEMENT_ID_PAIEMENT");

            entity.HasIndex(e => e.IdPaiement, "IX_DIS_REGLEMENT_ID_PAIEMENT_COMPLET");

            entity.HasIndex(e => new { e.TypeBenef, e.IdBenef, e.IdPaiement }, "IX_DIS_REGLEMENT_TYPE_BENEF_ID_BENEF_ID_PAIEMENT");

            entity.HasIndex(e => new { e.IdFacture, e.IdDossierModule, e.IdFinancement }, "ix_dis_reglement_1");

            entity.HasIndex(e => e.IdModerglt, "ix_dis_reglement_2");

            entity.HasIndex(e => e.IdAdresse, "ix_paja_dossier_etablisement_adresse");

            entity.HasIndex(e => e.IdAdresse, "ix_paja_reglement_adresse");

            entity.HasIndex(e => e.IdTransaction, "ix_paja_reglement_transaction");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdAdresse).HasColumnName("ID_ADRESSE");
            entity.Property(e => e.IdBenef).HasColumnName("ID_BENEF");
            entity.Property(e => e.IdBudget).HasColumnName("ID_BUDGET");
            entity.Property(e => e.IdContact).HasColumnName("ID_CONTACT");
            entity.Property(e => e.IdDossierModule).HasColumnName("ID_DOSSIER_MODULE");
            entity.Property(e => e.IdFacture).HasColumnName("ID_FACTURE");
            entity.Property(e => e.IdFinancement).HasColumnName("ID_FINANCEMENT");
            entity.Property(e => e.IdIndividuAdhEtablissement).HasColumnName("ID_INDIVIDU_ADH_ETABLISSEMENT");
            entity.Property(e => e.IdModerglt).HasColumnName("ID_MODERGLT");
            entity.Property(e => e.IdPaiement).HasColumnName("ID_PAIEMENT");
            entity.Property(e => e.IdRibBenef).HasColumnName("ID_RIB_BENEF");
            entity.Property(e => e.IdTransaction).HasColumnName("ID_TRANSACTION");
            entity.Property(e => e.MontantHt)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_HT");
            entity.Property(e => e.MontantTtc)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_TTC");
            entity.Property(e => e.OrdreCheque)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ORDRE_CHEQUE");
            entity.Property(e => e.TauxTva)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TAUX_TVA");
            entity.Property(e => e.TypeBenef)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TYPE_BENEF");

            entity.HasOne(d => d.IdBudgetNavigation).WithMany(p => p.DisReglements)
                .HasForeignKey(d => d.IdBudget)
                .HasConstraintName("FK_DIS_REGLEMENT_FIN_BUDGET");

            entity.HasOne(d => d.IdDossierModuleNavigation).WithMany(p => p.DisReglements)
                .HasForeignKey(d => d.IdDossierModule)
                .HasConstraintName("FK_DIS_REGLEMENT_DIS_DOSSIER_MODULE");

            entity.HasOne(d => d.IdFactureNavigation).WithMany(p => p.DisReglements)
                .HasForeignKey(d => d.IdFacture)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIS_REGLEMENT_DIS_FACTURE");

            entity.HasOne(d => d.IdFinancementNavigation).WithMany(p => p.DisReglements)
                .HasForeignKey(d => d.IdFinancement)
                .HasConstraintName("FK_DIS_REGLEMENT_FIN_PLAN_FINANCEMENT");

            entity.HasOne(d => d.IdIndividuAdhEtablissementNavigation).WithMany(p => p.DisReglements)
                .HasForeignKey(d => d.IdIndividuAdhEtablissement)
                .HasConstraintName("FK_DIS_REGLEMENT_IND_INDIVIDU_ADH_ETABLISSEMENT");

            entity.HasOne(d => d.IdPaiementNavigation).WithMany(p => p.DisReglements)
                .HasForeignKey(d => d.IdPaiement)
                .HasConstraintName("FK_DIS_REGLEMENT_DIS_PAIEMENT");
        });

        modelBuilder.Entity<FinBudget>(entity =>
        {
            entity.ToTable("FIN_BUDGET");

            entity.HasIndex(e => new { e.IdPere, e.TypePere }, "IX_FIN_BUDGET_ID_PERE_TYPE_PERE");

            entity.HasIndex(e => new { e.IdTypeBudget, e.IdPere, e.TypePere, e.IdTailleEntreprise, e.AnneeFiscale }, "IX_FIN_BUDGET_ID_TYPE_BUDGET_ID_PERE_TYPE_PERE_ID_TAILLE_ENTREPRISE_ANNEE_FISCALE");

            entity.HasIndex(e => e.TypePere, "IX_FIN_BUDGET_TYPE_PERE");

            entity.HasIndex(e => new { e.TypePere, e.AnneeFiscale }, "IX_FIN_BUDGET_TYPE_PERE_ANNEE_FISCALE");

            entity.HasIndex(e => new { e.TypePere, e.AnneeFiscale, e.IdTypeBudget }, "IX_FIN_BUDGET_TYPE_PERE_ANNEE_FISCALE_ID_TYPE_BUDGET");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.AnneeFiscale).HasColumnName("ANNEE_FISCALE");
            entity.Property(e => e.AutorisationDecouvertEngagee)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("AUTORISATION_DECOUVERT_ENGAGEE");
            entity.Property(e => e.AutorisationDecouvertReelle)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("AUTORISATION_DECOUVERT_REELLE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdBudgetControle).HasColumnName("ID_BUDGET_CONTROLE");
            entity.Property(e => e.IdEnveloppeControle).HasColumnName("ID_ENVELOPPE_CONTROLE");
            entity.Property(e => e.IdPere).HasColumnName("ID_PERE");
            entity.Property(e => e.IdTailleEntreprise).HasColumnName("ID_TAILLE_ENTREPRISE");
            entity.Property(e => e.IdTypeBudget).HasColumnName("ID_TYPE_BUDGET");
            entity.Property(e => e.MontantDu)
                .HasColumnType("decimal(12, 4)")
                .HasColumnName("MONTANT_DU");
            entity.Property(e => e.MontantDuAutre)
                .HasColumnType("decimal(12, 4)")
                .HasColumnName("MONTANT_DU_AUTRE");
            entity.Property(e => e.MontantDuCalcule)
                .HasColumnType("decimal(13, 4)")
                .HasColumnName("MONTANT_DU_CALCULE");
            entity.Property(e => e.PlafondAutorise)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("PLAFOND_AUTORISE");
            entity.Property(e => e.TauxApplique)
                .HasColumnType("decimal(12, 4)")
                .HasColumnName("TAUX_APPLIQUE");
            entity.Property(e => e.TotalEngageEmploi)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_ENGAGE_EMPLOI");
            entity.Property(e => e.TotalEngageRessource)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_ENGAGE_RESSOURCE");
            entity.Property(e => e.TotalReelEmploi)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_REEL_EMPLOI");
            entity.Property(e => e.TotalReelRessource)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_REEL_RESSOURCE");
            entity.Property(e => e.TypePere)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TYPE_PERE");

            entity.HasOne(d => d.IdEnveloppeControleNavigation).WithMany(p => p.FinBudgets)
                .HasForeignKey(d => d.IdEnveloppeControle)
                .HasConstraintName("FK_FIN_BUDGET_FIN_ENVELOPPE");

            entity.HasOne(d => d.IdTypeBudgetNavigation).WithMany(p => p.FinBudgets)
                .HasForeignKey(d => d.IdTypeBudget)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FIN_BUDGET_REF_TYPE_BUDGET");
        });

        modelBuilder.Entity<FinEnveloppe>(entity =>
        {
            entity.ToTable("FIN_ENVELOPPE");

            entity.HasIndex(e => new { e.IdTypeEnveloppe, e.AnneeFiscale }, "IX_FIN_ENVELOPPE_ID_TYPE_ENVELOPPE_ANNEE_FISCALE");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.AnneeFiscale).HasColumnName("ANNEE_FISCALE");
            entity.Property(e => e.CodeType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODE_TYPE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.ControleNiveauPere).HasColumnName("CONTROLE_NIVEAU_PERE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateDebut)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT");
            entity.Property(e => e.DateDebutPaiement)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_PAIEMENT");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN");
            entity.Property(e => e.DateFinPaiement)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN_PAIEMENT");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdBranche).HasColumnName("ID_BRANCHE");
            entity.Property(e => e.IdBrancheSecteur).HasColumnName("ID_BRANCHE_SECTEUR");
            entity.Property(e => e.IdOrgSite).HasColumnName("ID_ORG_SITE");
            entity.Property(e => e.IdPere).HasColumnName("ID_PERE");
            entity.Property(e => e.IdTailleEntreprise).HasColumnName("ID_TAILLE_ENTREPRISE");
            entity.Property(e => e.IdTypeEnveloppe).HasColumnName("ID_TYPE_ENVELOPPE");
            entity.Property(e => e.Libelle)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.TauxAutoriseEngage)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TAUX_AUTORISE_ENGAGE");
            entity.Property(e => e.TauxAutoriseReel)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TAUX_AUTORISE_REEL");
            entity.Property(e => e.TotalEngageEmploi)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_ENGAGE_EMPLOI");
            entity.Property(e => e.TotalEngageRessource)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_ENGAGE_RESSOURCE");
            entity.Property(e => e.TotalReelEmploi)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_REEL_EMPLOI");
            entity.Property(e => e.TotalReelRessource)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("TOTAL_REEL_RESSOURCE");
            entity.Property(e => e.TraitementSpecifique).HasColumnName("TRAITEMENT_SPECIFIQUE");

            entity.HasOne(d => d.IdPereNavigation).WithMany(p => p.InverseIdPereNavigation)
                .HasForeignKey(d => d.IdPere)
                .HasConstraintName("FK_FIN_ENVELOPPE_FIN_ENVELOPPE");

            entity.HasOne(d => d.IdTypeEnveloppeNavigation).WithMany(p => p.FinEnveloppes)
                .HasForeignKey(d => d.IdTypeEnveloppe)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FIN_ENVELOPPE_REF_TYPE_ENVELOPPE");
        });

        modelBuilder.Entity<FinPlanFinancement>(entity =>
        {
            entity.ToTable("FIN_PLAN_FINANCEMENT");

            entity.HasIndex(e => e.Id, "IX_FIN_PLAN_FINANCEMENT_ID");

            entity.HasIndex(e => e.IdBudget, "IX_FIN_PLAN_FINANCEMENT_ID_BUDGET");

            entity.HasIndex(e => e.IdOperation, "IX_FIN_PLAN_FINANCEMENT_ID_OPERATION");

            entity.HasIndex(e => e.IdTypeCout, "IX_FIN_PLAN_FINANCEMENT_ID_TYPE_COUT");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.AnneeFiscale).HasColumnName("ANNEE_FISCALE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdBaseCalcul)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID_BASE_CALCUL");
            entity.Property(e => e.IdBudget).HasColumnName("ID_BUDGET");
            entity.Property(e => e.IdChoixCalcul)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID_CHOIX_CALCUL");
            entity.Property(e => e.IdEnveloppe).HasColumnName("ID_ENVELOPPE");
            entity.Property(e => e.IdOperation).HasColumnName("ID_OPERATION");
            entity.Property(e => e.IdTypeBudget).HasColumnName("ID_TYPE_BUDGET");
            entity.Property(e => e.IdTypeCout).HasColumnName("ID_TYPE_COUT");
            entity.Property(e => e.MontantPlafond)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("MONTANT_PLAFOND");
            entity.Property(e => e.Ordre).HasColumnName("ORDRE");
            entity.Property(e => e.OrdreCout).HasColumnName("ORDRE_COUT");
            entity.Property(e => e.PourcentagePlafond)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("POURCENTAGE_PLAFOND");
            entity.Property(e => e.Solde).HasColumnName("SOLDE");

            entity.HasOne(d => d.IdBudgetNavigation).WithMany(p => p.FinPlanFinancements)
                .HasForeignKey(d => d.IdBudget)
                .HasConstraintName("FK_FIN_PLAN_FINANCEMENT_FIN_BUDGET");

            entity.HasOne(d => d.IdEnveloppeNavigation).WithMany(p => p.FinPlanFinancements)
                .HasForeignKey(d => d.IdEnveloppe)
                .HasConstraintName("FK_FIN_PLAN_FINANCEMENT_FIN_ENVELOPPE");

            entity.HasOne(d => d.IdTypeBudgetNavigation).WithMany(p => p.FinPlanFinancements)
                .HasForeignKey(d => d.IdTypeBudget)
                .HasConstraintName("FK_FIN_PLAN_FINANCEMENT_REF_TYPE_BUDGET");
        });

        modelBuilder.Entity<IndIndividuAdhEtablissement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IND_INDIV_ADH");

            entity.ToTable("IND_INDIVIDU_ADH_ETABLISSEMENT");

            entity.HasIndex(e => e.IdEtablissement, "IX_IND_INDIVIDU_ADH_ETABLISSEMENT_ID_ETABLISSEMENT");

            entity.HasIndex(e => new { e.IdEtablissement, e.Actif, e.DateEntree }, "IX_IND_INDIVIDU_ADH_ETABLISSEMENT_ID_ETABLISSEMENT_ACTIF_DATE_ENTREE");

            entity.HasIndex(e => new { e.IdIndividu, e.Id }, "ix_ind_individu_adh_etab1");

            entity.HasIndex(e => new { e.Id, e.IdIndividu }, "ix_ind_individu_adh_etab2");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodePostalNaissance)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODE_POSTAL_NAISSANCE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.CommuneNaissance)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COMMUNE_NAISSANCE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateDebutChomagePartiel)
                .HasColumnType("datetime")
                .HasColumnName("DATE_DEBUT_CHOMAGE_PARTIEL");
            entity.Property(e => e.DateEntree)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ENTREE");
            entity.Property(e => e.DateFinChomagePartiel)
                .HasColumnType("datetime")
                .HasColumnName("DATE_FIN_CHOMAGE_PARTIEL");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.DateSortie)
                .HasColumnType("datetime")
                .HasColumnName("DATE_SORTIE");
            entity.Property(e => e.FonctionLibre)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("FONCTION_LIBRE");
            entity.Property(e => e.IdCsp).HasColumnName("ID_CSP");
            entity.Property(e => e.IdEtablissement).HasColumnName("ID_ETABLISSEMENT");
            entity.Property(e => e.IdFamilleMetier).HasColumnName("ID_FAMILLE_METIER");
            entity.Property(e => e.IdFonction).HasColumnName("ID_FONCTION");
            entity.Property(e => e.IdIndividu).HasColumnName("ID_INDIVIDU");
            entity.Property(e => e.IdNatureContrat).HasColumnName("ID_NATURE_CONTRAT");
            entity.Property(e => e.IdService).HasColumnName("ID_SERVICE");
            entity.Property(e => e.IdStatutSalarie).HasColumnName("ID_STATUT_SALARIE");
            entity.Property(e => e.Matricule)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("MATRICULE");
            entity.Property(e => e.Metier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("METIER");
            entity.Property(e => e.NomService)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("NOM_SERVICE");
            entity.Property(e => e.Rome)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ROME");
            entity.Property(e => e.SalaireChargeHoraire)
                .HasColumnType("money")
                .HasColumnName("SALAIRE_CHARGE_HORAIRE");
            entity.Property(e => e.SalaireDateReference)
                .HasColumnType("datetime")
                .HasColumnName("SALAIRE_DATE_REFERENCE");
            entity.Property(e => e.TauxChargePatronale)
                .HasColumnType("decimal(9, 4)")
                .HasColumnName("TAUX_CHARGE_PATRONALE");

            entity.HasOne(d => d.IdEtablissementNavigation).WithMany(p => p.IndIndividuAdhEtablissements)
                .HasForeignKey(d => d.IdEtablissement)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IND_INDIVIDU_ADH_ETABLISSEMENT_ADH_ETABLISSEMENT");
        });

        modelBuilder.Entity<RefSupport>(entity =>
        {
            entity.ToTable("REF_SUPPORT");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccesCreation).HasColumnName("ACCES_CREATION");
            entity.Property(e => e.AccesVisualisation).HasColumnName("ACCES_VISUALISATION");
            entity.Property(e => e.AccesVisualisationOf).HasColumnName("ACCES_VISUALISATION_OF");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.Alerte).HasColumnName("ALERTE");
            entity.Property(e => e.Code)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("CODE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.Comptable).HasColumnName("COMPTABLE");
            entity.Property(e => e.Consultation).HasColumnName("CONSULTATION");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdIndicateurValeur)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("ID_INDICATEUR_VALEUR");
            entity.Property(e => e.IdTypeDossier).HasColumnName("ID_TYPE_DOSSIER");
            entity.Property(e => e.Libelle)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.LibelleReduit)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("LIBELLE_REDUIT");
            entity.Property(e => e.LienExtranet)
                .HasMaxLength(5000)
                .IsUnicode(false)
                .HasColumnName("LIEN_EXTRANET");
            entity.Property(e => e.Priorite).HasColumnName("PRIORITE");
            entity.Property(e => e.TitreLien)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("TITRE_LIEN");
        });

        modelBuilder.Entity<RefTypeBudget>(entity =>
        {
            entity.ToTable("REF_TYPE_BUDGET");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CODE_TYPE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdDispositif).HasColumnName("ID_DISPOSITIF");
            entity.Property(e => e.IdSourceFinancementAgora).HasColumnName("ID_SOURCE_FINANCEMENT_AGORA");
            entity.Property(e => e.IdTypeFinancementCourrier).HasColumnName("ID_TYPE_FINANCEMENT_COURRIER");
            entity.Property(e => e.IdVolet).HasColumnName("ID_VOLET");
            entity.Property(e => e.Libelle)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.LibelleReduit)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("LIBELLE_REDUIT");
            entity.Property(e => e.Priorite).HasColumnName("PRIORITE");
        });

        modelBuilder.Entity<RefTypeEnveloppe>(entity =>
        {
            entity.ToTable("REF_TYPE_ENVELOPPE");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODE_TYPE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.Conventionnel).HasColumnName("CONVENTIONNEL");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.IdDispositif).HasColumnName("ID_DISPOSITIF");
            entity.Property(e => e.IdSourceFinancementAgora).HasColumnName("ID_SOURCE_FINANCEMENT_AGORA");
            entity.Property(e => e.IdTypeFinancementCourrier).HasColumnName("ID_TYPE_FINANCEMENT_COURRIER");
            entity.Property(e => e.Libelle)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.LibelleReduit)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("LIBELLE_REDUIT");
            entity.Property(e => e.Priorite).HasColumnName("PRIORITE");
            entity.Property(e => e.Subvention).HasColumnName("SUBVENTION");
        });

        modelBuilder.Entity<TraNomenclatureValeur>(entity =>
        {
            entity.HasKey(e => new { e.IdPere, e.TypePere, e.TypeObjet, e.IdObjet, e.CodeNomenclature });

            entity.ToTable("TRA_NOMENCLATURE_VALEUR");

            entity.HasIndex(e => new { e.IdPere, e.TypePere, e.TypeObjet, e.IdObjet, e.CodeNomenclature, e.ValeurCodeValeur }, "NIX_TRA_NOMENCLATURE_VALEUR_1");

            entity.Property(e => e.IdPere)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID_PERE");
            entity.Property(e => e.TypePere)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TYPE_PERE");
            entity.Property(e => e.TypeObjet)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TYPE_OBJET");
            entity.Property(e => e.IdObjet).HasColumnName("ID_OBJET");
            entity.Property(e => e.CodeNomenclature)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODE_NOMENCLATURE");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.Valeur2Decimal)
                .HasColumnType("decimal(11, 2)")
                .HasColumnName("VALEUR_2_DECIMAL");
            entity.Property(e => e.Valeur4Decimal)
                .HasColumnType("decimal(15, 4)")
                .HasColumnName("VALEUR_4_DECIMAL");
            entity.Property(e => e.ValeurBit).HasColumnName("VALEUR_BIT");
            entity.Property(e => e.ValeurCodeValeur)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("VALEUR_CODE_VALEUR");
            entity.Property(e => e.ValeurDate)
                .HasColumnType("datetime")
                .HasColumnName("VALEUR_DATE");
            entity.Property(e => e.ValeurInt).HasColumnName("VALEUR_INT");
            entity.Property(e => e.ValeurVarchar)
                .HasMaxLength(5000)
                .IsUnicode(false)
                .HasColumnName("VALEUR_VARCHAR");
        });
        modelBuilder.Entity<RefTauxTva>(entity =>
        {
            entity.ToTable("REF_TAUX_TVA");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Actif).HasColumnName("ACTIF");
            entity.Property(e => e.CodeUtilisateurCreation)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_CREATION");
            entity.Property(e => e.CodeUtilisateurModification)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("CODE_UTILISATEUR_MODIFICATION");
            entity.Property(e => e.Commentaire)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("COMMENTAIRE");
            entity.Property(e => e.DateActif)
                .HasColumnType("datetime")
                .HasColumnName("DATE_ACTIF");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("DATE_CREATION");
            entity.Property(e => e.DateModification)
                .HasColumnType("datetime")
                .HasColumnName("DATE_MODIFICATION");
            entity.Property(e => e.Libelle)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("LIBELLE");
            entity.Property(e => e.LibelleReduit)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("LIBELLE_REDUIT");
            entity.Property(e => e.Priorite).HasColumnName("PRIORITE");
            entity.Property(e => e.Taux)
                .HasColumnType("decimal(7, 2)")
                .HasColumnName("TAUX");
        });
       

        modelBuilder.Entity<DisDossierEvenementAdministratif>(entity =>
        {
            entity.ToTable("DIS_DOSSIER_EVENEMENT_ADMINISTRATIF");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdDossier).HasColumnName("ID_DOSSIER");
            entity.Property(e => e.NumVersion).HasColumnName("NUM_VERSION");
            entity.Property(e => e.IdMotifAdministratif).HasColumnName("ID_MOTIF_ADMINISTRATIF");
           
            entity.HasOne(d => d.IdDossierNavigation).WithMany(p => p.DisDossierEvenementAdministratifs)
                .HasForeignKey(d => new { d.IdDossier, d.NumVersion })
                .HasConstraintName("FK_DIS_DOSSIER_EVENEMENT_ADMINISTRATIF_DIS_DOSSIER");
           
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
