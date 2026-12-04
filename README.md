# chess
jeu d'échec en 2D via le moteur de jeux de unity

## Installer une partie dans Unity

Le dépôt fournit les scripts et les sprites. Applique les étapes dans chacune
de tes scènes de jeu, côté blancs et côté noirs.

1. Importe les dossiers `code` et `Pieces_Solo` avec leurs fichiers `.meta`.
   Si tu avais déjà copié les scripts, mets à jour les fichiers à leur emplacement
   actuel pour garder une seule classe `BoardManager`, `Pion` et `PieceEchecs`.
2. Sur l'objet de l'échiquier, ajoute un `BoxCollider2D` ajusté à la grille de
   8 × 8 et un `BoardManager`. Glisse le Collider dans le champ **Echiquier**.
   La grille doit être alignée sur les axes X et Y du monde Unity.
3. Ajoute **NumeroPieceBlanche** pour la vue blanche ou **NumeroPieceNoir**
   pour la vue noire, sur le même objet que `BoardManager`.
   La case en bas à gauche vaut A1 dans la vue blanche et H8 dans la vue noire.
4. Assigne les six sprites `W_...` dans **Sprites Blancs** et les six
   `B_...` dans **Sprites Noirs**. Chaque champ est nommé d'après la pièce.
5. Pour laisser le jeu poser les 32 pièces, garde **Creer Pieces Au Demarrage**
   coché et désactive les anciennes pièces déjà posées dans la scène.
   La caméra doit avoir le tag **MainCamera** et le projet doit utiliser
   l'Input System, comme le faisait déjà `BoardManager`.
6. Lance la scène. Les blancs commencent, même dans la vue noire. Clique
   n'importe où sur une case occupée par une pièce à toi, puis sur sa destination.
   Le bandeau affiche la sélection, les coups refusés et l'état de la partie.

**Si tu veux garder les pièces déjà posées dans Unity**, décoche
**Creer Pieces Au Demarrage**. Sur chaque pièce, garde `plateauscript`
et ajoute `PieceEchecs`. Renseigne **Bm**, **Echiquier** et **Case Depart**
dans `plateauscript`. Dans `PieceEchecs`, coche **Est Blanc** pour les
pièces blanches et choisis le **Type**. La case **Est Pion** est encore lue
pour les pions configurés avec l'ancienne version. **Case Depart** est
l'index visuel de la scène, de 0 en bas à gauche à 63 en haut à droite.
Les 12 sprites restent nécessaires pour le choix de promotion.

## Suivre le code

- `BoardManager.Update` convertit le clic en case et transmet son index logique.
- `TraiterClic` sélectionne une pièce du camp qui joue, puis appelle
  `ReglesEchecs.Essayer` au clic de destination.
- `Essayer` vérifie le mouvement, simule le coup dans le tableau et annule
  la simulation après avoir vérifié que le roi reste en sécurité.
- `Appliquer` déplace les sprites et confirme le coup dans les règles.
- `Pion.PeutJouer` vérifie l'avance et la capture normale des pions.
  `ReglesEchecs` gère aussi la prise en passant, le roque, la promotion,
  l'échec, le mat et le pat.

Les joueurs jouent à tour de rôle sur la même scène. Le jeu détecte les cas
usuels de matériel insuffisant, la quintuple répétition et la règle des
75 coups. Le bandeau permet aussi de réclamer la nulle après une troisième
occurrence ou 50 coups de chaque camp sans prise ni mouvement de pion.
La réclamation en annonçant un coup à l'avance et les positions mortes
exceptionnelles ne sont pas couvertes.
