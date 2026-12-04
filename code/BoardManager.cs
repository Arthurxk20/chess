using UnityEngine;
using UnityEngine.InputSystem;

public class BoardManager : MonoBehaviour
{
    public BoxCollider2D echiquier;
    [SerializeField] private bool creerPiecesAuDemarrage = true;

    // Dans l'Inspector, remplis les sprites dans l'ordre des champs.
    [System.Serializable]
    private class SpritesPieces
    {
        public Sprite pion, cavalier, fou, tour, dame, roi;

        public Sprite Pour(TypePiece type)
        {
            switch (type)
            {
                case TypePiece.Pion: return pion;
                case TypePiece.Cavalier: return cavalier;
                case TypePiece.Fou: return fou;
                case TypePiece.Tour: return tour;
                case TypePiece.Dame: return dame;
                case TypePiece.Roi: return roi;
                default: return null;
            }
        }
    }

    [SerializeField] private SpritesPieces spritesBlancs = new SpritesPieces();
    [SerializeField] private SpritesPieces spritesNoirs = new SpritesPieces();
    [SerializeField] private int ordreAffichagePieces = 10;
    [SerializeField] private bool afficherEtat = true;

    private readonly ReglesEchecs regles = new ReglesEchecs();
    private readonly PieceEchecs[] pieces = new PieceEchecs[64];
    private bool vueNoire;
    private bool initialisationValide = true;
    private int selection = -1;
    private bool promotionEnAttente;
    private ReglesEchecs.Coup coupEnAttente;
    private bool partieFinie;
    private string etat = "Aux blancs de jouer";
    private static readonly TypePiece[] ordrePieces =
    {
        TypePiece.Tour, TypePiece.Cavalier, TypePiece.Fou, TypePiece.Dame,
        TypePiece.Roi, TypePiece.Fou, TypePiece.Cavalier, TypePiece.Tour
    };
    private static readonly TypePiece[] choixPromotion =
    {
        TypePiece.Dame, TypePiece.Tour, TypePiece.Fou, TypePiece.Cavalier
    };

    private void Awake()
    {
        // Les convertisseurs de scène donnent l'orientation du plateau.
        bool aBlanc = GetComponent<NumeroPieceBlanche>() != null;
        vueNoire = GetComponent<NumeroPieceNoir>() != null;
        if (aBlanc == vueNoire || echiquier == null)
        {
            Debug.LogError("Assigne le BoxCollider2D et ajoute un seul convertisseur blanc ou noir.", this);
            initialisationValide = false;
        }
    }

    private void Start()
    {
        if (!initialisationValide)
            return;

        // Les deux modes utilisent ces sprites, notamment lors d'une promotion.
        for (int type = 1; type <= 6; type++)
        {
            if (spritesBlancs.Pour((TypePiece)type) == null ||
                spritesNoirs.Pour((TypePiece)type) == null)
            {
                Debug.LogError("Il manque un sprite dans Sprites Blancs ou Sprites Noirs : " + (TypePiece)type, this);
                initialisationValide = false;
            }
        }

        if (!initialisationValide || !creerPiecesAuDemarrage)
            return;

        // La position de départ est toujours exprimée dans le repère A1 = 0.
        for (int colonne = 0; colonne < 8; colonne++)
        {
            CreerPiece(colonne, ordrePieces[colonne], true);
            CreerPiece(8 + colonne, TypePiece.Pion, true);
            CreerPiece(48 + colonne, TypePiece.Pion, false);
            CreerPiece(56 + colonne, ordrePieces[colonne], false);
        }
    }

