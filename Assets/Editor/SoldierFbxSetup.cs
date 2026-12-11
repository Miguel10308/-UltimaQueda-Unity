#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UltimaQueda.EditorTools
{
    /// <summary>
    /// Selects the soldier FBX in Assets/Models/Characters and configures it
    /// for a Humanoid avatar. Run from the Unity menu:
    /// Ultima Queda > Preparar FBX do Soldado.
    /// </summary>
    public static class SoldierFbxSetup
    {
        private const string CharacterFolder = "Assets/Models/Characters";

        [MenuItem("Ultima Queda/Preparar FBX do Soldado")]
        private static void PrepareSoldierFbx()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Models"))
                AssetDatabase.CreateFolder("Assets", "Models");
            if (!AssetDatabase.IsValidFolder(CharacterFolder))
                AssetDatabase.CreateFolder("Assets/Models", "Characters");

            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { CharacterFolder });
            string selectedPath = null;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.Equals(Path.GetExtension(path), ".fbx", System.StringComparison.OrdinalIgnoreCase))
                {
                    selectedPath = path;
                    break;
                }
            }

            if (string.IsNullOrEmpty(selectedPath))
            {
                EditorUtility.DisplayDialog(
                    "Última Queda",
                    "Nenhum arquivo FBX encontrado. Coloque o ZIP extraído e o FBX em Assets/Models/Characters e tente novamente.",
                    "OK");
                return;
            }

            var importer = AssetImporter.GetAtPath(selectedPath) as ModelImporter;
            if (importer == null)
            {
                EditorUtility.DisplayDialog("Última Queda", "Não foi possível ler as configurações do FBX.", "OK");
                return;
            }

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importMaterials = true;
            importer.SaveAndReimport();

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(selectedPath);
            if (model != null)
                Selection.activeObject = model;

            EditorUtility.DisplayDialog(
                "Última Queda",
                "FBX configurado como Humanoid. Confira a aba Rig do modelo e teste o Avatar antes de ligar as animações.",
                "OK");
        }
    }
}
#endif
