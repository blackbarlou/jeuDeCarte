namespace tp1;

public interface IPartie
    {
        // Méthode pour distribuer des cartes aléatoires à un joueur (ou plusieurs), jusqu'à une limite définie
       public List<Carte> DistribuerCartesAleatoires(int limite);

        // Méthode pour démarrer le jeu et initialiser les éléments nécessaires (joueurs, pioche, dépôt, etc.)
        public void DemarrerJeu();
    }