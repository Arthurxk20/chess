using System; // Permet d'utiliser Math.Abs dans le script.

public static class Pion
{
    // BoardManager appelle cette méthode avec les infos sur le coup tenté.
    public static bool PeutJouer(
        int caseDepart,                // Numéro de la case du pion.
        int caseArrivee,               // Numéro de la case cliquée.
        int sens,                      // +1 pour un blanc, -1 pour un noir si A1 = 0.
        bool arriveeVide,              // true si la case cliquée est vide.
        bool arriveeEnnemie,           // true si une pièce adverse occupe la case.
        bool caseIntermediaireVide)    // true si la case juste devant le pion est vide.
    {
        // Les numéros de case vont de 0 à 63.
        // « || » veut dire « ou ». Une seule case invalide suffit pour refuser le coup.
        if (caseDepart < 0 || caseDepart >= 64 ||
            caseArrivee < 0 || caseArrivee >= 64)
        {
            // Termine la méthode et renvoie false à BoardManager.
            return false;
        }

        // La division entière par 8 donne la rangée.
        // Exemple avec 12 : 12 / 8 donne 1, car C# garde la partie entière.
        int rangeeDepart = caseDepart / 8;
        int rangeeArrivee = caseArrivee / 8;

        // « % » donne le reste de la division, donc la colonne.
        // Exemple avec 12 : 12 % 8 donne 4.
        int colonneDepart = caseDepart % 8;
        int colonneArrivee = caseArrivee % 8;

        // On calcule combien de rangées et de colonnes séparent les deux cases.
        // Un écart de colonne de 0 signifie que le pion reste dans sa colonne.
        int ecartRangee = rangeeArrivee - rangeeDepart;
        int ecartColonne = colonneArrivee - colonneDepart;

        // Math.Abs transforme -1 en 1. On accepte donc une colonne à gauche
        // ou à droite. « && » exige aussi une rangée vers l'avant.
        if (Math.Abs(ecartColonne) == 1 && ecartRangee == sens)
        {
            // On renvoie directement la valeur reçue de BoardManager :
            // true si un adversaire est sur la case, false sinon.
            return arriveeEnnemie;
        }

        // Pour avancer tout droit, il faut rester dans la même colonne.
        // « !arriveeVide » veut dire que la case d'arrivée est occupée.
        if (ecartColonne != 0 || !arriveeVide)
        {
            return false;
        }

        // À ce stade, le déplacement est tout droit et l'arrivée est vide.
        // Si le pion avance d'une seule rangée dans le bon sens, on accepte.
        if (ecartRangee == sens)
        {
            return true;
        }

        // Les rangées sont comptées à partir de 0 dans le code.
        // Blanc : rangée 2 sur l'échiquier, donc 1 dans le code.
        // Noir : rangée 7 sur l'échiquier, donc 6 dans le code.
        int rangeeInitiale = sens == 1 ? 1 : 6; // ecriture simplifiée de if (sens == 1) { rangeeInitiale = 1; } else { rangeeInitiale = 6; }

        // Pour avancer de deux cases, les trois conditions doivent être vraies.
        // C# calcule le résultat de cette expression et le renvoie.
        return rangeeDepart == rangeeInitiale &&
               ecartRangee == 2 * sens &&
               caseIntermediaireVide;
    }
}