    private void CreerPiece(int caseLogique, TypePiece type, bool estBlanc)
    {
        GameObject objet = new GameObject((estBlanc ? "Blanc " : "Noir ") + type);
        SpriteRenderer rendu = objet.AddComponent<SpriteRenderer>();
        rendu.sprite = SpritePour(type, estBlanc);
        rendu.sortingOrder = ordreAffichagePieces;
        Bounds limites = echiquier.bounds;
        Vector3 taille = rendu.sprite.bounds.size;
        float echelle = 0.85f * Mathf.Min(limites.size.x / (8 * taille.x),
                                          limites.size.y / (8 * taille.y));
        objet.transform.localScale = Vector3.one * echelle;
        objet.transform.position = PositionCase(ConvertirIndex(caseLogique));

        PieceEchecs piece = objet.AddComponent<PieceEchecs>();
        piece.estBlanc = estBlanc;
        piece.DefinirType(type);
        MemoriserPiece(caseLogique, piece);
    }

    // Le script de placement appelle cette méthode en mode manuel.
    // Son Case Depart est un index de scène, compté depuis le coin inférieur gauche.
    public void EnregistrerPiece(int numeroCase, PieceEchecs piece)
    {
        if (!initialisationValide || creerPiecesAuDemarrage)
            return;

        if (numeroCase < 0 || numeroCase >= 64 || piece == null ||
            piece.TypeActuel == TypePiece.Aucune)
        {
            Debug.LogError("Vérifie Case Depart et le type dans PieceEchecs.", this);
            initialisationValide = false;
            return;
        }

        int caseLogique = ConvertirIndex(numeroCase);
        if (pieces[caseLogique] != null)
        {
            Debug.LogError("Deux pièces sont enregistrées sur la case " + NomCase(caseLogique), piece);
            initialisationValide = false;
            return;
        }

        MemoriserPiece(caseLogique, piece);
    }

    private void MemoriserPiece(int index, PieceEchecs piece)
    {
        pieces[index] = piece;
        regles.Placer(index, piece.TypeActuel, piece.estBlanc);
    }

    // La même conversion marche dans les deux sens : 63 - (63 - index) = index.
    private int ConvertirIndex(int index) => vueNoire ? 63 - index : index;

    private static string NomCase(int index) =>
        ((char)('A' + index % 8)).ToString() + (index / 8 + 1);

    private Sprite SpritePour(TypePiece type, bool estBlanc) =>
        (estBlanc ? spritesBlancs : spritesNoirs).Pour(type);

    public Vector3 PositionCase(int numeroCase)
    {
        // Place le sprite au milieu de la case, d'où les deux ajouts de 0,5.
        Bounds limites = echiquier.bounds;
        float x = limites.min.x + (numeroCase % 8 + 0.5f) * limites.size.x / 8;
        float y = limites.min.y + (numeroCase / 8 + 0.5f) * limites.size.y / 8;
        return new Vector3(x, y, limites.center.z);
    }

    public int DetecterCase(Vector3 position)
    {
        Bounds limites = echiquier.bounds;
        int x = Mathf.FloorToInt((position.x - limites.min.x) / (limites.size.x / 8));
        int y = Mathf.FloorToInt((position.y - limites.min.y) / (limites.size.y / 8));
        if (x < 0 || x >= 8 || y < 0 || y >= 8)
            return -1;

        return y * 8 + x;
    }

