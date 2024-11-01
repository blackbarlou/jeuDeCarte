/* Groupe N12 TP1.
 * Membres du Groupe :
 *              Jean Thierry Lalong :       LALJ01379200
 *              Luciano Arex Ngougni :      NGOL69260500
 *              Nurudeen Abiola Fashola :   NURA25349801
 */
namespace tp1;

/**
 * cet interface ressembles toutes les mthodes en lien avec le deroulement d'une partie
 * Ces methodes seronts implementer dans la classe Partie 
 */
public interface IPartie
    {
        // Méthode pour distribuer des cartes aléatoires à un joueur (ou plusieurs), jusqu'à une limite définie
       public List<Carte> DistribuerCartesAleatoires(int limite);

        // Méthode pour démarrer le jeu et initialiser les éléments nécessaires (joueurs, pioche, dépôt, etc.)
        public void DemarrerJeu();
    }