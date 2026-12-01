using UnityEngine;

using UnityEngine;

public class BoardManager : MonoBehaviour
{
    // Création du tableau logique de 64 cases
    int[,] plateau = new int[8, 8];

    // Référence vers le collider qui délimite l'échiquier
    public BoxCollider2D echiquier;

    // Fonction permettant de récupérer la position d'une case
    public Vector3 PositionCase(int numeroCase)
    {
        // Récupération des dimensions de l'échiquier
        float largeur = echiquier.bounds.size.x;
        float hauteur = echiquier.bounds.size.y;

        // Calcul des dimensions d'une seule case
        float largeurCase = largeur / 8;
        float hauteurCase = hauteur / 8;

        // Conversion du numéro de case en colonne et ligne
        int x = numeroCase % 8;
        int y = numeroCase / 8;

        // Récupération du coin inférieur gauche de l'échiquier
        float origineX = echiquier.bounds.min.x;
        float origineY = echiquier.bounds.min.y;

        // Calcul du centre de la case demandée
        float positionX = origineX + (x + 0.5f) * largeurCase;
        float positionY = origineY + (y + 0.5f) * hauteurCase;

        // Retourne la position de la case dans Unity
        return new Vector3(positionX, positionY, echiquier.bounds.center.z);
    }

    void Start()
    {
        // Test : afficher la position de la case 8
        Debug.Log(PositionCase(8));
    }
}