    private void Update()
    {
        if (!initialisationValide || partieFinie || promotionEnAttente ||
            Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Camera cameraPrincipale = Camera.main;
        if (cameraPrincipale == null)
        {
            Debug.LogError("La caméra de la scène doit avoir le tag MainCamera.", this);
            return;
        }

        // Projette le clic sur le plan de l'échiquier, y compris si la caméra est inclinée.
        Vector2 souris = Mouse.current.position.ReadValue();
        if (afficherEtat && regles.NulleReclamable &&
            new Rect(8, 40, 170, 28).Contains(new Vector2(souris.x, Screen.height - souris.y)))
            return;
        Ray rayon = cameraPrincipale.ScreenPointToRay(new Vector3(souris.x, souris.y, 0));
        Plane plan = new Plane(Vector3.forward, echiquier.bounds.center);
        if (!plan.Raycast(rayon, out float distance))
            return;

        int caseEcran = DetecterCase(rayon.GetPoint(distance));
        if (caseEcran >= 0)
            TraiterClic(ConvertirIndex(caseEcran));
    }

    private void TraiterClic(int index)
    {
        int piece = regles.PieceSur(index);
        if (System.Math.Sign(piece) == regles.Tour)
        {
            // Le clic vise toute la case. Un second clic sur la même case désélectionne.
            selection = selection == index ? -1 : index;
            etat = EtatTour();
            if (selection >= 0)
                etat += " · " + NomCase(selection) + " sélectionnée";
            return;
        }

        if (selection < 0)
            return;

        if (!regles.Essayer(selection, index, out ReglesEchecs.Coup coup))
        {
            etat = "Coup interdit · " + NomCase(selection) + " → " + NomCase(index);
            return;
        }

        if (coup.Promotion)
        {
            // On attend le choix avant de jouer le coup et de changer de tour.
            coupEnAttente = coup;
            promotionEnAttente = true;
            etat = "Choisis la promotion";
            return;
        }

        Appliquer(coup, TypePiece.Aucune);
    }

    private void Appliquer(ReglesEchecs.Coup coup, TypePiece promotion)
    {
        // La règle indique quelle case vider, même pour la prise en passant.
        PieceEchecs capture = pieces[coup.Capture];
        if (capture != null)
            Destroy(capture.gameObject);
        pieces[coup.Capture] = null;

        DeplacerObjet(coup.Depart, coup.Arrivee);
        if (coup.TourDepart >= 0)
            DeplacerObjet(coup.TourDepart, coup.TourArrivee);

        if (coup.Promotion)
        {
            PieceEchecs piece = pieces[coup.Arrivee];
            piece.DefinirType(promotion);
            SpriteRenderer rendu = piece.GetComponent<SpriteRenderer>();
            if (rendu != null)
                rendu.sprite = SpritePour(promotion, piece.estBlanc);
        }

        regles.Jouer(coup, promotion);
        selection = -1;
        promotionEnAttente = false;
        partieFinie = !regles.AUnCoupLegal();
        if (partieFinie)
        {
            etat = regles.EstEnEchec(regles.Tour)
                ? "Échec et mat · " + (regles.Tour == 1 ? "les noirs gagnent" : "les blancs gagnent")
                : "Partie nulle · pat";
        }
        else if (regles.NulleAutomatique)
        {
            partieFinie = true;
            etat = "Partie nulle";
        }
        else
        {
            etat = EtatTour();
        }

        Debug.Log(etat, this);
    }

    private string EtatTour()
    {
        string message = regles.Tour == 1 ? "Aux blancs de jouer" : "Aux noirs de jouer";
        return regles.EstEnEchec(regles.Tour) ? message + " · échec" : message;
    }

    private void DeplacerObjet(int depart, int arrivee)
    {
        PieceEchecs piece = pieces[depart];
        pieces[depart] = null;
        pieces[arrivee] = piece;
        piece.transform.position = PositionCase(ConvertirIndex(arrivee));
    }

    private void OnGUI()
    {
        // Les boutons de promotion restent accessibles même si le bandeau est masqué.
        if (afficherEtat || promotionEnAttente)
            GUI.Box(new Rect(8, 8, 340, 26), etat);

        if (afficherEtat && !partieFinie && !promotionEnAttente && regles.NulleReclamable &&
            GUI.Button(new Rect(8, 40, 170, 28), "Réclamer la nulle"))
        {
            partieFinie = true;
            etat = "Partie nulle réclamée";
        }

        if (!promotionEnAttente)
            return;

        for (int i = 0; i < choixPromotion.Length; i++)
        {
            TypePiece type = choixPromotion[i];
            if (GUI.Button(new Rect(8 + i * 85, 40, 82, 28), type.ToString()))
            {
                Appliquer(coupEnAttente, type);
                break;
            }
        }
    }
}
