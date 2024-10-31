namespace tp1;

public class Automate : IAutomate
{
      public delegate Joueur DoSomething(Joueur joueur);
     public void StrategieNeSortPasAvantMoi(Carte carteSurPileDepot, Joueur moi, int idJoueur, List<Joueur> ListJoueur)
{
    foreach (var joueur in ListJoueur)
    {
        if (joueur.Id != idJoueur && joueur.Main.Count == 1)
        {
            // Ralentir le joueur près de gagner : jouer une carte qui nécessite une certaine réponse
            Carte carteChoisie = moi.Main.FirstOrDefault(c => c.TypeCarte == TypeCarte.As || c.TypeCarte == TypeCarte.Roi); 
            if (carteChoisie != null)
            {
                moi.AjouterCarteDansMain(carteChoisie); 
                return;
            }
        }
    }
    // Sinon, joue une carte standard
    Carte carteStandard = moi.Main.FirstOrDefault();
    moi.AjouterCarteDansMain(carteStandard);
}


      public void StrategieFaireDurerLeJeu(Carte carteSurPileDepot, Joueur moi, int idJoueur, List<Joueur> ListJoueur)
{
    Carte carteAnnulantTour = moi.Main.FirstOrDefault(c => c.TypeCarte == TypeCarte.Huit); // Exemple : un "8" fait passer le tour
    if (carteAnnulantTour != null)
    {
        moi.AjouterCarteDansMain(carteAnnulantTour);
    }
    else
    {
        Carte cartePioche = moi.Main.FirstOrDefault(c => c.TypeCarte == TypeCarte.Deux); // Exemple : un "2" force l'autre à piocher
        if (cartePioche != null)
        {
            moi.AjouterCarteDansMain(cartePioche);
        }
        else
        {
            Carte carteStandard = moi.Main.FirstOrDefault();
            moi.AjouterCarteDansMain(carteStandard);
        }
    }
}


    public void StrategieOffensive(Carte carteSurPileDepot, Joueur moi, int idJoueur, List<Joueur> ListJoueur)
{
    Carte carteAttaque = moi.Main.FirstOrDefault(c => c.TypeCarte == TypeCarte.Deux); // Exemple : "2" ajoute des cartes à l'adversaire
    if (carteAttaque != null)
    {
        moi.AjouterCarteDansMain(carteAttaque);
    }
    else
    {
        Carte carteStandard = moi.Main.FirstOrDefault();
        moi.AjouterCarteDansMain(carteStandard);
    }
}


     public void StrategieDefenssive(Carte carteSurPileDepot, Joueur moi, int idJoueur, List<Joueur> ListJoueur)
{
    Carte carteDefense = moi.Main.FirstOrDefault(c => c.TypeCarte == TypeCarte.Valet); // Exemple : un "Valet" pour contrer une attaque
    if (carteDefense != null)
    {
        moi.AjouterCarteDansMain(carteDefense);
    }
    else
    {
        // Priorité à jouer les cartes difficiles à matcher pour réduire la main
        Carte carteDifficile = moi.Main.OrderByDescending(c => c.CreerPaquet()).FirstOrDefault();
        moi.AjouterCarteDansMain(carteDifficile ?? moi.Main.First());
    }
}

}