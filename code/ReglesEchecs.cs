using System;
using System.Collections.Generic;
using System.Text;

// Les valeurs servent aussi à retrouver le sprite correspondant dans BoardManager.
public enum TypePiece { Aucune = 0, Pion, Cavalier, Fou, Tour, Dame, Roi }

public sealed class ReglesEchecs
{
    // A1 = 0, H8 = 63. Un nombre positif représente une pièce blanche.
    // Exemple : +4 est une tour blanche, -4 une tour noire, 0 une case vide.
    private readonly int[] cases = new int[64];
    private readonly bool[] casesModifiees = new bool[64];
    private int cibleEnPassant = -1;
    private int demiCoupsSansPionNiCapture;
    private readonly Dictionary<string, int> repetitions = new Dictionary<string, int>();
    private int repetitionsActuelles;
    public int Tour { get; private set; } = 1;

    public int PieceSur(int index) => cases[index];

    public void Placer(int index, TypePiece type, bool estBlanc)
    {
        cases[index] = (estBlanc ? 1 : -1) * (int)type;
    }

    public struct Coup
    {
        public int Depart, Arrivee, Capture, TourDepart, TourArrivee;
        public bool Promotion;
    }

    // Construit le coup et vérifie la sécurité du roi sur le plateau simulé.
    public bool Essayer(int depart, int arrivee, out Coup coup)
    {
        coup = new Coup
        {
            Depart = depart, Arrivee = arrivee, Capture = arrivee,
            TourDepart = -1, TourArrivee = -1
        };
        if (depart < 0 || depart >= 64 || arrivee < 0 || arrivee >= 64 || depart == arrivee)
            return false;

        int piece = cases[depart];
        int cible = cases[arrivee];
        if (Math.Sign(piece) != Tour || Math.Sign(cible) == Tour ||
            Math.Abs(cible) == (int)TypePiece.Roi)
            return false;

        if (Math.Abs(piece) == (int)TypePiece.Pion)
        {
            int devant = depart + 8 * Tour;
            bool devantVide = devant >= 0 && devant < 64 && cases[devant] == 0;
            if (!Pion.PeutJouer(depart, arrivee, Tour, cible == 0, cible != 0, devantVide))
            {
                // Prise en passant : on arrive sur une case vide et on retire le pion à côté.
                int cote = arrivee - 8 * Tour;
                if (arrivee != cibleEnPassant || cible != 0 ||
                    !Attaque(depart, arrivee) || cases[cote] != -Tour * (int)TypePiece.Pion)
                    return false;
                coup.Capture = cote;
            }

            coup.Promotion = arrivee / 8 == (Tour == 1 ? 7 : 0);
        }
        else if (Math.Abs(piece) == (int)TypePiece.Roi && Math.Abs(arrivee - depart) == 2)
        {
            if (!PreparerRoque(ref coup))
                return false;
        }
        else if (!Attaque(depart, arrivee))
        {
            return false;
        }

        // Sauvegarde les cases qui vont changer pour annuler la simulation.
        int capture = cases[coup.Capture];
        AppliquerCases(coup, TypePiece.Dame);
        bool roiEnSecurite = !EstEnEchec(Tour);
        cases[depart] = piece;
        cases[arrivee] = 0;
        cases[coup.Capture] = capture;
        if (coup.TourDepart >= 0)
        {
            cases[coup.TourDepart] = cases[coup.TourArrivee];
            cases[coup.TourArrivee] = 0;
        }

        return roiEnSecurite;
    }

    public void Jouer(Coup coup, TypePiece promotion)
    {
        int piece = cases[coup.Depart];
        if (repetitions.Count == 0)
            MemoriserPosition();

        // Un coup de pion ou une capture remet le compteur de nulle à zéro.
        if (Math.Abs(piece) == (int)TypePiece.Pion || cases[coup.Capture] != 0)
            demiCoupsSansPionNiCapture = 0;
        else
            demiCoupsSansPionNiCapture++;

        AppliquerCases(coup, promotion);

        // Le roi et les tours perdent leur droit au roque dès qu'ils bougent.
        // On marque également la destination : une tour capturée ne récupère pas ce droit.
        casesModifiees[coup.Depart] = true;
        casesModifiees[coup.Arrivee] = true;

        // La prise en passant n'est possible que juste après un double pas.
        cibleEnPassant = -1;
        if (Math.Abs(piece) == (int)TypePiece.Pion && Math.Abs(coup.Arrivee - coup.Depart) == 16)
            cibleEnPassant = (coup.Arrivee + coup.Depart) / 2;

        Tour = -Tour;
        MemoriserPosition();
    }

    public bool NulleReclamable => repetitionsActuelles >= 3 || demiCoupsSansPionNiCapture >= 100;
    public bool NulleAutomatique =>
        repetitionsActuelles >= 5 || demiCoupsSansPionNiCapture >= 150 || MaterielInsuffisant();

    private void MemoriserPosition()
    {
        StringBuilder cle = new StringBuilder(72);
        foreach (int piece in cases)
            cle.Append((char)('a' + piece + 6));
        cle.Append(Tour == 1 ? 'B' : 'N');

        // Deux plateaux visuellement identiques diffèrent si le roque reste possible
        // dans l'un des deux. On ajoute donc les quatre droits à la clé.
        AjouterDroitRoque(cle, 4, 0, 1);
        AjouterDroitRoque(cle, 4, 7, 1);
        AjouterDroitRoque(cle, 60, 56, -1);
        AjouterDroitRoque(cle, 60, 63, -1);

        // La prise en passant ne compte que si un pion a réellement le droit de la jouer.
        if (cibleEnPassant >= 0)
        {
            int rangee = cibleEnPassant / 8 - Tour;
            int colonne = cibleEnPassant % 8;
            for (int voisin = colonne - 1; voisin <= colonne + 1; voisin += 2)
            {
                if (voisin < 0 || voisin >= 8)
                    continue;

                int depart = rangee * 8 + voisin;
                if (cases[depart] == Tour * (int)TypePiece.Pion && Essayer(depart, cibleEnPassant, out _))
                {
                    cle.Append(cibleEnPassant);
                    break;
                }
            }
        }

        string position = cle.ToString();
        repetitions.TryGetValue(position, out int precedentes);
        repetitionsActuelles = precedentes + 1;
        repetitions[position] = repetitionsActuelles;
    }

