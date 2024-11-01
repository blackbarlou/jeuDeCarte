/* Groupe N12 TP1.
 * Membres du Groupe :
 *              Jean Thierry Lalong :       LALJ01379200
 *              Luciano Arex Ngougni :      NGOL69260500
 *              Nurudeen Abiola Fashola :   NURA25349801
 */
namespace tp1;

using System;
using System.Collections.Generic;

/**
 * cette classe represente un joueur nous allons implementer ici toutes les methodes relatives aux joueurs
 */
public class Joueur
    {
        // Champs privés
        private string nom;
        private string prenom;
        private int id;
        private List<Carte> main { get; set; } // Liste de cartes représentant la main du joueur

        // Constructeur
        public Joueur(string nom, string prenom, int id)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.id = id;
            this.main = new List<Carte>();
        }

        // Propriétés pour accéder aux champs privés
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        // Méthode pour afficher les informations de base du joueur (nom, prénom et ID).
        public override string ToString()
        {
            return $"Nom: {nom}\tPrénom: {prenom}\tID: {id}";
        }

        // Méthode pour afficher la main du joueur (liste de cartes)
        public string AfficherMain()
        {
            string result = "";
            foreach (Carte carte in main)
            {
                result += carte.ToString() + "\n"; // Utilisation de la méthode ToString de Carte
            }
            return result;
        }

        // Propriété pour accéder directement à la main du joueur en tant que liste de cartes.
        public List<Carte> Main
        {
            get { return main; }
            set => main = value; 
        }

        // Méthode pour obtenir une carte spécifique de la main en fonction de son index.
        // Vérifie que l'index est dans les limites de la liste et retourne la carte correspondante.
        public Carte GetCarteDansMain(int index)
        {
            if (index >= 0 && index < main.Count)
            {
                return main[index];
            }
            throw new ArgumentOutOfRangeException("Index en dehors des limites de la main du joueur.");
        }

        // Méthode pour ajouter une carte à la main du joueur
        public void AjouterCarteDansMain(Carte carte)
        {
            main.Add(carte);
        }

        // Méthode pour remplacer la main du joueur par une nouvelle liste de cartes
        public void RemplacerMain(List<Carte> cartes)
        {
            main.Clear(); // Efface l'ancienne main
            main.AddRange(cartes); // Ajoute les nouvelles cartes
        }
    }

