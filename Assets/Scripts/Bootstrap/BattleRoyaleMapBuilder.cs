using UnityEngine;

namespace UltimaQueda.Bootstrap
{
    /// <summary>
    /// Lightweight 320m x 320m battle-royale map blockout.
    /// All geometry is placeholder art and should later be replaced by optimized prefabs.
    /// </summary>
    public static class BattleRoyaleMapBuilder
    {
        private static Transform root;
        private static Material grass, asphalt, dirt, concrete, roof, glass, bark, leaves, rock, sand;
        private static Material trim, facadeAccent, industrialAccent, signMaterial;
        private static Material cityWallWarm, cityWallCool, industrialWall;

        public static void Build()
        {
            if (GameObject.Find("BattleRoyaleMap") != null) return;

            root = new GameObject("BattleRoyaleMap").transform;
            grass = Mat("Map_Grass", new Color(0.24f, 0.32f, 0.22f));
            asphalt = Mat("Road_Asphalt", new Color(0.12f, 0.13f, 0.13f));
            dirt = Mat("Dirt", new Color(0.35f, 0.29f, 0.20f));
            concrete = Mat("Concrete", new Color(0.43f, 0.44f, 0.41f));
            roof = Mat("Roof", new Color(0.19f, 0.21f, 0.20f));
            glass = Mat("Dark_Glass", new Color(0.12f, 0.19f, 0.22f));
            bark = Mat("Bark", new Color(0.20f, 0.13f, 0.08f));
            leaves = Mat("Forest_Leaves", new Color(0.10f, 0.23f, 0.14f));
            rock = Mat("Rock", new Color(0.32f, 0.34f, 0.32f));
            sand = Mat("Landing_Field", new Color(0.48f, 0.43f, 0.31f));
            trim = Mat("Shared_Facade_Trim", new Color(0.29f, 0.30f, 0.28f));
            facadeAccent = Mat("Shared_Facade_Accent", new Color(0.37f, 0.34f, 0.28f));
            industrialAccent = Mat("Industrial_Accent", new Color(0.30f, 0.34f, 0.35f));
            signMaterial = Mat("District_Sign", new Color(0.12f, 0.16f, 0.15f));
            cityWallWarm = Mat("City_Wall_Warm", new Color(0.48f, 0.43f, 0.35f));
            cityWallCool = Mat("City_Wall_Cool", new Color(0.38f, 0.42f, 0.42f));
            industrialWall = Mat("Industrial_Wall", new Color(0.32f, 0.36f, 0.37f));

            BuildGround();
            BuildRoadNetwork();
            BuildDowntown();
            BuildIndustrialZone();
            BuildStreetDetails();
            BuildDistrictIdentity();
            BuildForest();
            BuildLandingFields();
            BuildLandmarks();
            BuildLighting();
        }

        private static void BuildGround()
        {
            Put(PrimitiveType.Plane, "Island_Terrain", new Vector3(0f, -0.15f, 0f),
                new Vector3(32f, 1f, 32f), grass);
            // A broad central clearing keeps the first prototype readable.
            Put(PrimitiveType.Plane, "Central_Clearing", new Vector3(0f, -0.08f, 0f),
                new Vector3(8f, 1f, 8f), grass);
        }

        private static void BuildRoadNetwork()
        {
            Road("Main_Road_North_South", new Vector3(0f, 0.015f, 0f), new Vector3(9f, 0.08f, 300f));
            Road("Main_Road_East_West", new Vector3(0f, 0.02f, 0f), new Vector3(300f, 0.08f, 9f));
            Road("Downtown_Link", new Vector3(-62f, 0.025f, 50f), new Vector3(90f, 0.08f, 7f));
            Road("Industrial_Link", new Vector3(68f, 0.025f, -48f), new Vector3(95f, 0.08f, 7f));
            Road("Forest_Dirt_Road", new Vector3(95f, 0.02f, 70f), new Vector3(7f, 0.08f, 100f), dirt);
        }

