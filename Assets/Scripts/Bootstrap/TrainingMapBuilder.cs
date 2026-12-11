using UnityEngine;

namespace UltimaQueda.Bootstrap
{
    /// <summary>
    /// Builds a lightweight training-map blockout at runtime.
    /// Replace these placeholder meshes with authored environment prefabs later.
    /// </summary>
    public static class TrainingMapBuilder
    {
        private static Material groundMat;
        private static Material pathMat;
        private static Material trunkMat;
        private static Material foliageMat;
        private static Material rockMat;
        private static Material wallMat;
        private static Material roofMat;

        public static void Build()
        {
            groundMat = MakeMaterial("Ground", new Color(0.22f, 0.29f, 0.20f));
            pathMat = MakeMaterial("Dirt", new Color(0.34f, 0.29f, 0.21f));
            trunkMat = MakeMaterial("Bark", new Color(0.20f, 0.13f, 0.08f));
            foliageMat = MakeMaterial("Pine", new Color(0.12f, 0.23f, 0.15f));
            rockMat = MakeMaterial("Stone", new Color(0.31f, 0.33f, 0.31f));
            wallMat = MakeMaterial("Concrete", new Color(0.39f, 0.40f, 0.36f));
            roofMat = MakeMaterial("Roof", new Color(0.19f, 0.21f, 0.20f));

            CreatePrimitive(PrimitiveType.Plane, "Terrain_Base",
                new Vector3(0f, -0.12f, 0f), new Vector3(16f, 1f, 16f), groundMat);

            CreatePrimitive(PrimitiveType.Cube, "Dirt_Track",
                new Vector3(0f, -0.045f, 0f), new Vector3(5f, 0.08f, 115f), pathMat);

            CreateTrainingStructures();
            CreateTreeLine();
            CreateRockGroups();
            CreateBoundaryHills();
            CreateLighting();
        }

        private static void CreateTrainingStructures()
        {
            CreateBuilding("Training_House_A", new Vector3(-19f, 0f, 12f), new Vector3(9f, 4f, 8f));
            CreateBuilding("Training_House_B", new Vector3(21f, 0f, -18f), new Vector3(11f, 4.5f, 9f));
            CreateBuilding("Training_Shed", new Vector3(15f, 0f, 27f), new Vector3(7f, 3.5f, 6f));

            CreatePrimitive(PrimitiveType.Cube, "Concrete_Cover_A",
                new Vector3(-8f, 0.8f, 16f), new Vector3(4f, 1.6f, 1.2f), wallMat);
            CreatePrimitive(PrimitiveType.Cube, "Concrete_Cover_B",
                new Vector3(8f, 0.8f, -12f), new Vector3(4f, 1.6f, 1.2f), wallMat);
        }

        private static void CreateBuilding(string name, Vector3 position, Vector3 size)
        {
            Vector3 center = position + new Vector3(0f, size.y * 0.5f, 0f);
            CreatePrimitive(PrimitiveType.Cube, name + "_Walls", center, size, wallMat);
            CreatePrimitive(PrimitiveType.Cube, name + "_Roof",
                position + new Vector3(0f, size.y + 0.25f, 0f),
                new Vector3(size.x + 0.7f, 0.5f, size.z + 0.7f), roofMat);

            // A dark inset marks the entrance while keeping the blockout inexpensive.
            CreatePrimitive(PrimitiveType.Cube, name + "_Door",
                position + new Vector3(0f, 1.15f, -size.z * 0.501f),
                new Vector3(1.25f, 2.3f, 0.08f), trunkMat);
        }

        private static void CreateTreeLine()
        {
            for (int i = 0; i < 18; i++)
            {
                float z = -65f + i * 7.5f;
                CreateTree(new Vector3(-58f + Mathf.Sin(i * 1.7f) * 5f, 0f, z), 0.85f + (i % 3) * 0.12f);
                CreateTree(new Vector3(58f + Mathf.Cos(i * 1.3f) * 5f, 0f, z), 0.9f + (i % 4) * 0.1f);
            }

            CreateTree(new Vector3(-34f, 0f, 43f), 1.15f);
            CreateTree(new Vector3(37f, 0f, 48f), 1.1f);
            CreateTree(new Vector3(-39f, 0f, -36f), 1.0f);
            CreateTree(new Vector3(42f, 0f, -42f), 1.2f);
        }

        private static void CreateTree(Vector3 position, float scale)
        {
            CreatePrimitive(PrimitiveType.Cylinder, "Tree_Trunk",
                position + Vector3.up * (2f * scale),
                new Vector3(0.55f * scale, 2f * scale, 0.55f * scale), trunkMat);

            CreatePrimitive(PrimitiveType.Sphere, "Tree_Canopy",
                position + Vector3.up * (5f * scale),
                new Vector3(3.2f * scale, 5f * scale, 3.2f * scale), foliageMat);
        }

        private static void CreateRockGroups()
        {
            Vector3[] spots =
            {
                new Vector3(-31f, 0f, -8f), new Vector3(-27f, 0f, -4f),
                new Vector3(31f, 0f, 8f), new Vector3(35f, 0f, 12f),
                new Vector3(-43f, 0f, 30f), new Vector3(45f, 0f, -28f),
                new Vector3(-13f, 0f, -43f), new Vector3(12f, 0f, 44f)
            };

            for (int i = 0; i < spots.Length; i++)
            {
                Vector3 size = new Vector3(2.2f + (i % 3), 1.3f + (i % 2) * 0.5f, 2f + (i % 2));
                CreatePrimitive(PrimitiveType.Sphere, "Rock",
                    spots[i] + Vector3.up * (size.y * 0.35f), size, rockMat);
            }
        }

        private static void CreateBoundaryHills()
        {
            for (int i = 0; i < 12; i++)
            {
                float angle = i * Mathf.PI * 2f / 12f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 82f, -2f, Mathf.Sin(angle) * 82f);
                CreatePrimitive(PrimitiveType.Sphere, "Distant_Hill",
                    position, new Vector3(32f, 18f, 32f), groundMat);
            }
        }

        private static void CreateLighting()
        {
            RenderSettings.ambientLight = new Color(0.48f, 0.50f, 0.46f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.63f, 0.67f, 0.62f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 75f;
            RenderSettings.fogEndDistance = 155f;

            GameObject sunObject = new GameObject("Sun");
            Light sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        private static Material MakeMaterial(string materialName, Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            Material material = new Material(shader);
            material.name = materialName;
            material.color = color;
            return material;
        }

        private static GameObject CreatePrimitive(PrimitiveType type, string objectName,
            Vector3 position, Vector3 scale, Material material)
        {
            GameObject instance = GameObject.CreatePrimitive(type);
            instance.name = objectName;
            instance.transform.position = position;
            instance.transform.localScale = scale;
            Renderer renderer = instance.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            instance.isStatic = true;
            return instance;
        }
    }
}