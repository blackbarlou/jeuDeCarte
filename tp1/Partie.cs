﻿namespace tp1;

using System;
using System.Collections.Generic;
using System.Linq;

public class Partie : IPartie
    {
        private List<Joueur> joueurs = new List<Joueur>();           // Liste des joueurs
        private List<Carte> pioche = new List<Carte>();            // Pioche de cartes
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
        MÉTHODE MÉLANGEANT LES CARTES
        DE LA PILE DE PIOCHE
         ******************************/
        // Mélange la pile de pioche en sélectionnant aléatoirement chaque carte pour la réorganiser dans un ordre différent.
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
        MÉTHODE: ENREGISTRANT LES COORDONNÉES
         D'UN JOUEUR
        ******************************/
        // Enregistre les informations (nom, prénom, ID) d'un joueur et vérifie la validité de l'ID saisi.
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
         MÉTHODE POUR DISTRIBUTION ALÉATOIRE 
        DES CARTES AUX JOUEURS
        ***********************************/
         // Distribue un nombre spécifié de cartes, sélectionnées aléatoirement, depuis la pioche aux joueurs.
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

        Carte PaquetDeCartes = new Carte(CouleurCarte.Trèfle, TypeCarte.Quatre);
        
        /****************************
         MÉTHODE POUR DISTRIBUER LES CARTES AUX JOUEURS
      *****************************/
        // Distribue des cartes aux joueurs et affiche les mains des joueurs.
        public void distribuerCartes()
        {
             List<Carte> tp = new List<Carte>();
            this.pioche = PaquetDeCartes.CreerPaquet();  // Remplir la pioche
            
            switch (this.nombreJoueurs)
            {

                case 2:

                    MelangPch();
                    Console.WriteLine();
                    //DONNEE JOUEUR 1
                    joueurs = new List<Joueur>(2);
                    joueurs.Add(coordonneesJoueur(1));

                    if (joueurs[0] != null)
                    {
                        joueurs[0].Main = distrbCarRando(this.nombreCartes);
                    }

                    //DONNEE JOUEUR 2
                    joueurs.Add(coordonneesJoueur(2));
                    joueurs[1].Main = distrbCarRando(this.nombreCartes);

                    //AFFICHE LISTE DE JOUEURS
                    Console.WriteLine();
                    Console.WriteLine("LISTE DES JOUEURS");
                    Console.WriteLine(joueurs[0].ToString());
                    Console.WriteLine(joueurs[1].ToString());
                    Console.WriteLine();

                    //AFFICHE LISTE DE CARTES
                    Console.WriteLine("Liste de Cartes pour le Joueur (1)" + " " + joueurs[0].Nom + " " + joueurs[0].Prenom);
                    Console.WriteLine(joueurs[0].AfficherMain());
                    Console.WriteLine();
                    Console.WriteLine("Liste de Cartes pour le Joueur (2)" + " " + joueurs[1].Nom + " " + joueurs[1].Prenom);
                    Console.WriteLine(joueurs[1].AfficherMain());
                    Console.WriteLine();

                    break;


                case 3:

                    MelangPch();
                    Console.WriteLine();
                    //DONNEE JOUEUR 1
                    joueurs = new List<Joueur>(3);
                    joueurs.Add(coordonneesJoueur(1));

                    if (joueurs[0] != null)
                    {
                        joueurs[0].Main = distrbCarRando(this.nombreCartes);
                    }

                    //DONNEE JOUEUR 2
                    joueurs.Add(retourJoueur(2));
                    joueurs[1].Main = (distrbCarRando(this.nombreCartes));


                    //DONNEE JOUEUR 3
                    joueurs.Add(retourJoueur(3));
                    joueurs[2].Main = (distrbCarRando(this.nombreCartes));

                    //AFFICHE LISTE DE JOUEURS
                    Console.WriteLine();

                    Console.WriteLine("LISTE DES JOUEURS");
                    Console.WriteLine(joueurs[0].ToString());

                    Console.WriteLine(joueurs[1].ToString());

                    Console.WriteLine(joueurs[2].ToString());
                    Console.WriteLine();


                    //AFFICHE LISTE DE CARTES
                    Console.WriteLine("Liste de Cartes pour le Joueur (1)" + " " + joueurs[0].Nom + " " + joueurs[0].Prenom);
                    Console.WriteLine(joueurs[0].AfficherMain());  // distrbCarRando(8) ici permettre a ce ke ce soit juste le joueur ki entre le nombre souhaiter
                    Console.WriteLine();
                    Console.WriteLine("Liste de Cartes pour le Joueur (2)" + " " + joueurs[1].Nom + " " + joueurs[1].Prenom);
                    Console.WriteLine(joueurs[1].AfficherMain());
                    Console.WriteLine();
                    Console.WriteLine("Liste de Cartes pour le Joueur (3)" + " " + joueurs[2].Nom + " " + joueurs[2].Prenom);
                    Console.WriteLine(joueurs[2].AfficherMain());
                    Console.WriteLine();
                    break;

                case 4:

                    MelangPch();
                    Console.WriteLine();
                    //DONNEE JOUEUR 1
                    joueurs = new List<Joueur>(4);

                    joueurs.Add(coordonneesJoueur(1));
                    if (joueurs[0] != null)
                    {
                        joueurs[0].Main = (distrbCarRando(this.nombreCartes));
                    }

                    //DONNEE JOUEUR 2
                    joueurs.Add(retourJoueur(2));
                    joueurs[1].Main = (distrbCarRando(this.nombreCartes));


                    //DONNEE JOUEUR 3
                    joueurs.Add(retourJoueur(3));
                    joueurs[2].Main = (distrbCarRando(this.nombreCartes));

                    //DONNEE JOUEUR 4
                    joueurs.Add(retourJoueur(4));
                    joueurs[3].Main = (distrbCarRando(this.nombreCartes));

                    //AFFICHE LISTE DE JOUEURS
                    Console.WriteLine();
                    Console.WriteLine("LISTE DES JOUEURS");
                    Console.WriteLine(joueurs[0].ToString());
                    Console.WriteLine(joueurs[1].ToString());
                    Console.WriteLine(joueurs[2].ToString());
                    Console.WriteLine(joueurs[3].ToString());
                    Console.WriteLine();


                    //AFFICHE LISTE DE CARTES
                    Console.WriteLine("Liste de Cartes pour le Joueur (1)" + " " + joueurs[0].Nom + " " + joueurs[0].Prenom);
                    Console.WriteLine(joueurs[0].AfficherMain()); 
                    Console.WriteLine();
                    Console.WriteLine("Liste de Cartes pour le Joueur (2)" + " " + joueurs[1].Nom + " " + joueurs[1].Prenom);
                    Console.WriteLine(joueurs[1].AfficherMain());
                    Console.WriteLine();
                    Console.WriteLine("Liste de Cartes pour le Joueur (3)" + " " + joueurs[2].Nom + " " + joueurs[2].Prenom);
                    Console.WriteLine(joueurs[2].AfficherMain());
                    Console.WriteLine();
                    Console.WriteLine("Liste de Cartes pour le Joueur (4)" + " " + joueurs[3].Nom + " " + joueurs[3].Prenom);
                    Console.WriteLine(joueurs[3].AfficherMain());
                    Console.WriteLine();

                    break;
            }
        }

        /*****************************
        METHODE RETOURNANT UN JOUEUR 
        DONT L IDENTIFIANT EST VALIDE
        ******************************/
        // Vérifie si l'identifiant du joueur est unique, en demandant un nouvel identifiant en cas de doublon.
        public Joueur retourJoueur(int numro)
        {
            Joueur joueurTeste = coordonneesJoueur(numro);

            while (joueurs.Any(j => j.Id == joueurTeste.Id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"L'identifiant du joueur {joueurTeste.Nom} {joueurTeste.Prenom} est déjà pris. Veuillez ressaisir.");
                Console.ResetColor();
                joueurTeste = coordonneesJoueur(numro);
            }

            return joueurTeste;
        }

        /***********************
          METHODE DEMARRER LE JEU
         ***********************/
        public List<Carte> DistribuerCartesAleatoires(int limite)
        {
            throw new NotImplementedException();
        }

        public void DemarrerJeu()
        {
            this.pioche = melangPioch();
            int premierJoueurIndex = rand.Next(joueurs.Count);
            Joueur premierJoueur = joueurs[premierJoueurIndex];

             Console.WriteLine("Voulez-vous attribuer une technique de jeux à un joueur : 1 pour Oui, 0 pour Non");
            
            int choix;
            while (true)
            {
                if (!int.TryParse(Console.ReadLine(), out choix) || (choix != 1 && choix != 0))
                {
                    Console.WriteLine("Veuillez entrer 1 pour Oui ou 0 pour Non.");
                    continue; // Redemande à l'utilisateur de saisir un choix valide
                }
                break; // Sort de la boucle si le choix est valide
            }

            if (choix == 1)
            {
                Console.WriteLine("Veuillez choisir le joueur à qui attribuer l'automate ou technique de jeu");
                int indexJoueur = 1;
                foreach (Joueur joueur in joueurs)
                {
                    Console.WriteLine($"{indexJoueur} : {joueur.ToString()}");
                    indexJoueur++;
                }
                
                int choixJoueur;
                while (true)
                {
                    if (!int.TryParse(Console.ReadLine(), out choixJoueur) || choixJoueur < 1 || choixJoueur > joueurs.Count)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Erreur de choix du joueur, veuillez réessayer.");
                        Console.ResetColor();
                        continue; // Redemande à l'utilisateur de saisir un choix valide
                    }
                    break; // Sort de la boucle si le choix est valide
                }
                
                premierJoueur = joueurs[choixJoueur - 1]; // Ajuste l'index pour la liste zéro-indexée
                Console.WriteLine("Veuillez choisir l'automate ou technique de jeu à attribuer au joueur");
                
                int indexEnum = 1;
                foreach (EnumAutomate automate in Enum.GetValues(typeof(EnumAutomate)))
                {
                    Console.WriteLine($"{indexEnum} : {automate}");
                    indexEnum++;
                }

                int choixAutomate;
                while (true)
                {
                    if (!int.TryParse(Console.ReadLine(), out choixAutomate) || choixAutomate < 1 || choixAutomate > Enum.GetValues(typeof(EnumAutomate)).Length)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Erreur de choix de l'automate, veuillez réessayer.");
                        Console.ResetColor();
                        continue; // Redemande à l'utilisateur de saisir un choix valide
                    }
                    break; // Sort de la boucle si le choix est valide
                }
                
                Console.WriteLine($"Le joueur choisi est :  {premierJoueur.Nom} {premierJoueur.Prenom} avec une technique de jeux {(EnumAutomate)Enum.GetValues(typeof(EnumAutomate)).GetValue(choixAutomate - 1)}");
            }else{Console.WriteLine($"Le premier joueur choisi au hasard est : {premierJoueur.Nom} {premierJoueur.Prenom}");}
            
            
            
            List<Joueur> ordreJoueurs = new List<Joueur>();
            ordreJoueurs.Add(premierJoueur);

            // Ajouter les autres joueurs dans l'ordre
            ordreJoueurs.AddRange(joueurs.Where(j => j != premierJoueur));

            TableDeJeu tableDeJeu = new TableDeJeu();

            // Boucle principale du jeu
            while (true)
            {
                foreach (Joueur joueurCourant in ordreJoueurs)
                {
                    if (joueurCourant.Main.All(carte => carte == null))
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\nFIN DU JEU");
                        Console.WriteLine($"Dernière carte déposée : {tableDeJeu.DerniereCartePileDepot().ToString()}");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Le gagnant est : {joueurCourant.Nom} {joueurCourant.Prenom} (ID: {joueurCourant.Id})");
                        Console.ResetColor();
                        
                        List<Joueur> JoueurRestant = new List<Joueur>();
                        foreach (Joueur joueur in ordreJoueurs)
                        {
                            if (!joueur.Main.All(carte => carte == null))
                            {
                                //ajout des joueurs restant a la fin du jeu
                                JoueurRestant.Add(joueur);
                            }
                        }
                        int index = 2;
                        foreach (var joueurRestantClassement in JoueurRestant.OrderBy(joueur => joueur.Main.Count).ToList())
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                             Console.WriteLine($"Le joueur  : {joueurRestantClassement.Nom} a la position {index} il lui reste {joueurRestantClassement.Main.Count}");
                             Console.ResetColor();
                             // Incrémenter l'index à chaque itération
                            index++;
                        }
                        return;
                    }

                    // Logique de dépôt de cartes
                    if (tableDeJeu.EstDepotVide())
                    {
                        tableDeJeu.CarteDeposee += (sender, carte) =>
                        {
                            Console.WriteLine($"Carte déposée : {carte.TypeCarte} de {carte.CouleurCarte}");
                        };
                        tableDeJeu.DeposerCarteAsync(joueurCourant.GetCarteDansMain(joueurCourant.Main.Count - 1), joueurCourant, pioche, joueurCourant.Main);
                    }
                    else
                    {
                        Carte carte = tableDeJeu.ChoisirCarte(joueurCourant.Main);
                        if (pioche.All(c => c == null))
                        {
                            pioche = tableDeJeu.RecupererDepot();
                        }

                        tableDeJeu.DeposerCarteAsync(carte, joueurCourant, pioche, joueurCourant.Main);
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
                Console.WriteLine(joueur.ToString());
            }
        }

        /*******************************
         METHODE POUR AFFICHER LES CARTES
         *******************************/
        private void AfficherCartesJoueurs()
        {
            foreach (var joueur in joueurs)
            {
                Console.WriteLine($"Liste de Cartes pour le Joueur {joueur.Nom} {joueur.Prenom}:");
                Console.WriteLine(joueur.AfficherMain());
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