        private static void Road(string name, Vector3 pos, Vector3 size, Material material = null)
        {
            Put(PrimitiveType.Cube, name, pos, size, material == null ? asphalt : material);
        }

        private static void BuildDowntown()
        {
            Vector3[] positions =
            {
                new Vector3(-78f,0f,58f), new Vector3(-52f,0f,58f),
                new Vector3(-78f,0f,83f), new Vector3(-52f,0f,83f),
                new Vector3(-92f,0f,30f), new Vector3(-38f,0f,30f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                float h = 7f + (i % 3) * 3f;
                Building("City_Block_" + (i + 1), positions[i],
                    new Vector3(15f + (i % 2) * 3f, h, 13f), i % 2 == 0);
            }
        }

        private static void BuildIndustrialZone()
        {
            Building("Warehouse_A", new Vector3(75f,0f,-58f), new Vector3(30f,8f,20f), false);
            Building("Warehouse_B", new Vector3(112f,0f,-35f), new Vector3(22f,6f,17f), false);
            Building("Factory_Office", new Vector3(65f,0f,-27f), new Vector3(12f,10f,12f), true);
            Put(PrimitiveType.Cube, "Loading_Platform", new Vector3(90f,0.35f,-82f),
                new Vector3(38f,0.7f,5f), concrete);
        }

        private static void Building(string name, Vector3 p, Vector3 s, bool windows)
        {
            float t = 0.45f;
            // Resolve the shared facade material before constructing any wall.
            bool industrial = name.StartsWith("Warehouse") || name.StartsWith("Factory");
            Material wallAccent = industrial ? industrialAccent : facadeAccent;
            Material wallMaterial = industrial ? industrialWall :
                (name.EndsWith("1") || name.EndsWith("4") ? cityWallWarm : cityWallCool);
            Put(PrimitiveType.Cube, name + "_Floor", p + new Vector3(0f,0.12f,0f),
                new Vector3(s.x-0.3f,0.24f,s.z-0.3f), concrete);
            // Split the front wall to leave a walkable doorway in the center.
            float sideWidth = (s.x - 2.2f) * 0.5f;
            Put(PrimitiveType.Cube, name + "_Front_L", p + new Vector3(-(1.1f + sideWidth*0.5f),s.y*0.5f,-s.z*0.5f),
                new Vector3(sideWidth,s.y,t), wallMaterial);
            Put(PrimitiveType.Cube, name + "_Front_R", p + new Vector3(1.1f + sideWidth*0.5f,s.y*0.5f,-s.z*0.5f),
                new Vector3(sideWidth,s.y,t), wallMaterial);
            Put(PrimitiveType.Cube, name + "_DoorHeader", p + new Vector3(0f,2.5f,-s.z*0.5f),
                new Vector3(2.2f,1f,t), concrete);
            Put(PrimitiveType.Cube, name + "_Back", p + new Vector3(0f,s.y*0.5f,s.z*0.5f),
                new Vector3(s.x,s.y,t), wallMaterial);
            Put(PrimitiveType.Cube, name + "_Left", p + new Vector3(-s.x*0.5f,s.y*0.5f,0f),
                new Vector3(t,s.y,s.z), wallMaterial);
            Put(PrimitiveType.Cube, name + "_Right", p + new Vector3(s.x*0.5f,s.y*0.5f,0f),
                new Vector3(t,s.y,s.z), wallMaterial);
            // Shared materials keep the number of material instances low on Android.
            // Facade bands, corner columns and roof edge give each block a finished silhouette.
            Put(PrimitiveType.Cube, name + "_Front_Beltline",
                p + new Vector3(0f,s.y*0.52f,-s.z*0.5f-0.28f),
                new Vector3(s.x,0.22f,0.16f), trim);
            Put(PrimitiveType.Cube, name + "_Front_Cornice",
                p + new Vector3(0f,s.y+0.38f,-s.z*0.5f),
                new Vector3(s.x+0.7f,0.24f,0.7f), trim);
            for (int side = -1; side <= 1; side += 2)
            {
                Put(PrimitiveType.Cube, name + "_Facade_Pillar_" + side,
                    p + new Vector3(side*(s.x*0.5f-0.45f),s.y*0.5f,-s.z*0.5f-0.27f),
                    new Vector3(0.42f,s.y,0.18f), wallAccent);
            }
            Put(PrimitiveType.Cube, name + "_Roof", p + new Vector3(0f,s.y+0.2f,0f),
                new Vector3(s.x+1.4f,0.45f,s.z+1.4f), roof);
            Put(PrimitiveType.Cube, name + "_Roof_Parapet_Front",
                p + new Vector3(0f,s.y+0.75f,-s.z*0.5f),
                new Vector3(s.x+0.8f,0.55f,0.35f), trim);
            Put(PrimitiveType.Cube, name + "_Roof_Parapet_Back",
                p + new Vector3(0f,s.y+0.75f,s.z*0.5f),
                new Vector3(s.x+0.8f,0.55f,0.35f), trim);
            Put(PrimitiveType.Cube, name + "_Roof_Parapet_Left",
                p + new Vector3(-s.x*0.5f,s.y+0.75f,0f),
                new Vector3(0.35f,0.55f,s.z), trim);
            Put(PrimitiveType.Cube, name + "_Roof_Parapet_Right",
                p + new Vector3(s.x*0.5f,s.y+0.75f,0f),
                new Vector3(0.35f,0.55f,s.z), trim);
            Put(PrimitiveType.Cube, name + "_Roof_Vent",
                p + new Vector3(s.x*0.25f,s.y+1.05f,s.z*0.2f),
                new Vector3(1.2f,0.65f,1f), concrete);
            if (industrial)
            {
                // A broad shutter marks warehouse loading bays without blocking the main entrance.
                Put(PrimitiveType.Cube, name + "_Loading_Shutter",
                    p + new Vector3(s.x*0.27f,2.0f,-s.z*0.5f-0.31f),
                    new Vector3(Mathf.Min(5.5f,s.x*0.30f),3.8f,0.10f), roof);
                for (int stripe = 0; stripe < 5; stripe++)
                    Put(PrimitiveType.Cube, name + "_Shutter_Rib_" + stripe,
                        p + new Vector3(s.x*0.27f,0.55f + stripe*0.68f,-s.z*0.5f-0.39f),
                        new Vector3(Mathf.Min(5.2f,s.x*0.28f),0.07f,0.04f), trim);
            }
            else if (s.y < 9f)
            {
                // Small awning gives low-rise city buildings a distinct street silhouette.
                Put(PrimitiveType.Cube, name + "_Street_Awning",
                    p + new Vector3(0f,3.15f,-s.z*0.5f-0.85f),
                    new Vector3(Mathf.Min(8f,s.x*0.72f),0.18f,1.45f), industrialAccent);
            }

            // Keep the center lane clear so the interior remains traversable.
            if (industrial)
            {
                for (int shelf = 0; shelf < 3; shelf++)
                {
                    Put(PrimitiveType.Cube, name + "_Storage_Shelf_" + shelf,
                        p + new Vector3(s.x*0.30f,1.2f + shelf*1.35f,s.z*0.22f),
                        new Vector3(2.4f,0.12f,4.2f), trim);
                }
                for (int crate = 0; crate < 3; crate++)
                {
                    Put(PrimitiveType.Cube, name + "_Storage_Crate_" + crate,
                        p + new Vector3(-s.x*0.28f,0.85f,-s.z*0.15f + crate*2.2f),
                        new Vector3(2.0f,1.7f,1.8f), roof);
                }
            }
            else
            {
                Put(PrimitiveType.Cube, name + "_Interior_Counter",
                    p + new Vector3(s.x*0.27f,0.65f,s.z*0.27f),
                    new Vector3(Mathf.Min(3.8f,s.x*0.30f),1.3f,0.9f), trim);
                Put(PrimitiveType.Cube, name + "_Interior_TableTop",
                    p + new Vector3(-s.x*0.22f,1.15f,s.z*0.12f),
                    new Vector3(2.4f,0.16f,1.5f), roof);
                for (int leg = 0; leg < 4; leg++)
                {
                    float lx = (leg % 2 == 0 ? -0.95f : 0.95f);
                    float lz = (leg < 2 ? -0.58f : 0.58f);
                    Put(PrimitiveType.Cylinder, name + "_Table_Leg_" + leg,
                        p + new Vector3(-s.x*0.22f + lx,0.55f,s.z*0.12f + lz),
                        new Vector3(0.10f,0.55f,0.10f), trim);
                }
            }
            if (s.y > 7f)
            {
                Put(PrimitiveType.Cube, name + "_Interior_Upper_Floor",
                    p + new Vector3(0f,3.1f,s.z*0.23f),
                    new Vector3(s.x-1f,0.16f,s.z*0.48f), roof);
                // Individual steps form a visible staircase instead of a solid blocking ramp.
                for (int step = 0; step < 6; step++)
                {
                    Put(PrimitiveType.Cube, name + "_Interior_Stair_" + step,
                        p + new Vector3(-s.x*0.30f,0.25f + step*0.47f,-s.z*0.28f + step*0.62f),
                        new Vector3(2.0f,0.5f + step*0.02f,0.68f), concrete);
                }
            }

            // Door jambs and a shallow entrance step leave the doorway passable.
            Put(PrimitiveType.Cube, name + "_DoorFrame_L",
                p + new Vector3(-1.18f,1.15f,-s.z*0.5f-0.26f),
                new Vector3(0.16f,2.3f,0.16f), trim);
            Put(PrimitiveType.Cube, name + "_DoorFrame_R",
                p + new Vector3(1.18f,1.15f,-s.z*0.5f-0.26f),
                new Vector3(0.16f,2.3f,0.16f), trim);
            Put(PrimitiveType.Cube, name + "_Entrance_Step",
                p + new Vector3(0f,0.12f,-s.z*0.5f-0.7f),
                new Vector3(2.8f,0.24f,1.2f), concrete);

            // Dark inset panels with four-piece frames read as windows from a distance.
            if (windows && s.y > 5f)
            {
                for (int floor = 1; floor <= Mathf.FloorToInt(s.y / 3f); floor++)
                {
                    float y = floor * 3f;
                    WindowFrame(name + "_Window_L_" + floor,
                        p + new Vector3(-s.x*0.22f,y,-s.z*0.5f-0.24f), trim);
                    WindowFrame(name + "_Window_R_" + floor,
                        p + new Vector3(s.x*0.22f,y,-s.z*0.5f-0.24f), trim);
                    Put(PrimitiveType.Cube, name + "_Window_Glass_L_" + floor,
                        p + new Vector3(-s.x*0.22f,y,-s.z*0.5f-0.30f),
                        new Vector3(1.55f,0.95f,0.06f), glass);
                    Put(PrimitiveType.Cube, name + "_Window_Glass_R_" + floor,
                        p + new Vector3(s.x*0.22f,y,-s.z*0.5f-0.30f),
                        new Vector3(1.55f,0.95f,0.06f), glass);
                }
            }
        }

        private static void BuildDistrictIdentity()
        {
            DistrictSign("Sign_Vila_Aurora", "VILA AURORA", new Vector3(-70f, 4.2f, 18f));
            DistrictSign("Sign_Patio_Ferroviario", "PATIO FERROVIARIO", new Vector3(72f, 4.2f, -12f));
            DistrictSign("Sign_Mata_do_Pinhal", "MATA DO PINHAL", new Vector3(98f, 4.2f, 24f));
            DistrictSign("Sign_Campo_do_Sul", "CAMPO DO SUL", new Vector3(30f, 4.2f, -104f));
            DistrictSign("Sign_Torre_da_Serra", "TORRE DA SERRA", new Vector3(128f, 4.2f, 96f));
        }

        private static void DistrictSign(string name, string label, Vector3 position)
        {
            Put(PrimitiveType.Cube, name + "_Board", position,
                new Vector3(10f, 1.25f, 0.28f), signMaterial);
            GameObject textObject = new GameObject(name + "_Text");
            textObject.transform.SetParent(root, true);
            textObject.transform.position = position + new Vector3(0f, -0.02f, -0.17f);
            TextMesh textMesh = textObject.AddComponent<TextMesh>();
            textMesh.text = label;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.fontSize = 42;
            textMesh.characterSize = 0.10f;
            textMesh.color = new Color(0.88f, 0.86f, 0.72f);
        }

        private static void WindowFrame(string name, Vector3 p, Material frameMaterial)
        {
            Put(PrimitiveType.Cube, name + "_Top", p + new Vector3(0f, 0.56f, 0f),
                new Vector3(1.82f, 0.14f, 0.16f), frameMaterial);
            Put(PrimitiveType.Cube, name + "_Bottom", p + new Vector3(0f, -0.56f, 0f),
                new Vector3(1.82f, 0.14f, 0.16f), frameMaterial);
            Put(PrimitiveType.Cube, name + "_Left", p + new Vector3(-0.84f, 0f, 0f),
                new Vector3(0.14f, 1.12f, 0.16f), frameMaterial);
            Put(PrimitiveType.Cube, name + "_Right", p + new Vector3(0.84f, 0f, 0f),
                new Vector3(0.14f, 1.12f, 0.16f), frameMaterial);
        }

        private static void BuildStreetDetails()
        {
            // Repeated low-cost props add scale and visual landmarks to the blockout.
            for (int i = 0; i < 8; i++)
            {
                float z = -84f + i * 22f;
                StreetLamp(new Vector3(7f, 0f, z));
                StreetLamp(new Vector3(-7f, 0f, z));
            }

            for (int i = 0; i < 5; i++)
            {
                float x = -100f + i * 20f;
                Put(PrimitiveType.Cube, "City_Sidewalk", new Vector3(x,0.12f,20f),
                    new Vector3(12f,0.24f,2.4f), concrete);
                Put(PrimitiveType.Cube, "City_Sidewalk_Back", new Vector3(x,0.12f,96f),
                    new Vector3(12f,0.24f,2.4f), concrete);
            }

            // Industrial containers and a simple perimeter fence.
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = new Vector3(55f + i * 13f, 1.3f, -88f);
                Put(PrimitiveType.Cube, "Cargo_Container_" + i, p,
                    new Vector3(11f,2.6f,3.2f), i % 2 == 0 ? roof : concrete);
            }
            for (int i = 0; i < 12; i++)
            {
                float x = 45f + i * 8f;
                Put(PrimitiveType.Cube, "Industrial_Fence_Post_" + i,
                    new Vector3(x,1.2f,-96f), new Vector3(0.18f,2.4f,0.18f), roof);
            }
            Put(PrimitiveType.Cube, "Industrial_Fence_Rail",
                new Vector3(89f,1.5f,-96f), new Vector3(96f,0.14f,0.14f), roof);

            // Small rocks at the forest edge.
            for (int i = 0; i < 14; i++)
            {
                float x = 45f + i * 8f;
                float z = 18f + Mathf.Sin(i * 0.8f) * 8f;
                Put(PrimitiveType.Sphere, "Forest_Boulder_" + i,
                    new Vector3(x,0.7f,z), new Vector3(2.2f,1.4f,1.8f), rock);
            }
        }

