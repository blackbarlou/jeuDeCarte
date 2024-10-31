/*Groupe N12 TP1.
 * Membres du Groupe :
 *              Jean Thierry Lalong :       LALJ01379200
 *              Luciano Arex Ngougni :      NGOL69260500
 *              Nurudeen Abiola Fashola :   NURA25349801
 */

namespace tp1;

/**
 * * Cette classe represente un Automate
 * Nous avons implementer dans cette classes des methodes correspondantes
 * aux comportement comportement des differents Automates.
 */
public class Automate : IAutomate
    {
          public delegate Joueur DoSomething(Joueur joueur);
        
         /**
          * Cette methode implemente la strategie Ne sort pas avant moi
          * l'automate utilisant cette strategie aura pour seul but de
          * retarder le plus possible la sortie du joueur adverse lorsque
          * celui-ci n'a plus qu'une seule carte en main. 
          */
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


         /**
          * cette methode implemente la strategie faire durer le jeu le plus longtemps possible
          * son role sera de privileger les cartes qui auront pour but de faire durer le jeu
          * des cartes comme des 8 pour passer le tour du joueur suivant ou 2 pour l'obliger
          * a piocher ainsi prolonger la durer du jeu.
          */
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


         /**
          * Cette methode implemente la Offensive strategie
          * l'automate ayant choisi cette stragie va privilegier le depot de carte ayant
          * pour but de nuir son/ses adversaires
          */
        public void StrategieOffensive(Carte carteSurPileDepot, Joueur moi, int idJoueur, List<Joueur> ListJoueur)
            {
                Carte carteAttaque = moi.Main.FirstOrDefault(c => c.TypeCarte == TypeCarte.Deux); // Exemple : "2" ajoute des cartes à l'adversaire
                if (carteAttaque != null) {
                    moi.AjouterCarteDansMain(carteAttaque);
                }
                else {
                    Carte carteStandard = moi.Main.FirstOrDefault();
                    moi.AjouterCarteDansMain(carteStandard);
                }
            }


         /**
          * Cette methode implemente la strategie Defensive
          * l'automate qui implemente cette strategie aura pour but de se defendre uniquement
          * lorsqu'il recoit une attaque sinon il joue normalemet.
          */
         public void StrategieDefenssive(Carte carteSurPileDepot, Joueur moi, int idJoueur, List<Joueur> ListJoueur)
        {
            Carte carteDefense = moi.Main.FirstOrDefault(c => c.TypeCarte == TypeCarte.Valet); // Exemple : un "Valet" pour contrer une attaque
            if (carteDefense != null){
                moi.AjouterCarteDansMain(carteDefense);
            }
            else {
                // Priorité à jouer les cartes difficiles à matcher pour réduire la main
                Carte carteDifficile = moi.Main.OrderByDescending(c => c.CreerPaquet()).FirstOrDefault();
                moi.AjouterCarteDansMain(carteDifficile ?? moi.Main.First());
            }
        }

    }