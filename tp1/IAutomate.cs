
namespace tp1;

public interface IAutomate
{
      public void StrategieNeSortPasAvantMoi(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);
      public void StrategieFaireDurerLeJeu(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);
      public void StrategieOffensive(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);
      public void StrategieDefenssive(Carte carteSurPileDepot, Joueur moi, int idJoueur,  List<Joueur> ListJoueur);

}