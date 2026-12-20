using System;


[Serializable]
public enum BooleanOperation
{
    Union,        // Affiche un cube s'il appartient à au moins une sphère
    Intersection, // Affiche un cube s'il appartient à toutes les sphères
    Difference    // (Bonus) Sphère 0 privée des suivantes
}


[Serializable]
public struct Vec3
{
    public float x;
    public float y;
    public float z;

    public Vec3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static Vec3 operator +(Vec3 a, Vec3 b) => new Vec3(a.x + b.x, a.y + b.y, a.z + b.z);
    public static Vec3 operator -(Vec3 a, Vec3 b) => new Vec3(a.x - b.x, a.y - b.y, a.z - b.z);
    public static Vec3 operator *(Vec3 a, float s) => new Vec3(a.x * s, a.y * s, a.z * s);
    public static Vec3 operator /(Vec3 a, float s) => new Vec3(a.x / s, a.y / s, a.z / s);

    // Distance au carré (évite la racine carrée pour tester l'appartenance à la sphère)
    public float SqrMagnitude() => x * x + y * y + z * z;
}

// Représentation d'une sphère analytique
[Serializable]
public struct SphereData
{
    public Vec3 center;
    public float radius;

    public SphereData(Vec3 center, float radius)
    {
        this.center = center;
        this.radius = radius;
    }

    // Fonction implicite : <= 0 à l'intérieur, > 0 à l'extérieur
    public float Evaluate(Vec3 p)
    {
        Vec3 diff = p - center;
        return diff.SqrMagnitude() - (radius * radius);
    }

    public bool Contains(Vec3 p)
    {
        return Evaluate(p) <= 0f;
    }
}

// Grille 3D régulière pour l'énumération spatiale
[Serializable]
public class VoxelGrid
{
    public Vec3 minBound;       // Coin inférieur de la boîte englobante
    public Vec3 maxBound;       // Coin supérieur de la boîte englobante
    public int resX, resY, resZ; // Nombre de subdivisions sur chaque axe
    public float voxelSize;     // Taille d'un côté de cube
    public bool[,,] cells;      // Grille 3D : true = présence de matière, false = vide

    public VoxelGrid(Vec3 min, Vec3 max, int maxSubdivisions)
    {
        this.minBound = min;
        this.maxBound = max;

        float sizeX = max.x - min.x;
        float sizeY = max.y - min.y;
        float sizeZ = max.z - min.z;

        // On prend la plus grande arête de la boîte pour fixer la taille d'un cube
        float maxDimension = Math.Max(sizeX, Math.Max(sizeY, sizeZ));
        this.voxelSize = maxDimension / maxSubdivisions;

        // Nombre de cubes nécessaires sur chaque axe (au moins 1)
        this.resX = Math.Max(1, (int)Math.Ceiling(sizeX / voxelSize));
        this.resY = Math.Max(1, (int)Math.Ceiling(sizeY / voxelSize));
        this.resZ = Math.Max(1, (int)Math.Ceiling(sizeZ / voxelSize));

        // Ajustement de maxBound pour coller exactement au nombre entier de voxels
        this.maxBound = new Vec3(
            minBound.x + resX * voxelSize,
            minBound.y + resY * voxelSize,
            minBound.z + resZ * voxelSize
        );

        this.cells = new bool[resX, resY, resZ];
    }

    // Calcule les coordonnées du centre du voxel (i, j, k)
    public Vec3 GetVoxelCenter(int i, int j, int k)
    {
        return new Vec3(
            minBound.x + (i + 0.5f) * voxelSize,
            minBound.y + (j + 0.5f) * voxelSize,
            minBound.z + (k + 0.5f) * voxelSize
        );
    }
}
