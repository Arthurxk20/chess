using UnityEngine;
using UnityEngine.InputSystem;

public class BoardManager : MonoBehaviour
{
    // Tableau logique représentant les 64 cases de l'échiquier
    // Il servira plus tard à mémoriser les pièces présentes
    int[,] plateau = new int[8, 8];

    // Référence vers le Collider qui délimite la surface jouable
    public BoxCollider2D echiquier;
    private NumeroPieceBlanche convertisseurBlanc;
    private NumeroPieceNoir convertisseurNoir;


    // FONCTION 1 : Convertir un numéro de case en position Unity

    public Vector3 PositionCase(int numeroCase)
    {
        // Récupération des dimensions totales de l'échiquier
        float largeur = echiquier.bounds.size.x;
        float hauteur = echiquier.bounds.size.y;

        // Calcul des dimensions d'une case
        float largeurCase = largeur / 8;
        float hauteurCase = hauteur / 8;

        // Calcul de la colonne grâce au reste de la division
        int x = numeroCase % 8;

        // Calcul de la ligne grâce à la division entière
        int y = numeroCase / 8;

        // Récupération du coin inférieur gauche du plateau
        float origineX = echiquier.bounds.min.x;
        float origineY = echiquier.bounds.min.y;

        // Calcul du centre de la case demandée
        // Le coefficient 0.5 permet de viser le milieu de la case
        float positionX = origineX + (x + 0.5f) * largeurCase;
        float positionY = origineY + (y + 0.5f) * hauteurCase;

        // Retourne les coordonnées physiques de la case
        return new Vector3(positionX, positionY,
                           echiquier.bounds.center.z);
    }


    // FONCTION 2 : Détecter les clics du joueur

    void Update()
    {
        // Vérifie qu'une souris existe et que le joueur vient de cliquer
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Récupération de la position de la souris en pixels
            Vector2 souris = Mouse.current.position.ReadValue();

            // Calcul de la distance entre la caméra et l'échiquier
            float distance = echiquier.bounds.center.z
                             - Camera.main.transform.position.z;

            // Conversion des coordonnées écran en coordonnées Unity
            Vector3 position = Camera.main.ScreenToWorldPoint(
                new Vector3(souris.x, souris.y, distance));

            // Appel de la fonction qui calcule le numéro de case
            int numeroCase = DetecterCase(position);

          if (numeroCase < 0)
         return;

    string nomCase;

    if (convertisseurBlanc != null)
    nomCase = convertisseurBlanc.ConvertirCase(numeroCase);
    else if (convertisseurNoir != null)
        nomCase = convertisseurNoir.ConvertirCase(numeroCase);
    else
    {
    Debug.LogError("Ajoute NumeroPieceBlanche ou NumeroPieceNoir au même objet que BoardManager.");
    return;
}

Debug.Log("Case sélectionnée : " + nomCase);
        }
    }


    // FONCTION 3 : Convertir une position Unity en numéro de case

    public int DetecterCase(Vector3 position)
    {
        // Calcul des dimensions d'une case
        float largeurCase = echiquier.bounds.size.x / 8;
        float hauteurCase = echiquier.bounds.size.y / 8;

        // Calcul de la colonne du clic
        // FloorToInt arrondit à l'entier inférieur
        int x = Mathf.FloorToInt(
            (position.x - echiquier.bounds.min.x) / largeurCase);

        // Calcul de la ligne du clic
        int y = Mathf.FloorToInt(
            (position.y - echiquier.bounds.min.y) / hauteurCase);

        // Vérifie si le clic se trouve en dehors de l'échiquier
        // Les coordonnées valides sont comprises entre 0 et 7
        if (x < 0 || x >= 8 || y < 0 || y >= 8)
        {
            // signifie qu'aucune case n'a été sélectionnée
            return -1;
        }

        // Conversion de la ligne et de la colonne en numéro de case
        return y * 8 + x;
    }
    void Awake()
{
    convertisseurBlanc = GetComponent<NumeroPieceBlanche>();
    convertisseurNoir = GetComponent<NumeroPieceNoir>();
}
}