# Dernière lumière

Prototype de jeu 3D fait avec Unity pour la version finale « Dernière lumière »

Auteur : Zack Landry

Jeu en ligne : https://zacklandry.github.io/Landry_Zack_Lumiere/

Contrainte technique surprise : No.22, Balise lumineuse

## Concept

Une panne a plongé une forêt dans le noir. Le joueur, avec une lampe de poche à batterie limitée, suit les lanternes qui se rallument une à une jusqu'à le générateur d'une cabane. Pendant le jeu, un zombie apparaît derrière lui et le poursuit. S'il l'attrape, la partie recommence. Quand la génératrice est atteinte, la lumière revient et l'écran de fin s'affiche, le zombie meurt.

## Contrôles

WASD : bouger

Maj : courir

Clic gauche : allumer ou éteindre la lampe torche

## Contrainte technique

Le joueur est guidée uniquement par la lumière, sans flèches ni marqueurs à l'écran. Une seule balise brille à la fois. Quand le joueur entre dans sa zone, elle s'éteint et la suivante s'allume.

## Changements depuis la version d'avant

- Ajout du menu principal et de l'écran de fin, avec des boutons qui s'affiche pour jouer, rejouer et revenir au menu.
- Ajout d'un zombie créée pendant la partie, avec Instantiate, qui poursuit le joueur avec un NavMesh.
- Ajout d'un état de mort : quand le zombie touche le joueur, les controles figent et la partie recommence.
- Remplacement des arbres, des roches et des caisses par des modèles Kenney.
- Ajout des sons du zombie.
- Publication du jeu sur GitHub.

## Sources

### Modèles 3D

- Nature Kit par Kenney (arbres et roches), https://kenney.nl/assets/nature-kit, licence Creative Commons 0
- Survival Kit par Kenney (caisses), https://kenney.nl/assets/survival-kit, licence Creative Commons 0

### Personnages et animations

- Personnages « Mannequin » (joueur) et « Romero » (zombie), Adobe Mixamo, https://www.mixamo.com
- Animations « Sad Idle », « Sad Walk » et « Run Forward » (joueur) et une animation de marche de zombie, Adobe Mixamo, https://www.mixamo.com

### Sons

- « amb_forest_night.wav » par Dokuta_Gerovv, FreeSound, https://freesound.org/s/662095/, licence Creative Commons 0
- « Horror music #9.wav » par ZHRØ, FreeSound, https://freesound.org/people/ZHRØ/sounds/692012/, licence Creative Commons Attribution 4.0
- « Zombie breathing » par Diramus, FreeSound, https://freesound.org/people/Diramus/sounds/426409/, licence Creative Commons 0
- Sons de pile, de balise, de générateur, de lampe et de vent ont été écrit dans les scripts au lieu de direct Unity.

### Autres

- Terrain, cabane et lanternes faits dans Unity avec le Terrain et des formes simples.
- Les textures du sol ont été écrit dans les scripts au lieu de direct Unity.
- L'image de fond du menu est un screenshot du jeu.
