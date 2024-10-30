namespace tp1;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class TableDeJeu
    {
        // Déclaration du delegate et de l'événement
        public delegate void CarteDeposeeEventHandler(object sender, Carte carte);
        public event CarteDeposeeEventHandler CarteDeposee;

        private List<Carte> pileDepot = new List<Carte>();
        private List<Carte> cartesTemporaire = new List<Carte>();
        private Random random = new Random();

        /*****************************
        MÉTHODE POUR DÉPOSER OU PIOCHER UNE CARTE
        ******************************/
        public async Task DeposerCarteAsync(Carte carte, Joueur joueur, List<Carte> pioche, List<Carte> main)
        {
            if (EstCoupValide(carte))
            {
                pileDepot.Add(carte);

                int indiceCarte = main.IndexOf(carte);
                if (indiceCarte >= 0)
                {
                    main[indiceCarte] = null;
                }
                
                AfficherChargement(joueur, $"{joueur.Nom} a joué", "en train de jouer");
                Console.WriteLine($"{joueur.Nom} {joueur.Prenom} a joué la carte {carte}");

                CarteDeposee?.Invoke(this, carte);
                await Task.Delay(3000); // Retarder les traitements
            }
            else if (carte == null && pioche.Any(c => c != null))
            {
                Carte cartePiochée = pioche.LastOrDefault(c => c != null);
                if (cartePiochée != null)
                {
                    joueur.AjouterCarteDansMain(cartePiochée);
                    pioche.Remove(cartePiochée);

                    AfficherChargement(joueur, "pioche carte en cours", $"a pioché une carte : {cartePiochée}");
                    Console.WriteLine($"{joueur.Nom} a pioché une carte : {cartePiochée}");
                }
            }
        }

        /*****************************
        MÉTHODE POUR OBTENIR LES CARTES DE LA PILE
        ******************************/
        public List<Carte> RecupererDepot()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Fin de la pile de pioche.");
            Carte derniereCarte = DerniereCartePileDepot();
            Console.WriteLine($"La dernière carte sur la pile de dépôt : {derniereCarte}");
            Console.ResetColor();

            List<Carte> cartesMelangees = MelangerDepot();
            pileDepot.Clear();
            pileDepot.Add(derniereCarte);
            return cartesMelangees;
        }

        /*****************************
        MÉTHODE POUR MÉLANGER LES CARTES DU DÉPÔT
        ******************************/
        private List<Carte> MelangerDepot()
        {
            cartesTemporaire.Clear();

            while (pileDepot.Any(c => c != null))
            {
                int indexAleatoire = random.Next(pileDepot.Count);
                Carte carte = pileDepot[indexAleatoire];
                if (carte != null)
                {
                    cartesTemporaire.Add(carte);
                    pileDepot[indexAleatoire] = null;
                }
            }

            return cartesTemporaire;
        }

        /*****************************
        MÉTHODE RETOURNANT LA DERNIÈRE CARTE DE LA PILE
        ******************************/
        public Carte DerniereCartePileDepot()
        {
            return pileDepot.LastOrDefault(c => c != null);
        }

        /*****************************
        MÉTHODE VALIDANT LE COUP
        ******************************/
        private bool EstCoupValide(Carte carte)
        {
            if (pileDepot.Count == 0)
                return true;

            Carte derniereCarte = DerniereCartePileDepot();
            return carte != null && 
                   (carte.CouleurCarte == derniereCarte.CouleurCarte || carte.TypeCarte == derniereCarte.TypeCarte);
        }

        /*****************************
        MÉTHODE POUR VÉRIFIER SI LE DÉPÔT EST VIDE
        ******************************/
        public bool EstDepotVide()
        {
            return pileDepot.All(carte => carte == null);
        }

        /*****************************
        MÉTHODE POUR CHOISIR UNE CARTE DE LA MAIN DU JOUEUR
        ******************************/
        public Carte ChoisirCarte(List<Carte> main)
        {
            Carte derniereCarte = DerniereCartePileDepot();
            return main.FirstOrDefault(carte => carte != null && (carte.CouleurCarte == derniereCarte.CouleurCarte || carte.TypeCarte == derniereCarte.TypeCarte));
        }

        /*****************************
        METHODE POUR AFFICHER UN CHARGEMENT
        ******************************/
        private static void AfficherChargement(Joueur joueur, string message, string action)
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\nAnalyse du jeu en cours...");
            Console.ResetColor();
            
            for (int i = 0; i < 10; i++)
            {
                Console.Write(".");
                Thread.Sleep(500); // Délai de 500 millisecondes
            }

            Console.SetCursorPosition(0, Console.CursorTop);
            Console.WriteLine($"\n{joueur.Prenom}, à vous de jouer !");
        }
    }
