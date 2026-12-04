NULL

------------

Unity vers : UNITY 6.3 LTS (6000.3.18f1)

------------
EMAIL : thomas.leblays@ensam.eu
------------

LE BUILD SE TROUVE DANS "Null\Build", IL EXISTE UNE VERSION .ZIP AINSI QU'UNE VERSION DEJA DECOMPRESSEE
POUR LANCER LE JEU IL FAUT OUVRIR "TP S2.EXE"

------------

Commandes : 
	Déplacement : ZQSD
	Intéraction : E

Objectif : 
	Échappez aux gardes et enfuyez vous par le pont.


-----------

Listes des fonctionnalités réalisées ; 
	- Déplacement du joueur
	- NAVMESH
	- Déplacement du garde avec points sur NAVMESH
	- Détection du garde avec zone de détection GIZMO
	- STATE MACHINE du garde, comprenant la Patrouille, la Chasse, la recherche et le shooting, le shooting (celui-ci signifie que le garde a touché le joueur et donc fait automatiquement perdre la partie)
	- GAME MANAGER, comprenant le START, LOSE et WIN. (Le lose reload automatiquement la scène et renvoie au menu start)
	- USER INTERFACE, le jeu contient des interfaces utilisateur de Start et Win plutôt minimalistes
	- SYSTEME D'INTERACTION, le jeu contient un système d'interaction, permettant au joueur d'interagir avec son environnement (ici ouvrir une porte ou récupérer une clé)
	- SYSTÈME DE PORTE VERROUILLÉE, le jeu contient une porte verrouillée, uniquement ouvrable si on récupère la clé. Ce système est indépendant de la clé, dans les propriétés on peut choisir n'importe quelle GAMEOBJECT comme clé
	- SYSTEME D'INVENTAIRE, le joueur a son propre inventaire, une liste des GAMEOBJECT que le joueur a pu récupérer  
	- SYSTÈME DE CAMÉRA DYNAMIQUE, le jeu contient plusieurs caméras et switch de caméra en fonction des zones entrées par le joueur, cela met automatiquement à jour les touches du joueur
	
Listes des fonctionnalités non réalisées ;
	- La plupart des bonus ne sont pas réalisés.
