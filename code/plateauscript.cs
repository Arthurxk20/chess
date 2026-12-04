using UnityEngine;

public class plateauscript : MonoBehaviour
{
    // Référence vers le BoardManager
    public BoardManager bm;

    // Référence vers l'échiquier graphique
    public Transform echiquier;

    // Numéro de la case de départ de la pièce
    [Range(0, 63)]
    public int caseDepart;

    void Start()
    {
        // Positionne la pièce sur sa case de départ
        transform.position = bm.PositionCase(caseDepart);

        // Adapte la taille de la pièce à celle du plateau
        AdapterTaille();

        // En mode manuel, le plateau apprend quelle pièce occupe cette case.
        bm.EnregistrerPiece(caseDepart, GetComponent<PieceEchecs>());
    }

    // FONCTION : Adaptation de la taille de la pièce
    public void AdapterTaille()
    {
        // Calcul des coefficients de proportionnalité
        float coefficientX = 0.1042f / 0.4865707f;
        float coefficientY = 0.09f / 0.4857995f;

        // Récupération du Scale de l'échiquier
        float tailleX = echiquier.localScale.x;
        float tailleY = echiquier.localScale.y;

        // Calcul du nouveau Scale de la pièce
        float pieceX = tailleX * coefficientX;
        float pieceY = tailleY * coefficientY;

        // Application du nouveau Scale
        // Conservation de la valeur Z
        transform.localScale = new Vector3(
            pieceX, pieceY, transform.localScale.z);
    }
}