using UnityEngine;

public class PieceEchecs : MonoBehaviour
{
    // Couleur réelle de la pièce, quelle que soit l'orientation de la caméra.
    public bool estBlanc;

    // Ce champ conserve le réglage des pions déjà configurés dans l'Inspector.
    public bool estPion;
    public TypePiece type;

    public TypePiece TypeActuel => estPion ? TypePiece.Pion : type;

    public void DefinirType(TypePiece nouveauType)
    {
        type = nouveauType;
        estPion = nouveauType == TypePiece.Pion;
    }
}
