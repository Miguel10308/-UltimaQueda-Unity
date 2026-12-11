using UnityEditor;
using UnityEngine;
using Unity.Netcode;
using UltimaQueda.Networking;

namespace UltimaQueda.EditorTools
{
    public static class NetworkPlayerPrefabBuilder
    {
        private const string Folder="Assets/Resources";
        private const string PrefabPath="Assets/Resources/NetworkPlayer.prefab";
        [MenuItem("Ultima Queda/Criar prefab de rede")]
        public static void Create()
        {
            if(!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets","Resources");
            var root=new GameObject("NetworkPlayer");
            var visual=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name="TemporaryVisual_ReplaceWithSoldier";visual.transform.SetParent(root.transform,false);visual.transform.localPosition=Vector3.up;
            Object.DestroyImmediate(visual.GetComponent<CapsuleCollider>());
            var cc=root.AddComponent<CharacterController>();cc.height=2f;cc.radius=.42f;cc.center=Vector3.up;
            root.AddComponent<NetworkObject>();root.AddComponent<NetworkTransform>();root.AddComponent<NetworkPlayerMotor>();
            PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            Debug.Log("Prefab criado em "+PrefabPath+". Depois, substitua o visual provisório pelo soldado 3D no Editor.");
        }
    }
}