        private static void StreetLamp(Vector3 p)
        {
            Put(PrimitiveType.Cylinder, "Street_Lamp_Pole", p + Vector3.up * 3f,
                new Vector3(0.16f,3f,0.16f), roof);
            Put(PrimitiveType.Cube, "Street_Lamp_Arm", p + new Vector3(0.75f,5.8f,0f),
                new Vector3(1.5f,0.14f,0.14f), roof);
            Put(PrimitiveType.Sphere, "Street_Lamp_Light", p + new Vector3(1.4f,5.7f,0f),
                new Vector3(0.45f,0.25f,0.45f), sand);
        }

        private static void BuildForest()
        {
            for (int i = 0; i < 42; i++)
            {
                float x = 52f + (i % 7) * 13f + Mathf.Sin(i * 1.7f) * 4f;
                float z = 28f + (i / 7) * 13f + Mathf.Cos(i * 1.3f) * 4f;
                Tree(new Vector3(x,0f,z), 0.85f + (i % 4) * 0.12f);
            }
            for (int i = 0; i < 18; i++)
            {
                float x = -140f + i * 16f;
                Tree(new Vector3(x,0f,-120f + Mathf.Sin(i) * 9f), 0.9f);
            }
        }

        private static void Tree(Vector3 p, float scale)
        {
            Put(PrimitiveType.Cylinder, "Tree_Trunk", p + Vector3.up * (2f*scale),
                new Vector3(0.55f*scale,2f*scale,0.55f*scale), bark);
            Put(PrimitiveType.Sphere, "Tree_Canopy", p + Vector3.up * (5f*scale),
                new Vector3(3.4f*scale,5f*scale,3.4f*scale), leaves);
        }