    private void AjouterDroitRoque(StringBuilder cle, int roi, int tour, int couleur)
    {
        bool droit = !casesModifiees[roi] && !casesModifiees[tour] &&
                     cases[roi] == couleur * (int)TypePiece.Roi &&
                     cases[tour] == couleur * (int)TypePiece.Tour;
        cle.Append(droit ? '1' : '0');
    }

    private bool MaterielInsuffisant()
    {
        int fous = 0;
        int cavaliers = 0;
        int couleurCaseFou = -1;
        for (int index = 0; index < 64; index++)
        {
            switch ((TypePiece)Math.Abs(cases[index]))
            {
                case TypePiece.Aucune:
                case TypePiece.Roi:
                    break;
                case TypePiece.Cavalier:
                    cavaliers++;
                    break;
                case TypePiece.Fou:
                    int couleur = (index / 8 + index % 8) % 2;
                    if (fous > 0 && couleur != couleurCaseFou)
                        return false;
                    couleurCaseFou = couleur;
                    fous++;
                    break;
                default:
                    return false;
            }
        }

        // Rois seuls, un seul cavalier, ou uniquement des fous sur la même couleur.
        return cavaliers == 0 || (cavaliers == 1 && fous == 0);
    }

    private void AppliquerCases(Coup coup, TypePiece promotion)
    {
        int piece = cases[coup.Depart];
        cases[coup.Depart] = 0;
        cases[coup.Capture] = 0;
        cases[coup.Arrivee] = coup.Promotion ? Math.Sign(piece) * (int)promotion : piece;

        if (coup.TourDepart >= 0)
        {
            cases[coup.TourArrivee] = cases[coup.TourDepart];
            cases[coup.TourDepart] = 0;
        }
    }

    private bool PreparerRoque(ref Coup coup)
    {
        int depart = coup.Depart;
        int sens = Math.Sign(coup.Arrivee - depart);
        int coin = depart / 8 * 8 + (sens == 1 ? 7 : 0);
        if (depart != (Tour == 1 ? 4 : 60) || casesModifiees[depart] ||
            casesModifiees[coin] || cases[coin] != Tour * (int)TypePiece.Tour ||
            EstEnEchec(Tour))
            return false;

        for (int index = depart + sens; index != coin; index += sens)
        {
            if (cases[index] != 0)
                return false;
        }

        // Le roi doit aussi pouvoir passer sur la première case sans être attaqué.
        int passage = depart + sens;
        cases[passage] = cases[depart];
        cases[depart] = 0;
        bool passageSur = !EstEnEchec(Tour);
        cases[depart] = cases[passage];
        cases[passage] = 0;

        coup.TourDepart = coin;
        coup.TourArrivee = passage;
        return passageSur;
    }

    public bool EstEnEchec(int couleur)
    {
        int roi = Array.IndexOf(cases, couleur * (int)TypePiece.Roi);
        if (roi < 0)
            return true;

        for (int index = 0; index < 64; index++)
        {
            if (Math.Sign(cases[index]) == -couleur && Attaque(index, roi))
                return true;
        }

        return false;
    }

    public bool AUnCoupLegal()
    {
        for (int depart = 0; depart < 64; depart++)
        {
            if (Math.Sign(cases[depart]) != Tour)
                continue;

            for (int arrivee = 0; arrivee < 64; arrivee++)
            {
                if (Essayer(depart, arrivee, out _))
                    return true;
            }
        }

        return false;
    }

    private bool Attaque(int depart, int arrivee)
    {
        int dx = arrivee % 8 - depart % 8;
        int dy = arrivee / 8 - depart / 8;
        int x = Math.Abs(dx);
        int y = Math.Abs(dy);
        bool diagonale = x == y && x != 0;
        bool droite = (x == 0) != (y == 0);
        TypePiece type = (TypePiece)Math.Abs(cases[depart]);

        // Les attaques sont géométriques. Un pion menace ses diagonales,
        // y compris si elles sont vides, et ne menace jamais tout droit.
        switch (type)
        {
            case TypePiece.Pion: return x == 1 && dy == Math.Sign(cases[depart]);
            case TypePiece.Cavalier: return x * y == 2;
            case TypePiece.Roi: return Math.Max(x, y) == 1;
            case TypePiece.Fou: return diagonale && CheminLibre(depart, arrivee, dx, dy);
            case TypePiece.Tour: return droite && CheminLibre(depart, arrivee, dx, dy);
            case TypePiece.Dame: return (diagonale || droite) && CheminLibre(depart, arrivee, dx, dy);
            default: return false;
        }
    }

    private bool CheminLibre(int depart, int arrivee, int dx, int dy)
    {
        int pas = Math.Sign(dx) + 8 * Math.Sign(dy);
        // Une tour, un fou ou une dame ne peut pas traverser une pièce.
        for (int index = depart + pas; index != arrivee; index += pas)
        {
            if (cases[index] != 0)
                return false;
        }

        return true;
    }
}
