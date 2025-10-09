using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    /// <summary>
    /// Contains InputBindingPromptDefinition's editor utility functions. 
    /// </summary>
    [CustomEditor(typeof(InputBindingPromptDefinition))]
    public class InputBindingPromptDefinitionEditor : Editor
    {
        /// <summary>
        /// Creates prompt definitions of defined scheme in selected InputActionAsset.
        /// </summary>
        [MenuItem("Assets/Create InputBindingPromptDefinitions")]
        private static void CreatePromptDefinitions()
        {
            var inputActionAsset = Selection.activeObject as InputActionAsset;
            if (inputActionAsset == null)
                return;

            var controlSchemes = inputActionAsset.controlSchemes;
            if (controlSchemes.Count == 0)
            {
                Debug.LogWarning($"[InputGlyphSystem] No control scheme defined in {inputActionAsset.name}.", inputActionAsset);
                return;
            }

            var defaultPath = Path.GetDirectoryName(AssetDatabase.GetAssetPath(inputActionAsset));
            var folderPath = EditorUtility.OpenFolderPanel($"Select Folder for {nameof(InputBindingPromptDefinition)}",
                defaultPath, "");
            
            if (string.IsNullOrEmpty(folderPath) || !folderPath.StartsWith(Application.dataPath))
            {
                Debug.LogWarning($"[InputGlyphSystem] Selected folder path({folderPath}) is not valid.", inputActionAsset);
                return;
            }

            var relativePath = $"Assets{folderPath.Substring(Application.dataPath.Length)}";
            
            foreach (var scheme in controlSchemes)
            {
                var promptDefinition = CreateInstance<InputBindingPromptDefinition>();
                
                promptDefinition.SetProperties(inputActionAsset, scheme.name);
                promptDefinition.CachePrompts();
                
                var sanitizedSchemeName = scheme.name.Replace("&", "").Replace(" ", "");
                var assetName = $"{nameof(InputBindingPromptDefinition)}_{sanitizedSchemeName}.asset";
                var assetPath = Path.Combine(relativePath, assetName);
                
                AssetDatabase.CreateAsset(promptDefinition, assetPath);
            }
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}