        private static void BuildLandingFields()
        {
            Put(PrimitiveType.Plane, "West_Landing_Field", new Vector3(-112f,-0.04f,-48f),
                new Vector3(4.5f,1f,4.5f), sand);
            Put(PrimitiveType.Plane, "South_Landing_Field", new Vector3(30f,-0.035f,-118f),
                new Vector3(5f,1f,4f), sand);
            Put(PrimitiveType.Cube, "West_Field_Shed", new Vector3(-112f,1.8f,-75f),
                new Vector3(9f,3.6f,7f), roof);
        }

        private static void BuildLandmarks()
        {
            Put(PrimitiveType.Cylinder, "Water_Tower_Base", new Vector3(132f,5f,112f),
                new Vector3(3f,10f,3f), concrete);
            Put(PrimitiveType.Cylinder, "Water_Tower_Tank", new Vector3(132f,12f,112f),
                new Vector3(8f,3f,8f), roof);
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.PI * 2f / 10f;
                Vector3 p = new Vector3(Mathf.Cos(a)*145f,-1f,Mathf.Sin(a)*145f);
                Put(PrimitiveType.Sphere, "Distant_Hill", p, new Vector3(36f,20f,36f), grass);
            }
            for (int i = 0; i < 12; i++)
            {
                Vector3 p = new Vector3(-145f + i*25f,0f,112f + Mathf.Sin(i*1.2f)*12f);
                Put(PrimitiveType.Sphere, "Rock_Outcrop", p + Vector3.up, new Vector3(5f,3f,4f), rock);
            }
        }

        private static void BuildLighting()
        {
            RenderSettings.ambientLight = new Color(0.48f,0.50f,0.46f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.62f,0.67f,0.62f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 150f;
            RenderSettings.fogEndDistance = 290f;
            GameObject sunObject = new GameObject("Map_Sun");
            sunObject.transform.SetParent(root, true);
            Light sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.05f;
            sunObject.transform.rotation = Quaternion.Euler(48f,-32f,0f);
        }

        private static Material Mat(string name, Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.LogError("No compatible shader found for " + name);
                return null;
            }
            return new Material(shader) { name = name, color = color };
        }

        private static GameObject Put(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.transform.SetParent(root, true);
            go.isStatic = true;
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }
    }
}