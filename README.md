# TP3_modélisation_géométrique

Ce dépôt contient les scripts C# réalisés dans le cadre du TP sur la modélisation volumique sous Unity. L'objectif est de représenter une ou plusieurs sphères en voxels via la méthode d'énumération spatiale et de gérer leurs interactions avec des opérateurs booléens (CSG), en utilisant des structures de données personnalisées (sans passer par les fonctions géométriques natives d'Unity).

## Contenu du dépôt :
- `VoxelStructures.cs` : Définit nos propres structures de données (`Vec3`, `SphereData`, `VoxelGrid`, `BooleanOperation`) ainsi que l'évaluation de la fonction implicite de la sphère et le calcul des coordonnées des voxels.
- `SphereVoxelizer.cs` : Script Unity principal qui gère tout le pipeline :
  - Gestion d'une liste dynamique de sphères (2 par défaut).
  - Calcul de la boîte englobante globale autour de toutes les sphères.
  - Subdivision régulière de la boîte en voxels cubiques selon la résolution choisie (`subdivisions`).
  - Évaluation des opérateurs booléens CSG en chaque voxel (`EvaluateCSG`) : `Union`, `Intersection` et `Difference`.
  - Génération et affichage des cubes pleins dans la scène Unity (`RenderVoxels`).

## Comment l'utiliser dans Unity
1. Créer un projet Unity (3D).
2. Importer les fichiers : Placer `VoxelStructures.cs` et `SphereVoxelizer.cs` dans le dossier `Assets/` (ou `Assets/Scripts/`).
3. Configurer la scène : Créer un objet vide (`Create Empty`) dans la hiérarchie et le placer en `(0, 0, 0)`. Glisser le script `SphereVoxelizer.cs` sur cet objet vide.
4. Configurer et lancer : Dans l'Inspector du script `SphereVoxelizer`, choisir l'opérateur booléen (`Operation`), ajuster les sphères (`Spheres`), le nombre de subdivisions (`Subdivisions`) et assigner optionnellement un matériau (`Voxel Material`).
