/* Groupe N12 TP1.
 * Membres du Groupe :
 *              Jean Thierry Lalong :       LALJ01379200
 *              Luciano Arex Ngougni :      NGOL69260500
 *              Nurudeen Abiola Fashola :   NURA25349801
 */

namespace tp1;

/**
 * Cet interface regroupe l'ensemble des methodes a implementer par les automates
 * ici chaque methode represnete une strategie qui va influencer le comportement de
 * l'automate pendant le jeu.
 * En fonction de la stretegie choisi, l'automate pourrait devenir soit plus offensif, defensif, etc...
 */
public interface IAutomate
    {
      public void StrategieNeSortPasAvantMoi(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);
      public void StrategieFaireDurerLeJeu(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);
      public void StrategieOffensive(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);
      public void StrategieDefenssive(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);

 }