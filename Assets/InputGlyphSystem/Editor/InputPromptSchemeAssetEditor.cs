using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    /// <summary>
    /// Contains InputBindingPromptDefinition's editor utility functions. 
    /// </summary>
    [CustomEditor(typeof(InputPromptSchemeAsset))]
    public class InputPromptSchemeAssetEditor : Editor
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
            var folderPath = EditorUtility.OpenFolderPanel($"Select Folder for {nameof(InputPromptSchemeAsset)}",
                defaultPath, "");
            
            if (string.IsNullOrEmpty(folderPath) || !folderPath.StartsWith(Application.dataPath))
            {
                Debug.LogWarning($"[InputGlyphSystem] Selected folder path({folderPath}) is not valid.", inputActionAsset);
                return;
            }

            var relativePath = $"Assets{folderPath.Substring(Application.dataPath.Length)}";

            var assetPaths = new List<(string schemeName, string assetPath)>();
            var existingAssets = new List<string>();
            foreach (var scheme in controlSchemes)
            {
                var sanitizedSchemeName = scheme.name.Replace("&", "").Replace(" ", "");
                var assetName = $"{nameof(InputPromptSchemeAsset)}_{sanitizedSchemeName}.asset";
                var assetPath = Path.Combine(relativePath, assetName);
                
                assetPaths.Add((scheme.name, assetPath));
                
                if (File.Exists(assetPath))
                    existingAssets.Add(assetName);
            }

            if (existingAssets.Count > 0 &&
                !EditorUtility.DisplayDialog(
                "Warning!",
                $"Below assets are already exists:\n\n{(string.Join("\n", existingAssets))}\n\nThese files will be overwritten.\nWill you proceed?",
                "Overwrite", "Cancel"))
            {
                Debug.Log("[InputGlyphSystem] Prompt definition create action canceled.");
                return;
            }
            
            foreach (var assetPath in assetPaths)
            {
                var promptDefinition = CreateInstance<InputPromptSchemeAsset>();
                promptDefinition.SetProperties(inputActionAsset, assetPath.schemeName);
                promptDefinition.CachePrompts();
                
                AssetDatabase.CreateAsset(promptDefinition, assetPath.assetPath);
            }
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}