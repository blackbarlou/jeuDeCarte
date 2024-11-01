/* Groupe N12 TP1.
 * Membres du Groupe :
 *              Jean Thierry Lalong :       LALJ01379200
 *              Luciano Arex Ngougni :      NGOL69260500
 *              Nurudeen Abiola Fashola :   NURA25349801
 */
namespace tp1;

/**
 * cette classe represente le menu de notre jeu
 * Ce menu sera appele dans la classe pincipale de notre projet
 */
public class Menu
{
    public static void AfficherMenu()
    {
        Console.Clear();
        Console.WriteLine("\t \t [Bienvenue dans le Jeu] \t \t");

        int nombreJoueurs = SaisirNombre(
            "Saisissez le nombre de joueurs entre 2 et 4 : ", 
            2, 
            4, 
            "Le nombre de joueurs doit être un entier valide entre 2 et 4."
        );

        int nombreCartes = SaisirNombre(
            "Saisissez le nombre de cartes entre 2 et 8 : ", 
            2, 
            8, 
            "Le nombre de cartes doit être un entier valide entre 2 et 8. "
        );

        Partie partie = new Partie(nombreJoueurs, nombreCartes);
        partie.distribuerCartes();
        partie.DemarrerJeu();
    }
    
    // Méthode pour recuperer le nombre d'étudiant max et min selon l'interval défini et affiche un message en cas d'erreur
    private static int SaisirNombre(string message, int min, int max, string erreurMessage)
    {
        int valeur;
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (int.TryParse(input, out valeur) && valeur >= min && valeur <= max)
            {
                return valeur;
            }
                
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(erreurMessage);
            Console.ResetColor();
        }
    }
}