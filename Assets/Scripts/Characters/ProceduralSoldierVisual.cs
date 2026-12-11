using UnityEngine;

namespace UltimaQueda.Characters
{
    /// <summary>
    /// Lightweight, code-built tactical soldier visual. It creates separate low-poly
    /// armor pieces at runtime and deliberately contains no external model dependency.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProceduralSoldierVisual : MonoBehaviour
    {
        [SerializeField] private bool buildOnAwake = true;
        [SerializeField] private bool useDarkUniform = true;
        private Transform visualRoot;
        private Material uniform, armor, fabric, metal, lens, boot;

        private void Awake()
        {
            if (buildOnAwake && transform.Find("SoldierVisual") == null) Build();
        }

        [ContextMenu("Rebuild Soldier Visual")]
        public void Build()
        {
            Transform old = transform.Find("SoldierVisual");
            if (old != null)
            {
                if (Application.isPlaying) Destroy(old.gameObject);
                else DestroyImmediate(old.gameObject);
            }

            visualRoot = new GameObject("SoldierVisual").transform;
            visualRoot.SetParent(transform, false);
            uniform = MakeMat("Uniform", useDarkUniform ? new Color(0.075f,0.085f,0.09f) : new Color(.16f,.19f,.16f), .12f);
            armor = MakeMat("Tactical_Armor", new Color(.045f,.052f,.058f), .28f);
            fabric = MakeMat("Pouches_Fabric", new Color(.12f,.13f,.12f), .05f);
            metal = MakeMat("Hardware", new Color(.22f,.24f,.24f), .65f);
            lens = MakeMat("Goggles", new Color(.018f,.035f,.045f), .82f);
            boot = MakeMat("Boots_Gloves", new Color(.035f,.038f,.036f), .08f);

            // Core silhouette, roughly 1.85 m tall.
            Part(PrimitiveType.Capsule,"Torso",new Vector3(0,1.12f,0),new Vector3(.48f,.62f,.27f),uniform);
            Part(PrimitiveType.Sphere,"Shoulder_L",new Vector3(-.31f,1.48f,0),new Vector3(.28f,.25f,.29f),armor);
            Part(PrimitiveType.Sphere,"Shoulder_R",new Vector3(.31f,1.48f,0),new Vector3(.28f,.25f,.29f),armor);
            Part(PrimitiveType.Capsule,"Neck",new Vector3(0,1.65f,0),new Vector3(.15f,.13f,.15f),fabric);
            Part(PrimitiveType.Sphere,"Head",new Vector3(0,1.79f,0),new Vector3(.27f,.31f,.25f),fabric);
            Part(PrimitiveType.Sphere,"Helmet",new Vector3(0,1.94f,-.005f),new Vector3(.32f,.22f,.29f),armor);
            Part(PrimitiveType.Cube,"Helmet_Visor",new Vector3(0,1.89f,.235f),new Vector3(.32f,.045f,.08f),metal);
            Part(PrimitiveType.Cube,"Goggles",new Vector3(0,1.82f,.232f),new Vector3(.235f,.075f,.035f),lens);
            Part(PrimitiveType.Cube,"Face_Mask",new Vector3(0,1.70f,.19f),new Vector3(.22f,.16f,.10f),armor);

            // Plate carrier and its front-mounted pouches.
            Part(PrimitiveType.Cube,"Plate_Carrier",new Vector3(0,1.22f,.145f),new Vector3(.43f,.48f,.16f),armor);
            Part(PrimitiveType.Cube,"Chest_Panel",new Vector3(0,1.34f,.235f),new Vector3(.30f,.16f,.025f),fabric);
            for(int i=0;i<3;i++)
                Part(PrimitiveType.Cube,"Magazine_Pouch_"+i,new Vector3((i-1)*.115f,1.12f,.245f),new Vector3(.09f,.17f,.075f),fabric);
            Part(PrimitiveType.Cube,"Belt",new Vector3(0,.91f,.015f),new Vector3(.48f,.10f,.30f),fabric);
            Part(PrimitiveType.Cube,"Backpack",new Vector3(0,1.25f,-.205f),new Vector3(.38f,.50f,.19f),fabric);
            Part(PrimitiveType.Cube,"Pack_Top",new Vector3(0,1.53f,-.21f),new Vector3(.30f,.12f,.17f),armor);

            // Arms, gloves and utility details.
            Limb("UpperArm_L",new Vector3(-.39f,1.25f,0),new Vector3(-.48f,.99f,.035f),.115f,uniform);
            Limb("UpperArm_R",new Vector3(.39f,1.25f,0),new Vector3(.48f,.99f,.035f),.115f,uniform);
            Limb("Forearm_L",new Vector3(-.48f,.99f,.035f),new Vector3(-.51f,.75f,.09f),.10f,armor);
            Limb("Forearm_R",new Vector3(.48f,.99f,.035f),new Vector3(.51f,.75f,.09f),.10f,armor);
            Part(PrimitiveType.Sphere,"Glove_L",new Vector3(-.51f,.69f,.10f),new Vector3(.13f,.12f,.14f),boot);
            Part(PrimitiveType.Sphere,"Glove_R",new Vector3(.51f,.69f,.10f),new Vector3(.13f,.12f,.14f),boot);

            // Separate legs, knee pads and boots.
            Limb("Thigh_L",new Vector3(-.14f,.82f,0),new Vector3(-.16f,.49f,.015f),.145f,uniform);
            Limb("Thigh_R",new Vector3(.14f,.82f,0),new Vector3(.16f,.49f,.015f),.145f,uniform);
            Limb("Shin_L",new Vector3(-.16f,.47f,.015f),new Vector3(-.16f,.18f,.035f),.105f,uniform);
            Limb("Shin_R",new Vector3(.16f,.47f,.015f),new Vector3(.16f,.18f,.035f),.105f,uniform);
            Part(PrimitiveType.Cube,"KneePad_L",new Vector3(-.16f,.48f,.125f),new Vector3(.19f,.15f,.07f),armor);
            Part(PrimitiveType.Cube,"KneePad_R",new Vector3(.16f,.48f,.125f),new Vector3(.19f,.15f,.07f),armor);
            Part(PrimitiveType.Cube,"Boot_L",new Vector3(-.16f,.075f,.085f),new Vector3(.20f,.14f,.34f),boot);
            Part(PrimitiveType.Cube,"Boot_R",new Vector3(.16f,.075f,.085f),new Vector3(.20f,.14f,.34f),boot);
            Part(PrimitiveType.Cube,"Thigh_Pouch_L",new Vector3(-.25f,.72f,.12f),new Vector3(.11f,.17f,.07f),fabric);
            Part(PrimitiveType.Cube,"Thigh_Pouch_R",new Vector3(.25f,.72f,.12f),new Vector3(.11f,.17f,.07f),fabric);
        }

        private void Limb(string name, Vector3 a, Vector3 b, float radius, Material mat)
        {
            Vector3 mid=(a+b)*.5f; Vector3 delta=b-a;
            GameObject limb=Part(PrimitiveType.Capsule,name,mid,new Vector3(radius*2f,delta.magnitude*.5f+radius,radius*2f),mat);
            limb.transform.rotation=Quaternion.FromToRotation(Vector3.up,delta.normalized);
        }

        private GameObject Part(PrimitiveType type,string name,Vector3 position,Vector3 scale,Material mat)
        {
            GameObject part=GameObject.CreatePrimitive(type);
            part.name=name;part.transform.SetParent(visualRoot,false);
            part.transform.localPosition=position;part.transform.localScale=scale;
            Collider col=part.GetComponent<Collider>();if(col!=null)
            {
                if(Application.isPlaying) Destroy(col); else DestroyImmediate(col);
            }
            Renderer renderer=part.GetComponent<Renderer>();renderer.sharedMaterial=mat;
            return part;
        }

        private Material MakeMat(string name,Color color,float metallic)
        {
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) shader=Shader.Find("Standard");
            Material mat=new Material(shader){name=name,color=color};
            if(mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic",metallic);
            if(mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness",.22f);
            return mat;
        }
    }
}