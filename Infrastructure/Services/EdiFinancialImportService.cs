using System.Xml;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Models;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model;
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.DR;
using EDIImportSOR.Model.Enums;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class EdiFinancialImportService : IEdiFinancialImportService
{
    private readonly ILogService _logService;

    public EdiFinancialImportService(ILogService logService)
    {
        _logService = logService;
    }

    public void TraiterMontantCp(XmlNode nodePec, List<FraisDR> listFraisDR, DisDossier disDossier, int idModule)
    {
        var cpParStagiaire = listFraisDR.Where(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp).ToList();
        var totalCpDemande = cpParStagiaire.Sum(x => x.MontantDemande);
        if (cpParStagiaire.Count == 0 || totalCpDemande == 0)
        {
            var montantCpDossier = TryParseDecimal(nodePec.SelectSingleNode(DossierXmlTag.MtCpFormationD.ToTagName())) ?? 0;
            if (montantCpDossier > 0 && disDossier.DisDossierStagiaires.Any())
            {
                RepartirMontantCp(listFraisDR, disDossier, montantCpDossier, idModule);
                CorrigerArrondis(listFraisDR, montantCpDossier);
            }
        }
    }

    public void RemplirDatesAttestation(
        List<AttestationDR> attestations,
        DateOnly? dateDebut,
        DateOnly? dateFin,
        decimal? duree)
    {
        foreach (var attestation in attestations)
        {
            attestation.DateDebut ??= dateDebut;
            attestation.DateFin ??= dateFin;
            if (!attestation.Duree.HasValue || attestation.Duree.Value == 0)
            {
                attestation.Duree = duree ?? 0;
            }
        }
    }

    public  StagiaireRemuneration Calculate(
       decimal? totalRemuneration,
       decimal? tauxHoraireBrut,
       decimal? coefficientMajoration,
       decimal? duree,
       decimal? pctTauxCharge)
    {
        if ((!pctTauxCharge.HasValue || pctTauxCharge.Value == 0)
            && tauxHoraireBrut is decimal taux
            && coefficientMajoration is decimal coefficient
            && duree is decimal heures
            && taux * coefficient * heures != 0)
        {
            pctTauxCharge = (totalRemuneration.GetValueOrDefault() / (taux * coefficient * heures)) - 1;
        }

        if (duree is decimal heuresTaux
            && heuresTaux > 0
            && (!tauxHoraireBrut.HasValue || tauxHoraireBrut.Value == 0)
            && coefficientMajoration is decimal coefficientTaux)
        {
            var denominator = heuresTaux * coefficientTaux * (1 + pctTauxCharge.GetValueOrDefault());
            if (denominator != 0)
            {
                tauxHoraireBrut = totalRemuneration.GetValueOrDefault() / denominator;
            }
        }

        decimal? tauxHoraireBrutCalcule = null;
        if (coefficientMajoration is decimal coefficientCalcule
            && duree is decimal heuresCalculees
            && pctTauxCharge is decimal tauxCharge
            && coefficientCalcule * heuresCalculees * (1 + tauxCharge) > 0)
        {
            tauxHoraireBrutCalcule = totalRemuneration.GetValueOrDefault()
                / (coefficientCalcule * heuresCalculees * (1 + tauxCharge));
        }

        return new StagiaireRemuneration(pctTauxCharge, tauxHoraireBrut, tauxHoraireBrutCalcule);
    }

    private static void RepartirMontantCp(
        List<FraisDR> listFraisDR,
        DisDossier disDossier,
        decimal montantCpDossier,      
        int idModule)
    {
        var stagiaires = disDossier.DisDossierStagiaires.ToList();
        var montantParStagiaire = Math.Round(montantCpDossier / stagiaires.Count, 2);
        foreach (var stagiaire in stagiaires)
        {
            var fraisCp = listFraisDR.FirstOrDefault(x =>
                x.SousNatureFraisE == SousNatureFraisEnum.MontantCp
                && x.IdSalarie == stagiaire.IdIndividuAdhEtablissement);
            if (fraisCp is not null)
            {
                fraisCp.MontantDemande = montantParStagiaire;
                fraisCp.MontantDemandeRemboursement = montantParStagiaire;
            }
            else
            {
                listFraisDR.Add(new FraisDR
                {
                    IdModule = idModule,
                    IdSalarie = stagiaire.IdIndividuAdhEtablissement,
                    MontantDemande = montantParStagiaire,
                    MontantDemandeRemboursement = montantParStagiaire,
                    SousNatureFraisE = SousNatureFraisEnum.MontantCp,
                    NatureFrais = "Pedagogique",
                    TauxTva = 0
                });
            }
        }
    }

    private static void CorrigerArrondis(List<FraisDR> listFraisDR, decimal montantCpDossier)
    {
        var totalMontant = listFraisDR
            .Where(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp)
            .Sum(x => x.MontantDemande);
        if (montantCpDossier != totalMontant)
        {
            var dernierFrais = listFraisDR.Last(x => x.SousNatureFraisE == SousNatureFraisEnum.MontantCp);
            dernierFrais.MontantDemande += montantCpDossier - totalMontant;
        }
    }

    private static decimal? TryParseDecimal(XmlNode? node)
    {
        if (node is null || string.IsNullOrEmpty(node.InnerText))
        {
            return null;
        }

        return decimal.TryParse(node.InnerText.Replace(".", ","), out var result) ? result : null;
    }

    public List<FraisDR> GetListeFraisDRFromBaliseStagiaire(XmlNodeList? XNodeStagiaireList,  string typeDossierStagiaire,
        DisDossier dIS_DOSSIER, int idModule, List<EdiStagiaire> ediStagiaires, out List<AttestationDR> listAtpDR)
    {
        List<FraisDR> listFraisDR = new List<FraisDR>();

        int idSalarie;
        string nom = "", prenom = "";
        decimal nbreRepas, nbrePtitDej, nbreNuits;
        listAtpDR = new List<AttestationDR>();
        try
        {
            if (XNodeStagiaireList != null)
            {
                foreach (XmlNode XNodeStagiaire in XNodeStagiaireList)
                {
                    #region Récupération des valeurs via Xpath
                    XmlNode? XNodesRefStagiaire = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.RefStagiaire.ToTagName());
                    XmlNode? XNodesNom = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NomS.ToTagName());
                    XmlNode? XNodesPrenom = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.PrenomS.ToTagName());
                    XmlNode? XNodesDureeS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.DureeS.ToTagName());
                    XmlNode? XNodesTauxHorsCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.TauxHorsCP.ToTagName());
                    //XmlNode? XNodesTauxAvecCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.TauxAvecCP.ToTagName());
                    //XmlNode? XNodesMtHorsCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MontantHorsCP.ToTagName());
                    //XmlNode? XNodesMtAvecCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MontantAvecCP.ToTagName());
                    //XmlNode? XNodesTauxCharge = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.TauxCharge.ToTagName());
                    XmlNode? XNodesMtTotalRemu = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtTotalRemu.ToTagName());
                    XmlNode? XNodesMtAllocation = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtAllocation.ToTagName());
                    XmlNode? XNodesMtRepas = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtRepas.ToTagName());
                    XmlNode? XNodesNbrRepas = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NbrRepas.ToTagName());
                    XmlNode? XNodesMtNuit = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtNuit.ToTagName());
                    XmlNode? XNodesNbrNuit = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NbrNuit.ToTagName());
                    XmlNode? XNodesMtPtDej = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtPtDej.ToTagName());
                    XmlNode? XNodesNbrPtDej = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NbrPtDej.ToTagName());
                    XmlNode? XNodesMtTransport = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtTransport.ToTagName());
                    XmlNode? XNodesMtCpFormS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtCpFormationS.ToTagName());
                    XmlNode? XNodesMtFraisFormS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtFraisFormateurS.ToTagName());
                    XmlNode? XNodesMtSalaireFormS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtSalaireFormateurS.ToTagName());
                    XmlNode? XNodesMtFraisDivS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtFraisDiversS.ToTagName());
                    #endregion Récupération des valeurs via Xpath

                    #region Alimentation des classes                    

                    nom = XNodesNom?.InnerText ?? string.Empty;
                    prenom = XNodesPrenom?.InnerText ?? string.Empty;

                    var stagiaireSor = dIS_DOSSIER.DisDossierStagiaires.FirstOrDefault(x =>
                        x.Nom?.ToLower().Replace(" ", "") == nom.ToLower().Replace(" ", "")
                        && x.Prenom?.ToLower().Replace(" ", "") == prenom.ToLower().Replace(" ", ""));
                    idSalarie = stagiaireSor is not null
                        ? Convert.ToInt32(stagiaireSor.IdIndividuAdhEtablissement)
                        : 0;
                    if (XNodesRefStagiaire != null && ediStagiaires.Any(x => x.RefStagiaireEtt == XNodesRefStagiaire.InnerText))
                    {
                        ediStagiaires.First(x => x.RefStagiaireEtt == XNodesRefStagiaire.InnerText).IdIndividuAdhEtablissement = idSalarie;
                    }

                    #region Frais
                    if (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "" && decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ",")) > 0)
                    {
                        listFraisDR.Add(
                        new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "") ? decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ",")) : 0,
                            MontantDemandeRemboursement = (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "") ? decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ",")) : 0,
                            SousNatureFraisE = SousNatureFraisEnum.MontantCp,
                            NatureFrais = "Pedagogique",
                            TauxTva = 0
                        }
                        );
                    }
                    if (XNodesMtTotalRemu != null && XNodesMtTotalRemu.InnerText != "" && decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ",")) > 0)
                    {
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.RemunerationBruteChargee,
                            NatureFrais = "RemunerationBruteChargee",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }

                    if (XNodesMtSalaireFormS != null && XNodesMtSalaireFormS.InnerText != "" && decimal.Parse(XNodesMtSalaireFormS.InnerText.Replace(".", ",")) > 0)
                    {
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtSalaireFormS.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtSalaireFormS.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.FraisFormateur,
                            NatureFrais = "FraisFormateur",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesMtFraisFormS != null && XNodesMtFraisFormS.InnerText != "" && decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ",")) > 0)
                    {
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.FraisFormateur,
                            NatureFrais = "FraisFormateur",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesMtAllocation != null && XNodesMtAllocation.InnerText != "" && decimal.Parse(XNodesMtAllocation.InnerText.Replace(".", ",")) > 0)
                    {
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtAllocation.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtAllocation.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.AllocationDeFormation,
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesMtRepas != null && XNodesMtRepas.InnerText != "" && decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ",")) > 0)
                    {
                        nbreRepas = (XNodesNbrRepas != null && XNodesNbrRepas.InnerText != "") ? decimal.Parse(XNodesNbrRepas.InnerText.Replace(".", ",")) : 1;
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.Repas,
                            NatureFrais = "Repas",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesMtPtDej != null && XNodesMtPtDej.InnerText != "" && decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ",")) > 0)
                    {
                        nbrePtitDej = (XNodesNbrPtDej != null && XNodesNbrPtDej.InnerText != "") ? decimal.Parse(XNodesNbrPtDej.InnerText.Replace(".", ",")) : 1;
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.Repas,
                            NatureFrais = "Repas",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesMtNuit != null && XNodesMtNuit.InnerText != "" && decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ",")) > 0)
                    {
                        nbreNuits = (XNodesNbrNuit != null && XNodesNbrNuit.InnerText != "") ? decimal.Parse(XNodesNbrNuit.InnerText.Replace(".", ",")) : 1;
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.Hebergement,
                            NatureFrais = "Hebergement",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesMtTransport != null && XNodesMtTransport.InnerText != "" && decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ",")) > 0)
                    {
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.Transport,
                            NatureFrais = "Transport",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesMtFraisDivS != null && XNodesMtFraisDivS.InnerText != "" && decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ",")) > 0)
                    {
                        FraisDR fraisDR = new FraisDR
                        {
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            MontantDemande = decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ",")),
                            MontantDemandeRemboursement = decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ",")),
                            SousNatureFraisE = SousNatureFraisEnum.Divers,
                            NatureFrais = "Divers",
                            TauxTva = 0
                        };
                        listFraisDR.Add(fraisDR);
                    }
                    if (XNodesDureeS != null && XNodesDureeS.InnerText != "")
                    {
                        AttestationDR atpDR = new AttestationDR
                        {
                            Duree = decimal.Parse(XNodesDureeS.InnerText.Replace(".", ",")),
                            IdModule = idModule,
                            IdSalarie = idSalarie,
                            Id = new Guid()
                        };
                        listAtpDR.Add(atpDR);
                    }

                    #endregion

                    #endregion Alimentation des classes                       
                }

            }

        }
        catch (Exception ex)
        {
            _logService.WriteLog(ex.Message);
        }
        return listFraisDR;
    }
    public List<Frais> GetFraisByModule(List<Frais>? fraisStagiaires)
    {
        try
        {
            return fraisStagiaires?
                .GroupBy(x => new { x.NatureE, x.ModeE, x.BaseCalculE })
                .Select(x => new Frais
                {
                    Montant = x.Sum(e => e.Montant),
                    BaseCalculE = x.First().BaseCalculE,
                    ModeE = x.First().ModeE,
                    NatureE = x.First().NatureE,
                    Quantite = x.First().Quantite
                }).ToList() ?? [];
        }
        catch (Exception ex)
        {
            _logService.WriteLog(ex.Message);
            return [];
        }
    }
    public List<FraisDR> GetFraisCoutsReelsATP(XmlNode xNodeCoutReel, long idModule, long idSalarie,bool indEligibleTva, DispositifEnum dispositif)
    {
        List<FraisDR> fraisDRs = new List<FraisDR>();
        FraisDR? fraisDR;
        XmlNode? XNodesMtTotalRemu = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtTotalRemu.ToTagName());
        XmlNode? XNodesMtRepas = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtRepas.ToTagName());
        XmlNode? XNodesMtNuit = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtNuit.ToTagName());
        XmlNode? XNodesMtPetitDej = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtPtDej.ToTagName());
        XmlNode? XNodesMtTransport = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtTransport.ToTagName());
        XmlNode? XNodesMtCpFormation = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtCpFormationS.ToTagName());
        XmlNode? XNodesMtSalaireFormateur = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtSalaireFormateurS.ToTagName());
        XmlNode? XNodesMtFraisFormateur = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtFraisFormateurS.ToTagName());
        XmlNode? XNodesMtFraisDivers = xNodeCoutReel.SelectSingleNode(StagiaireXmlTag.MtFraisDiversS.ToTagName());

        try
        {
            if (XNodesMtTotalRemu != null && XNodesMtTotalRemu.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RemunerationBruteChargee : SousNatureFraisEnum.SalairesEtCharges
                    , XNodesMtTotalRemu, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtRepas != null && XNodesMtRepas.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Repas, XNodesMtRepas, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtNuit != null && XNodesMtNuit.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Hebergement, XNodesMtNuit, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtPetitDej != null && XNodesMtPetitDej.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Repas, XNodesMtPetitDej, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtTransport != null && XNodesMtTransport.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Transport, XNodesMtTransport, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtCpFormation != null && XNodesMtCpFormation.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RACMontantCp : SousNatureFraisEnum.MontantCp, XNodesMtCpFormation, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtSalaireFormateur != null && XNodesMtSalaireFormateur.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RACMontantCp : SousNatureFraisEnum.MontantCp, XNodesMtSalaireFormateur, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtFraisFormateur != null && XNodesMtFraisFormateur.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(dispositif == DispositifEnum.CPRO ? SousNatureFraisEnum.RACMontantCp : SousNatureFraisEnum.MontantCp, XNodesMtFraisFormateur, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            if (XNodesMtFraisDivers != null && XNodesMtFraisDivers.InnerText != "")
            {
                fraisDR = GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum.Divers, XNodesMtFraisDivers, idModule, idSalarie, indEligibleTva);
                if (fraisDR != null)
                    fraisDRs.Add(fraisDR);
            }
            return fraisDRs;
        }
        catch (Exception ex)
        {
            _logService.WriteLog(ex.Message);
            return new List<FraisDR>();
        }

    }
    public FraisDR? GetFraisCoutsReelsATPByTypeCout(SousNatureFraisEnum sousNatureFraisEnum, XmlNode xNodeTypeCout, long idModule, long idSalarie, bool indEligibleTva)
    {
        try
        {
            if (xNodeTypeCout != null && xNodeTypeCout.InnerText != "")
            {
                return new FraisDR
                {
                    SousNatureFraisE = sousNatureFraisEnum,
                    IdModule = (int)idModule,
                    IdSalarie = (int)idSalarie,
                    MontantDemande = decimal.Parse(xNodeTypeCout.InnerText.Replace(".", ",")),
                    MontantDemandeRemboursement = decimal.Parse(xNodeTypeCout.InnerText.Replace(".", ",")),
                    TauxTva = indEligibleTva? Convert.ToDecimal(0.2) : 0
                };
            }
            else
                return null;
        }
        catch (Exception ex)
        {
            _logService.WriteLog(ex.Message);
            return null;
        }
    }
}