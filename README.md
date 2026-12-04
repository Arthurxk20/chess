RAPPORT DE DEVELOPPEMENT — JEU D’ECHECS 2D

1. Jeu choisi

J’ai choisi de développer un jeu d’échecs en 2d. Le jeu se joue à deux sur le même appareil, chacun son tour. Le joueur sélectionne une pièce en cliquant sur sa case, puis clique sur la case où il veut la déplacer. Le plateau peut être vu du côté des blancs ou du côté des noirs.

J’ai choisi les échecs parce que ce jeu est connu, mais ses règles demandent une vraie logique de programmation. Il faut représenter les cases, les pièces, leurs couleurs, les déplacements autorisés, les captures et la sécurité des rois. Cela me permet de travailler à la fois sur l’affichage et sur le fonctionnement interne d’un jeu.

2. Langage de développement

Le langage utilisé est C#. J’ai utilisé C# parce que c’est le langage de script couramment utilisé avec Unity. Il permet de créer des scripts pour détecter les clics, déplacer les objets de la scène et appliquer les règles du jeu.

Le code est organisé en scripts. Par exemple, BoardManager gère le plateau, les clics, la sélection et le déplacement des pièces. PieceEchecs conserve le type et la couleur d’une pièce. ReglesEchecs vérifie les règles et l’état logique de la partie. Le script Pion contient les règles de déplacement du pion.

3. Plateforme utilisée

J’ai développé le jeu avec Unity. J’ai choisi cette plateforme car elle permet de créer une scène 2D, d’y placer un plateau et des pièces représentées par des images, puis de relier ces éléments à des scripts C#.

Dans Unity, chaque élément placé dans la scène est un GameObject. Une pièce possède notamment un SpriteRenderer pour afficher son dessin. Le plateau est délimité par un BoxCollider2D. Le code divise cette zone en huit colonnes et huit rangées pour retrouver la case cliquée. L’Inspector permet de régler des valeurs et d’assigner des références sans les écrire directement dans le code.

GitHub et GitHub Desktop servent à conserver le code et son historique. J’ai travaillé sur la branche dev afin de préparer et tester les changements avant de les intégrer à la version principale.

4. Fonctionnement du jeu

Le plateau comporte 64 cases. Le programme représente chaque case par un index de 0 à 63. Il convertit les coordonnées de la souris en coordonnées Unity, puis calcule la colonne et la rangée de la case cliquée. La division entière par 8 donne la rangée et le reste de la division par 8 donne la colonne.

La méthode PositionCase effectue le calcul inverse. À partir du numéro d’une case, elle trouve le centre de cette case et renvoie sa position dans la scène. Le jeu peut ainsi placer ou déplacer une pièce au centre d’une case.

Le jeu distingue la couleur d’une pièce du joueur dont c’est le tour. Les blancs commencent. Après un coup légal, le tour passe aux noirs, puis revient aux blancs. Dans la vue noire, les index sont inversés pour conserver la même représentation logique des échecs.

Le moteur vérifie les déplacements des pièces, les captures, le roque, la prise en passant et la promotion du pion. Il vérifie aussi si un coup laisse le roi en échec, et détecte l’échec et mat et le pat. La sélection se fait à l’échelle de la case : il suffit de cliquer dans la case occupée, même si le clic ne touche pas le dessin de la pièce.

5. Etapes du développement

1) J’ai commencé par étudier la taille du plateau et la façon de convertir un clic en numéro de case.
2) J’ai travaillé sur l’affichage des coordonnées et sur la différence entre les vues blanche et noire.
3) J’ai étudié le placement et le redimensionnement des sprites sur le plateau.
4) J’ai ajouté des informations de couleur et de type aux pièces pour que le programme puisse les reconnaître.
5) J’ai relié les clics à la sélection d’une pièce et à la destination demandée.
6) J’ai commencé par analyser les déplacements du pion : avancer, avancer de deux cases depuis sa rangée de départ et capturer en diagonale.
7) J’ai ensuite regroupé l’occupation des cases et les règles des pièces afin de vérifier les coups et la sécurité du roi.
8) J’ai préparé l’affichage du plateau et des pièces, les prises spéciales, la promotion et les fins de partie.
9) J’ai conservé les changements sur la branche dev de GitHub pour pouvoir les récupérer dans GitHub Desktop et les examiner avant une publication stable.

6. Difficultés et éléments appris

Une difficulté importante a été de comprendre comment un numéro de 0 à 63 correspond à une colonne et une rangée. J’ai appris à utiliser / 8 pour la rangée et % 8 pour la colonne. Par exemple, l’index 25 correspond à la colonne B et à la rangée 4 si A1 vaut 0.

J’ai aussi dû distinguer le dessin d’une pièce, sa case et les informations que le programme conserve sur elle. Le sprite est l’image visible. Le tableau du plateau mémorise quelle pièce occupe chaque case. Le clic est détecté sur la zone du plateau et converti en case.

Les règles de déplacement ont demandé de traiter séparément les déplacements tout droit et les captures en diagonale. Il a aussi fallu tenir compte des pièces qui bloquent un trajet, des couleurs et des coups qui exposent le roi. La vue noire rendait les calculs plus difficiles, car l’affichage est retourné alors que les règles doivent rester cohérentes.

Au début, la partie des règles a été écrite avec de nombreux paramètres, comme la case de départ, la case d’arrivée, le sens du pion et l’occupation des cases. J’ai appris qu’une méthode peut recevoir ces informations, les comparer, puis renvoyer true si le coup est permis ou false s’il est refusé. J’ai également appris à distinguer une affectation avec = d’une comparaison avec ==.

7. Ce qui m’a paru plus simple

Une fois le calcul des cases compris, placer une pièce au centre d’une case était plus facile : le programme reprend la rangée et la colonne pour calculer sa position. Les commentaires et les exemples numériques m’ont aidé à comprendre ce que font / 8, % 8, return, true, false et les conditions avec &&.

La séparation du code en plusieurs scripts aide aussi à retrouver le rôle de chaque partie : BoardManager s’occupe des clics et de la scène, tandis que ReglesEchecs s’occupe du plateau logique et des règles.

8. Aides et outils utilisés

Je me suis aidé de ChatGPT pour relire les scripts, comprendre les notions de C#, examiner des erreurs et raisonner sur les déplacements avec des exemples. J’ai demandé des commentaires simples dans le code pour pouvoir le relire et le comprendre plus tard. J’ai utilisé Unity pour construire et régler les scènes, son Inspector pour les composants et les références, ainsi que GitHub et GitHub Desktop pour suivre les versions du code.

Les explications et les corrections m’ont servi d’aide, mais j’ai cherché à comprendre le rôle des lignes plutôt que de seulement les copier. Les échanges sur des exemples comme E2 vers E4 m’ont permis de suivre les valeurs étape par étape.

9. Etat du projet

Les scripts de logique et les changements associés sont enregistrés sur la branche dev du dépôt GitHub chess. Le moteur de règles a été vérifié avec des tests automatisés de positions et de coups. Le montage complet dans les scènes Unity et un essai du jeu dans le mode Play a été vérifier sur le projet Unity local.

Le jeu prévu ici est un 1 contre 1 local, sur le même appareil.
