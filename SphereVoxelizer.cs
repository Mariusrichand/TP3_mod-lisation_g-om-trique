using System;
using System.Collections.Generic;
using UnityEngine;

public class SphereVoxelizer : MonoBehaviour
{
    //pour régler facilement les sphères dans l'inspector
    [Serializable]
    public struct SphereInput
    {
        public Vector3 center;
        public float radius;
    }

    [Header("Opérateur booléen (CSG)")]
    public BooleanOperation operation = BooleanOperation.Intersection;


    [Header("Liste des sphères (2 au départ)")]
    public List<SphereInput> spheres = new List<SphereInput>()
    {
        new SphereInput { center = new Vector3(-0.7f, 0f, 0f), radius = 1.0f },
        new SphereInput { center = new Vector3(0.7f, 0.2f, 0f), radius = 0.8f }
    };

    [Header("Énumération spatiale")]
    [Tooltip("Nombre de subdivisions par axe (ex: 16 -> grille 16x16x16 = 4096 cubes max)")]
    [Range(2, 64)]
    public int subdivisions = 16;

    [Tooltip("Optionnel : matériau pour les voxels")]
    public Material voxelMaterial;

    private VoxelGrid grid;

    void Start()
    {
        GenerateVoxelSphere();
        RenderVoxels();
    }


    // Évalue la présence de matière en un point P selon l'opérateur booléen choisi.
    private bool EvaluateCSG(Vec3 p, List<SphereData> pureSpheres, BooleanOperation op)
    {
        switch (op)
        {
            case BooleanOperation.Union:
                // Le point doit appartenir à AU MOINS UNE sphère (min(f_m) <= 0)
                for (int s = 0; s < pureSpheres.Count; s++)
                {
                    if (pureSpheres[s].Contains(p))
                        return true;
                }
                return false;

            case BooleanOperation.Intersection:
                // Le point doit appartenir à TOUTES les sphères (max(f_m) <= 0)
                for (int s = 0; s < pureSpheres.Count; s++)
                {
                    if (!pureSpheres[s].Contains(p))
                        return false;
                }
                return true;

            case BooleanOperation.Difference:
                // Appartient à la 1ère sphère (index 0) ET à AUCUNE des suivantes
                if (!pureSpheres[0].Contains(p))
                    return false;
                for (int s = 1; s < pureSpheres.Count; s++)
                {
                    if (pureSpheres[s].Contains(p))
                        return false;
                }
                return true;

            default:
                return false;
        }
    }


    // Construit la boîte englobante et remplit la grille 3D de voxels.
    public void GenerateVoxelSphere()
    {

        if (spheres == null || spheres.Count == 0)
        {
            Debug.LogWarning("Aucune sphère définie dans la liste !");
            return;
        }

        // Conversion vers nos structures C# pures et calcul de la boîte englobante globale
        List<SphereData> pureSpheres = new List<SphereData>(spheres.Count);

        float minX = float.MaxValue, minY = float.MaxValue, minZ = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue, maxZ = float.MinValue;

        for (int s = 0; s < spheres.Count; s++)
        {
            Vec3 c = new Vec3(spheres[s].center.x, spheres[s].center.y, spheres[s].center.z);
            float r = spheres[s].radius;
            pureSpheres.Add(new SphereData(c, r));

            if (c.x - r < minX) minX = c.x - r;
            if (c.y - r < minY) minY = c.y - r;
            if (c.z - r < minZ) minZ = c.z - r;

            if (c.x + r > maxX) maxX = c.x + r;
            if (c.y + r > maxY) maxY = c.y + r;
            if (c.z + r > maxZ) maxZ = c.z + r;
        }

        Vec3 globalMin = new Vec3(minX, minY, minZ);
        Vec3 globalMax = new Vec3(maxX, maxY, maxZ);

        // Création de la grille englobante subdivisée en cubes réguliers
        grid = new VoxelGrid(globalMin, globalMax, subdivisions);

        int activeCount = 0;

        // Énumération spatiale sur toute la boîte globale
        for (int i = 0; i < grid.resX; i++)
        {
            for (int j = 0; j < grid.resY; j++)
            {
                for (int k = 0; k < grid.resZ; k++)
                {
                    Vec3 voxelCenter = grid.GetVoxelCenter(i, j, k);

                    bool hasMatter = EvaluateCSG(voxelCenter, pureSpheres, operation);
                    grid.cells[i, j, k] = hasMatter;

                    if (hasMatter) activeCount++;
                }
            }
        }

        int totalCells = grid.resX * grid.resY * grid.resZ;
        Debug.Log($"Grille ({grid.resX}x{grid.resY}x{grid.resZ}) : {activeCount} voxels pleins sur {totalCells}.");
    }


    // Affiche les voxels pleins dans la scène Unity.
    private void RenderVoxels()
    {
        // Nettoyage d'un éventuel rendu précédent
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        if (grid == null) return;


        for (int i = 0; i < grid.resX; i++)
        {
            for (int j = 0; j < grid.resY; j++)
            {
                for (int k = 0; k < grid.resZ; k++)
                {
                    if (grid.cells[i, j, k])
                    {
                        Vec3 pos = grid.GetVoxelCenter(i, j, k);

                        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        cube.transform.SetParent(this.transform);
                        cube.transform.localPosition = new Vector3(pos.x, pos.y, pos.z);
                        cube.transform.localScale = Vector3.one * grid.voxelSize;

                        Destroy(cube.GetComponent<Collider>());

                        if (voxelMaterial != null)
                        {
                            cube.GetComponent<Renderer>().material = voxelMaterial;
                        }
                    }
                }
            }
        }
    }
}
