using System.Xml;
using EDIImportSOR.Core.Interfaces;
using EDIImportSOR.Core.Xml;
using EDIImportSOR.Model.Af.Enums;
using EDIImportSOR.Model;
using EDIImportSOR.Model.Af.Models;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Enums;
using EDIImportSOR.Model.ValueObjects;

namespace EDIImportSOR.Infrastructure.Services;

public sealed class EdiSalarieXmlMapper : IEdiSalarieXmlMapper
{
    private readonly IBusinessCalendarService _businessCalendarService;
    private readonly ILogService _logService;

    public EdiSalarieXmlMapper(IBusinessCalendarService businessCalendarService, ILogService logService)
    {
        _businessCalendarService = businessCalendarService;
        _logService = logService;
    }

        public List<Salarie> GetListeStagiairesFromBalise(XmlNode? XNodeStagiaire, string typeDossierStagiaire, decimal dureeFormationDossier,DateTime debut, DateTime fin, ref TypePublicEnum typePublic,
            List<TranscodageCsp> transcodageCsp,
            List<TranscodageNaturecontrat> transcodageNatureContrat,
            List<TranscodageNiveaucertification> transcodageNiveauCertification)
        {
            List<Salarie> stagiaires = new List<Salarie>();
            try
            {
               
                while (XNodeStagiaire != null)
                {
                    Frais fraisCp = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.Montant,
                        ModeE = ModeFraisNatureEnum.Pedagogique,
                        NatureE = NatureFraisEnum.Pedagogique,
                        Montant = 0,
                        Quantite = 1
                    };
                    Frais fraisRepas = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.QuantiteMntGlobal,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Repas,
                        Montant = 0,
                        Quantite = 0
                    };
                    Frais fraisHebergement = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.QuantiteMntGlobal,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Hebergement,
                        Montant = 0,
                        Quantite = 0
                    };
                    Frais fraisTransport = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.Montant,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Transport,
                        Montant = 0,
                        Quantite = 1
                    };
                    Frais fraisDivers = new Frais
                    {
                        BaseCalculE = BaseCalculEnum.Montant,
                        ModeE = ModeFraisNatureEnum.Annexe,
                        NatureE = NatureFraisEnum.Divers,
                        Montant = 0,
                        Quantite = 1
                    };

                    #region Récupération des valeurs via Xpath
                    XmlNode? XNodesRefStagiaire = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.RefStagiaire.ToTagName());
                    XmlNode? XNodesINSEE = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.Insee.ToTagName());
                    XmlNode? XNodesNirTemporaire = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NirTemporaire.ToTagName());
                    XmlNode? XNodesNom = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NomS.ToTagName());
                    XmlNode? XNodesPrenom = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.PrenomS.ToTagName());
                    XmlNode? XNodesNomjeuneFille = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NomJeuneFille.ToTagName());
                    XmlNode? XNodesSexe = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.Sexe.ToTagName());
                    XmlNode? XNodesCivilite = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.Civilite.ToTagName());
                    XmlNode? XNodesDateNaissance = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.Datenaissance.ToTagName());
                    XmlNode? XNodesIdCps = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.IdCps.ToTagName());
                    XmlNode? XNodesPublic = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.Public.ToTagName());
                    XmlNode? XNodesTypeContrat = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.CtrtTravail.ToTagName());
                    XmlNode? XNodesDureeS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.DureeS.ToTagName());
                    XmlNode? XNodesTauxHorsCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.TauxHorsCP.ToTagName());
                    //XmlNode? XNodesTauxAvecCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.TauxAvecCP.ToTagName());
                    //XmlNode? XNodesMtHorsCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MontantHorsCP.ToTagName());
                    //XmlNode? XNodesMtAvecCp = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MontantAvecCP.ToTagName());
                    XmlNode? XNodesTauxCharge = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.TauxCharge.ToTagName());
                    XmlNode? XNodesMtTotalRemu = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtTotalRemu.ToTagName());
                    //XmlNode? XNodesMtAllocation = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtAllocation.ToTagName());
                    XmlNode? XNodesMtRepas = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtRepas.ToTagName());
                    XmlNode? XNodesNbrRepas = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NbrRepas.ToTagName());
                    XmlNode? XNodesMtNuit = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtNuit.ToTagName());
                    XmlNode? XNodesNbrNuit = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NbrNuit.ToTagName());
                    XmlNode? XNodesMtPtDej = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtPtDej.ToTagName());
                    XmlNode? XNodesNbrPtDej = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NbrPtDej.ToTagName());
                    XmlNode? XNodesMtTransport = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtTransport.ToTagName());
                    XmlNode? XNodesMtCpFormS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtCpFormationS.ToTagName());
                    XmlNode? XNodesMtFraisFormS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtFraisFormateurS.ToTagName());
                    XmlNode? XNodesMtFraisDivS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtFraisDiversS.ToTagName());
                    XmlNode? XNodesBOETH = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.BOETH.ToTagName());
                    //XmlNode? XNodesDureeRealisation = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.DureeRealisation.ToTagName());
                    //XmlNode? XNodesMtPrimeConges = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtPrimeConges.ToTagName());
                    XmlNode? XNodesMtSalaireFormateur = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.MtSalaireFormateurS.ToTagName());
                    XmlNode? XNodesNiveauFormation = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.NiveauFormation.ToTagName());
                    //XmlNode? XNodesObentionCertification = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.ObentionCertification.ToTagName());

                    #region Adresse stagiaire
                    XmlNode? XNodeAdresseS = XNodeStagiaire.SelectSingleNode(StagiaireXmlTag.AdresseS.ToTagName());
                    XmlNode? XNodeCplAdr1S = XNodeAdresseS?.SelectSingleNode(AdresseXmlTag.CplAdr1.ToTagName()),
                        XNodeCplAdr2S = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.CplAdr2.ToTagName()) : null,
                        XNodeNumVoieS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.NumVoie.ToTagName()) : null,
                        XNodeBisTerS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.BisTer.ToTagName()) : null,
                        XNodeTypeVoieS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.TypVoie.ToTagName()) : null,
                        XNodeNomVoieS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.NomVoie.ToTagName()) : null,
                        XNodeCPS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.CP.ToTagName()) : null,
                        XNodeVilleS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.Ville.ToTagName()) : null,
                        XNodePaysS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.Pays.ToTagName()) : null,
                        XNodeMentionPartS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.MentionPart.ToTagName()) : null,
                        XNodeLocalisationS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.Localisation.ToTagName()) : null,
                        XNodeCommentaireS = (null != XNodeAdresseS) ? XNodeAdresseS.SelectSingleNode(AdresseXmlTag.CommentaireA.ToTagName()) : null;
                    #endregion Adresse (Prestataire)
                    #endregion Récupération des valeurs via Xpath

                    #region Alimentation des classes
                    Adresse adresseStagiaire = new Adresse
                    {
                        Voie = (XNodeNumVoieS != null ? XNodeNumVoieS.InnerText : "") + " " +
                        (XNodeBisTerS != null ? XNodeBisTerS.InnerText : "") + " " +
                        (XNodeTypeVoieS != null ? XNodeTypeVoieS.InnerText : "") + " " +
                        (XNodeNomVoieS != null ? XNodeNomVoieS.InnerText : ""),
                        Complement = (XNodeCplAdr1S != null ? XNodeCplAdr1S.InnerText : "") + " " +
                        (XNodeCplAdr2S != null ? XNodeCplAdr2S.InnerText : ""),
                        MentionsSpeciales = XNodeMentionPartS != null ? XNodeMentionPartS.InnerText : null,
                        CodePostal = XNodeCPS != null ? XNodeCPS.InnerText : null,
                        Commune = XNodeVilleS != null ? XNodeVilleS.InnerText : null
                    };
                    Salarie stagiaire = new Salarie
                    {
                        Adresse = adresseStagiaire,
                        BeneficieReconnaissanceTravailleurHandicape = (null != XNodesBOETH && XNodesBOETH.InnerText == "1"),
                        StatutE = StatutSalarieEnum.Salarie
                    };
                    if (XNodesRefStagiaire != null)
                        stagiaire.Matricule = XNodesRefStagiaire.InnerText;
                    stagiaire.Nir = (null != XNodesINSEE) ? XNodesINSEE.InnerText : null;
                    if (string.IsNullOrEmpty(stagiaire.Nir)) //si le champ Nir n'est pas rempli, on regarde si le Nir temporaire est rempli
                        stagiaire.Nir = (null != XNodesNirTemporaire) ? XNodesNirTemporaire.InnerText : null;
                    stagiaire.NirTemporaire = (null != XNodesNirTemporaire && !string.IsNullOrEmpty(XNodesNirTemporaire.InnerText));
                    stagiaire.Nom = (null != XNodesNom) ? XNodesNom.InnerText : null;
                    stagiaire.Prenom = (null != XNodesPrenom) ? XNodesPrenom.InnerText : null;
                    stagiaire.NomNaissance = (null != XNodesNomjeuneFille) ? XNodesNomjeuneFille.InnerText : null;
                    if (XNodesSexe != null && XNodesSexe.InnerText != null)
                    {
                        if (XNodesSexe.InnerText == "M")
                            stagiaire.SexeE = Model.Enums.SexeEnum.Homme;
                        else if (XNodesSexe.InnerText == "F")
                            stagiaire.SexeE = Model.Enums.SexeEnum.Femme;
                    }
                    if (XNodesDateNaissance != null)
                        stagiaire.DateNaissance = DateOnly.FromDateTime(Convert.ToDateTime(XNodesDateNaissance.InnerText));
                    //traitement temporaire date naissance 1900
                    if (stagiaire.DateNaissance.HasValue && stagiaire.DateNaissance.Value.Year == 1900)
                    {
                        if (!string.IsNullOrEmpty(stagiaire.Nir) && stagiaire.Nir.Length >= 5)
                            stagiaire.DateNaissance = new DateOnly(int.Parse(stagiaire.Nir.Substring(1, 2)), int.Parse(stagiaire.Nir.Substring(3, 2)), 1);
                        else
                            stagiaire.DateNaissance = new DateOnly(2000, 1, 1);
                    }

                    var cspMapping = transcodageCsp?.FirstOrDefault(x => x.IdTt.ToString() == XNodesIdCps?.InnerText);
                    if (XNodesIdCps != null && XNodesIdCps.InnerText != "" && cspMapping?.IdEnum is int cspIdEnum)
                    {
                        stagiaire.CspE = (CspEnum)cspIdEnum;
                    }
                    var natureContratMapping = transcodageNatureContrat?.FirstOrDefault(x => x.IdTt.ToString() == XNodesTypeContrat?.InnerText);
                    if (XNodesTypeContrat != null && XNodesTypeContrat.InnerText != "" && natureContratMapping?.IdEnum is int natureContratIdEnum)
                    {
                        stagiaire.NatureContratE = (NatureContratEnum)natureContratIdEnum;
                    }
                    else
                    {
                        stagiaire.NatureContratE = NatureContratEnum.TravailTemporaire;
                    }
                    var niveauFormationMapping = transcodageNiveauCertification?.FirstOrDefault(x => x.IdTt.ToString() == XNodesNiveauFormation?.InnerText);
                    if (XNodesNiveauFormation != null && XNodesNiveauFormation.InnerText != "" && niveauFormationMapping?.IdEnum is int niveauFormationIdEnum)
                    {
                        stagiaire.NiveauFormationE = (NiveauDiplomeEnum)niveauFormationIdEnum;
                    }

                    if (XNodesTauxCharge != null)
                    {
                        if (XNodesTauxCharge.InnerText == "")
                            stagiaire.PctTauxCharge = 0;
                        else
                            stagiaire.PctTauxCharge = decimal.Parse(XNodesTauxCharge.InnerText.Replace(".", ",")) / 100;
                       
                    }
                    if (XNodesMtTotalRemu != null)
                    {
                        if (XNodesMtTotalRemu.InnerText == "")
                            stagiaire.TotalRemu = 0;
                        else
                            stagiaire.TotalRemu = decimal.Parse(XNodesMtTotalRemu.InnerText.Replace(".", ","));
                    }
                    if(stagiaire.TotalRemu > 0)
                    {
                        if ((XNodesTauxHorsCp == null || XNodesTauxHorsCp.InnerText == "" || XNodesTauxHorsCp.InnerText == "0")
                        && (XNodesTauxCharge == null || XNodesTauxCharge.InnerText == "" || XNodesTauxCharge.InnerText == "0"))
                            stagiaire.Anomalie = "Il faut renseigner au moins le taux de charge ou le taux horaire.";
                        else
                        {
                            if (XNodesTauxHorsCp != null)
                            {
                                if (XNodesTauxHorsCp.InnerText == "")
                                    stagiaire.TauxHoraireBrut = 0;
                                else
                                    stagiaire.TauxHoraireBrut = decimal.Parse(XNodesTauxHorsCp.InnerText.Replace(".", ","));
                            }
                            stagiaire.CoefMajoration = ((stagiaire.NatureContratE == NatureContratEnum.TravailTemporaireCdi && typeDossierStagiaire == DossierXmlTag.StagiaireFspiCDII.ToTagName())
                                    || stagiaire.NatureContratE == NatureContratEnum.TravailTemporaire) ? Convert.ToDecimal(1.1) : 1;

                            if (XNodesDureeS != null)
                            {
                                if (XNodesDureeS.InnerText == "")
                                    stagiaire.Duree = 0;
                                else
                                    stagiaire.Duree = decimal.Parse(XNodesDureeS.InnerText.Replace(".", ","));
                            }
                            if (stagiaire.Duree == 0)
                                stagiaire.Duree = dureeFormationDossier;

                            var remuneration = StagiaireRemunerationCalculator.Calculate(
                                stagiaire.TotalRemu,
                                stagiaire.TauxHoraireBrut,
                                stagiaire.CoefMajoration,
                                stagiaire.Duree,
                                stagiaire.PctTauxCharge);
                            stagiaire.PctTauxCharge = remuneration.PctTauxCharge;
                            stagiaire.TauxHoraireBrut = remuneration.TauxHoraireBrut;
                            stagiaire.TauxHoraireBrutCalcule = remuneration.TauxHoraireBrutCalcule;

                            if (XNodesTauxHorsCp != null && XNodesTauxHorsCp.InnerText != "" && XNodesTauxHorsCp.InnerText != "0"
                                && (stagiaire.TauxHoraireBrutCalcule < (stagiaire.TauxHoraireBrut - (decimal)0.02) || (stagiaire.TauxHoraireBrutCalcule > (stagiaire.TauxHoraireBrut + (decimal)0.02))))
                            {
                                stagiaire.Anomalie = "Le montant de la rémunération ne correspond pas au taux de charge.";
                            }

                        }
                    }
                   

                    if (XNodesPublic != null && XNodesPublic.InnerText == "")
                        typePublic = (TypePublicEnum)int.Parse(XNodesPublic.InnerText);

                    #region Frais    

                    if (XNodesMtSalaireFormateur != null && XNodesMtSalaireFormateur.InnerText != "")
                        fraisCp.Montant += decimal.Parse(XNodesMtSalaireFormateur.InnerText.Replace(".", ","));
                    if (XNodesMtFraisFormS != null && XNodesMtFraisFormS.InnerText != "")
                        fraisCp.Montant += decimal.Parse(XNodesMtFraisFormS.InnerText.Replace(".", ","));
                    if (XNodesMtCpFormS != null && XNodesMtCpFormS.InnerText != "")
                        fraisCp.Montant += decimal.Parse(XNodesMtCpFormS.InnerText.Replace(".", ","));
                    stagiaire.FraisPedagogiques.Add(fraisCp);
                    
                    if (XNodesMtNuit != null && XNodesMtNuit.InnerText != "" && XNodesMtNuit.InnerText != "0")
                    {
                        fraisHebergement.Montant += decimal.Parse(XNodesMtNuit.InnerText.Replace(".", ","));
                        if (XNodesNbrNuit != null && XNodesNbrNuit.InnerText != "" && XNodesNbrNuit.InnerText != "0")
                            fraisHebergement.Quantite = int.Parse(XNodesNbrNuit.InnerText);
                        else
                        {
                            //Nombre de nuits si un montant est demandé en remboursement sur l’hébergement sans nombre de nuits : Nombre de jours ouvrés – 1 
                            fraisHebergement.Quantite = _businessCalendarService.GetNombreJoursOuvres(debut, fin) - 1;
                        }
                        if (fraisHebergement.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisHebergement);
                    }
                    if ((XNodesMtRepas != null && XNodesMtRepas.InnerText != "" && XNodesMtRepas.InnerText != "0")
                        || (XNodesMtPtDej != null && XNodesMtPtDej.InnerText != "" && XNodesMtPtDej.InnerText != "0"))
                    {
                        if(XNodesMtRepas != null && XNodesMtRepas.InnerText != "" && XNodesMtRepas.InnerText != "0")
                        {
                            fraisRepas.Montant += decimal.Parse(XNodesMtRepas.InnerText.Replace(".", ","));
                            if (XNodesNbrRepas != null && XNodesNbrRepas.InnerText != "" && XNodesNbrRepas.InnerText != "0")
                                fraisRepas.Quantite = int.Parse(XNodesNbrRepas.InnerText);
                            else
                            {
                                //Nombre de repas si un montant est demandé en remboursement sur les repas sans nombre de repas avec hébergement: Nombre de jours ouvrés + Nombre de nuits
                                //Nombre de repas si un montant est demandé en remboursement sur les repas et l’hébergement sans nombre de repas et sans hébergement : Nombre de jours ouvrés
                                fraisRepas.Quantite = fraisHebergement.Montant > 0 ? _businessCalendarService.GetNombreJoursOuvres(debut, fin) + fraisHebergement.Quantite : _businessCalendarService.GetNombreJoursOuvres(debut, fin);
                            }
                        }
                            
                        if (XNodesMtPtDej != null && XNodesMtPtDej.InnerText != "" && XNodesMtPtDej.InnerText != "0")
                        {
                            fraisRepas.Montant += decimal.Parse(XNodesMtPtDej.InnerText.Replace(".", ","));
                            if (XNodesNbrPtDej != null && XNodesNbrPtDej.InnerText != "" && XNodesNbrPtDej.InnerText != "0")
                                fraisRepas.Quantite += int.Parse(XNodesNbrPtDej.InnerText);
                            else
                            {
                                //Si un montant petit-déjeuner est demandé et que le nombre n’est pas précisé avec de l’hébergement :Ajouter au nombre de repas le nombre de nuits
                                //Si un montant petit-déjeuner est demandé et que le nombre n’est pas précisé sans hébergement Doubler le nombre de repas
                                fraisRepas.Quantite += fraisHebergement.Montant > 0 ? fraisHebergement.Quantite : _businessCalendarService.GetNombreJoursOuvres(debut, fin);                               
                            }
                        }                            
                        if (fraisRepas.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisRepas);
                    }
                                      
                    if (XNodesMtTransport != null && XNodesMtTransport.InnerText != "" && XNodesMtTransport.InnerText != "0")
                    {
                        fraisTransport.Montant += decimal.Parse(XNodesMtTransport.InnerText.Replace(".", ","));
                        if (fraisTransport.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisTransport);
                    }                        
                    if (XNodesMtFraisDivS != null && XNodesMtFraisDivS.InnerText != "" && XNodesMtFraisDivS.InnerText != "0")
                    {
                        fraisDivers.Montant += decimal.Parse(XNodesMtFraisDivS.InnerText.Replace(".", ","));
                        if (fraisDivers.Montant > 0)
                            stagiaire.FraisAnnexesSalarie.Add(fraisDivers);
                    }
                       
                    #endregion 

                    #endregion Alimentation des classes

                    stagiaires.Add(stagiaire);
                    XNodeStagiaire = XNodeStagiaire?.NextSibling;
                    if (XNodeStagiaire == null)
                        XNodeStagiaire = null;
                    else if (XNodeStagiaire.Name != typeDossierStagiaire)
                        XNodeStagiaire = null;
                }

            }
            catch (Exception ex)
            {
                _logService.WriteLog(ex.Message);
            }
            return stagiaires;
        }
}
