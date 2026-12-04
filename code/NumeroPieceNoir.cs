using UnityEngine;

public class NumeroPieceNoir : MonoBehaviour
{
    public string ConvertirCase(int numeroCase)
    {
        if (numeroCase < 0 || numeroCase > 63)
            return "Case invalide";

        int colonne = 7 - (numeroCase % 8);
        int rangee = 7 - (numeroCase / 8);

        char lettre = (char)('A' + colonne);
        return lettre.ToString() + (rangee + 1);
    }
}