namespace tp1;
/* Groupe N12 TP1.
 * Membres du Groupe :
 *              Jean Thierry Lalong :       LALJ01379200
 *              Luciano Arex Ngougni :      NGOL69260500
 *              Nurudeen Abiola Fashola :   NURA25349801
 */
/**
 * cette classe represente une carte.
 * Nous allons ici implementer toutes les methodes propres a une carte
 */
public class Carte
{ 
    public CouleurCarte CouleurCarte { get; private set; }
    public TypeCarte TypeCarte { get; private set; }
    private List<Carte> PaquetDeCartes;

    public Carte(CouleurCarte couleur, TypeCarte valeur)
    {
        this.CouleurCarte = couleur;
        this.TypeCarte = valeur;
        PaquetDeCartes = new List<Carte>();
    }

    /* METHODE POUR FORMER LE PAQUET DE CARTES */
    public List<Carte> CreerPaquet()
    {
        int compteur = 0;
        PaquetDeCartes = new List<Carte>(52);
        foreach (CouleurCarte couleur in Enum.GetValues(typeof(CouleurCarte)))
        {
            foreach (TypeCarte valeur in Enum.GetValues(typeof(TypeCarte)))
            {
                PaquetDeCartes.Add(new Carte(couleur, valeur));
                compteur++;
            }
        }

        return PaquetDeCartes;
    }

    public override string ToString()
    {
        return this.TypeCarte + " de " + this.CouleurCarte;
    }
}
