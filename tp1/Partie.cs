namespace tp1;

using System;
using System.Collections.Generic;
using System.Linq;

public class Partie : IPartie
    {
        private List<Joueur> joueurs;          // Liste des joueurs
        private List<Carte> pioche;            // Pioche de cartes
        private Random rand;                  // Générateur de nombres aléatoires
        private int nombreJoueurs;            // Nombre de joueurs
        private int nombreCartes;             // Nombre de cartes à distribuer par joueur

        // Constructeur de la classe Partie
        public Partie(int nombreJoueurs, int nombreCartes)
        {
            this.nombreJoueurs = nombreJoueurs;
            this.nombreCartes = nombreCartes;
            this.joueurs = new List<Joueur>();
            this.pioche = new List<Carte>();
            this.rand = new Random();
        }

        /*****************************
         METHODE MELANGEANT LES CARTES
              DE LA PILE DE PIOCHE
         ******************************/
        public List<Carte> melangPioch()
        {
            List<Carte> tempPioche = new List<Carte>();
            int piocheCount = pioche.Count;

            while (piocheCount > 0)
            {
                int randomIndex = rand.Next(piocheCount);
                tempPioche.Add(pioche[randomIndex]);
                pioche.RemoveAt(randomIndex);
                piocheCount--;
            }

            return tempPioche;
        }

        /*****************************
         METHODE:PRENANT LES COORDONNEES
                   DU JOUEUR
         ******************************/
        public Joueur coordonneesJoueur(int joueurNum)
        {
            Console.WriteLine($"Entrer le Nom du joueur {joueurNum}:");
            string nom = Console.ReadLine() ?? "";
            Console.WriteLine($"Entrer le Prénom du joueur {joueurNum}:");
            string prenom = Console.ReadLine() ?? "";
            int id;

            while (true)
            {
                Console.WriteLine($"Entrer l'ID du joueur {joueurNum} (entier):");
                if (int.TryParse(Console.ReadLine(), out id))
                {
                    return new Joueur(nom, prenom, id);
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("L'ID doit être un entier valide.");
                Console.ResetColor();
            }
        }

        /**********************************
         METHODE POUR DISTRIBUTION ALEATOIRE 
                    DE CARTES
        ***********************************/
        public List<Carte> distrbCarRando(int limit)
        {
            // Limite : nombre de cartes souhaité entre 2 et 8
            List<Carte> cartesDistribuees = new List<Carte>();

            for (int i = 0; i < limit; i++)
            {
                int randomIndex = rand.Next(pioche.Count);
                while (pioche[randomIndex] == null)
                {
                    randomIndex = rand.Next(pioche.Count);
                }

                cartesDistribuees.Add(pioche[randomIndex]);
                pioche[randomIndex] = null;
            }

            return cartesDistribuees;
        }

        /****************************
         METHODE DISTRIBUTION DE CARTES
        *****************************/
        public void distribuerCartes()
        {
            this.pioche = new Carte().creCarte();  // Remplir la pioche
            MelangPch();

            for (int i = 0; i < this.nombreJoueurs; i++)
            {
                Joueur joueur = coordonneesJoueur(i + 1);
                joueurs.Add(joueur);
                joueur.setMain(distrbCarRando(this.nombreCartes));
            }

            AfficherListeJoueurs();
            AfficherCartesJoueurs();
        }

        /*****************************
         METHODE RETOURNANT UN JOUEUR 
         DONT L IDENTIFIANT EST VALIDE
        ******************************/
        public Joueur retourJoueur(int numro)
        {
            Joueur joueurTeste = coordonneesJoueur(numro);

            while (joueurs.Any(j => j.getId() == joueurTeste.getId()))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"L'identifiant du joueur {joueurTeste.getNom()} {joueurTeste.getPreNom()} est déjà pris. Veuillez ressaisir.");
                Console.ResetColor();
                joueurTeste = coordonneesJoueur(numro);
            }

            return joueurTeste;
        }

        /***********************
          METHODE DEMARRER LE JEU
         ***********************/
        public void DemarrerJeu()
        {
            this.pioche = melangPioch();
            int premierJoueurIndex = rand.Next(joueurs.Count);
            Joueur premierJoueur = joueurs[premierJoueurIndex];

            Console.WriteLine($"Le premier joueur choisi au hasard est : {premierJoueur.getNom()} {premierJoueur.getPreNom()}");

            List<Joueur> ordreJoueurs = new List<Gamer>();
            ordreJoueurs.Add(premierJoueur);

            // Ajouter les autres joueurs dans l'ordre
            ordreJoueurs.AddRange(joueurs.Where(j => j != premierJoueur));

            Enregistrer enregistrement = new Enregistrer();

            // Boucle principale du jeu
            while (true)
            {
                foreach (Joueur joueurCourant in ordreJoueurs)
                {
                    if (joueurCourant.getMain().All(carte => carte == null))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nFIN DU JEU");
                        Console.WriteLine($"Dernière carte déposée : {enregistrement.dernierCpileDepo().toString()}");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Le gagnant est : {joueurCourant.getNom()} {joueurCourant.getPreNom()} (ID: {joueurCourant.getId()})");
                        Console.ResetColor();

                        return;
                    }

                    // Logique de dépôt de cartes
                    if (enregistrement.tesDepot())
                    {
                        enregistrement.CarteDepose += (sender, carte) =>
                        {
                            Console.WriteLine($"Carte déposée : {carte.valeur} de {carte.couleur}");
                        };
                        enregistrement.DeposerCarte(joueurCourant.getCarte2Main(joueurCourant.getMain().Count - 1), joueurCourant, pioche, joueurCourant.getMain());
                    }
                    else
                    {
                        Carte carte = enregistrement.ChoiceCarte(joueurCourant.getMain());
                        if (pioche.All(c => c == null))
                        {
                            pioche = enregistrement.getDpo();
                        }

                        enregistrement.DeposerCarte(carte, joueurCourant, pioche, joueurCourant.getMain());
                    }
                }
            }
        }

        /*******************************
         METHODE POUR AFFICHER LES JOUEURS
        *******************************/
        private void AfficherListeJoueurs()
        {
            Console.WriteLine("\nLISTE DES JOUEURS");
            foreach (var joueur in joueurs)
            {
                Console.WriteLine(joueur.toString());
            }
        }

        /*******************************
         METHODE POUR AFFICHER LES CARTES
         *******************************/
        private void AfficherCartesJoueurs()
        {
            foreach (var joueur in joueurs)
            {
                Console.WriteLine($"Liste de Cartes pour le Joueur {joueur.getNom()} {joueur.getPreNom()}:");
                Console.WriteLine(joueur.afichLisCart());
                Console.WriteLine();
            }
        }

        /****************************
         METHODE POUR MELANGER LA PIOCHE
        *****************************/
        public void MelangPch()
        {
            pioche = melangPioch();
        }
    }
