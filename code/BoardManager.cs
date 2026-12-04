using UnityEngine;
using UnityEngine.InputSystem;

public class BoardManager : MonoBehaviour
{
    // Le Collider délimite la zone jouable dans la scène.
    public BoxCollider2D echiquier;

    private NumeroPieceBlanche convertisseurBlanc;
    private NumeroPieceNoir convertisseurNoir;

    // Chaque index correspond à une case. Une case vide contient null.
    private readonly PieceEchecs[] plateau = new PieceEchecs[64];

    // On garde cette valeur entre les deux clics.
    // -1 signifie qu'aucun pion n'est sélectionné.
    private int casePionSelectionne = -1;

    private void Awake()
    {
        // Récupère le convertisseur installé sur le GameObject de BoardManager.
        convertisseurBlanc = GetComponent<NumeroPieceBlanche>();
        convertisseurNoir = GetComponent<NumeroPieceNoir>();
    }

    public void EnregistrerPiece(int numeroCase, PieceEchecs piece)
    {
        // Le script de placement appelle cette méthode au démarrage.
        plateau[numeroCase] = piece;
    }

    public Vector3 PositionCase(int numeroCase)
    {
        Bounds limites = echiquier.bounds;
        float largeurCase = limites.size.x / 8;
        float hauteurCase = limites.size.y / 8;

        // Le reste donne la colonne et la division entière donne la rangée.
        int colonne = numeroCase % 8;
        int rangee = numeroCase / 8;

        // On ajoute une demi-case pour placer la pièce au centre.
        float x = limites.min.x + (colonne + 0.5f) * largeurCase;
        float y = limites.min.y + (rangee + 0.5f) * hauteurCase;

        return new Vector3(x, y, limites.center.z);
    }

    private void Update()
    {
        // On traite uniquement l'image où le joueur appuie sur le bouton gauche.
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        // La caméra convertit les pixels de la souris en position dans la scène.
        Vector2 souris = Mouse.current.position.ReadValue();
        Camera cameraPrincipale = Camera.main;
        float distance = echiquier.bounds.center.z - cameraPrincipale.transform.position.z;
        Vector3 position = cameraPrincipale.ScreenToWorldPoint(
            new Vector3(souris.x, souris.y, distance));

        int numeroCase = DetecterCase(position);
        if (numeroCase < 0)
        {
            return;
        }

        string nomCase;
        if (convertisseurBlanc != null)
        {
            nomCase = convertisseurBlanc.ConvertirCase(numeroCase);
        }
        else if (convertisseurNoir != null)
        {
            nomCase = convertisseurNoir.ConvertirCase(numeroCase);
        }
        else
        {
            Debug.LogError(
                "Ajoute NumeroPieceBlanche ou NumeroPieceNoir au même objet que BoardManager.");
            return;
        }

        Debug.Log("Case cliquée : " + nomCase);
        JouerClicPion(numeroCase);
    }

    public int DetecterCase(Vector3 position)
    {
        Bounds limites = echiquier.bounds;
        float largeurCase = limites.size.x / 8;
        float hauteurCase = limites.size.y / 8;

        // On compte les cases depuis le coin inférieur gauche du plateau.
        int colonne = Mathf.FloorToInt((position.x - limites.min.x) / largeurCase);
        int rangee = Mathf.FloorToInt((position.y - limites.min.y) / hauteurCase);

        if (colonne < 0 || colonne >= 8 || rangee < 0 || rangee >= 8)
        {
            return -1;
        }

        return rangee * 8 + colonne;
    }

    private void JouerClicPion(int caseCliquee)
    {
        PieceEchecs pieceCliquee = plateau[caseCliquee];

        // Premier clic : on retient la case si elle contient un pion.
        if (casePionSelectionne == -1)
        {
            if (pieceCliquee != null && pieceCliquee.estPion)
            {
                casePionSelectionne = caseCliquee;
                Debug.Log("Pion sélectionné.");
            }

            return;
        }

        // Reclique sur le même pion pour annuler la sélection.
        if (caseCliquee == casePionSelectionne)
        {
            casePionSelectionne = -1;
            return;
        }

        PieceEchecs pion = plateau[casePionSelectionne];

        // Dans le repère logique A1 = 0, les blancs avancent de +1 rangée.
        // Les noirs avancent de -1 rangée.
        int sens = -1;
        if (pion.estBlanc)
        {
            sens = 1;
        }

        int departLogique = casePionSelectionne;
        int arriveeLogique = caseCliquee;
        int sensEcran = sens;

        // La vue noire inverse les index. On les remet dans le repère A1 = 0
        // pour vérifier la règle du pion, puis on garde les index écran pour le déplacer.
        if (convertisseurBlanc == null && convertisseurNoir != null)
        {
            departLogique = 63 - departLogique;
            arriveeLogique = 63 - arriveeLogique;
            sensEcran = -sens;
        }

        // Une rangée représente 8 index. On vérifie les limites avant de lire la case.
        int caseDevant = casePionSelectionne + 8 * sensEcran;
        bool caseIntermediaireVide =
            caseDevant >= 0 && caseDevant < 64 && plateau[caseDevant] == null;

        bool arriveeVide = pieceCliquee == null;
        bool arriveeEnnemie =
            pieceCliquee != null && pieceCliquee.estBlanc != pion.estBlanc;

        // PeutJouer reçoit les infos du coup et renvoie true ou false.
        bool coupAutorise = Pion.PeutJouer(
            departLogique, arriveeLogique, sens,
            arriveeVide, arriveeEnnemie, caseIntermediaireVide);

        if (!coupAutorise)
        {
            Debug.Log("Ce déplacement du pion est interdit.");
            return;
        }

        // Si le coup est une capture, on retire la pièce adverse.
        if (pieceCliquee != null)
        {
            Destroy(pieceCliquee.gameObject);
        }

        // On met à jour le tableau et on déplace le pion dans la scène.
        plateau[casePionSelectionne] = null;
        plateau[caseCliquee] = pion;
        pion.transform.position = PositionCase(caseCliquee);
        casePionSelectionne = -1;
    }
}