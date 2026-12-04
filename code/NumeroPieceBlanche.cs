using UnityEngine;

public class NumeroPieceBlanche : MonoBehaviour
{
    public string ConvertirCase(int numeroCase)
    {
        if (numeroCase < 0 || numeroCase > 63)
            return "Case invalide";

        int colonne = numeroCase % 8;
        int rangee = numeroCase / 8;

        char lettre = (char)('A' + colonne);
        return lettre.ToString() + (rangee + 1);
    }
}