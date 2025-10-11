using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    /// <summary>
    /// Contains prompt references that contains key's display name, control path, and key's sprite.
    /// </summary>
    [CreateAssetMenu]
    public class InputPromptSchemeAsset : ScriptableObject
    {
        [SerializeField] private InputActionAsset inputActionAsset;
        [SerializeField] private string controlScheme;
        [SerializeField] private string spriteFontAssetName;
        [SerializeField] private InputPromptData[] prompts;

        private readonly Dictionary<string, InputPromptData> m_PromptsLookup = new(); // lookup table to search defined prompts by binding path.

        public string ControlScheme => controlScheme;
        
        public string SpriteFontAssetName => spriteFontAssetName;

        public void Setup()
        {
            // To prevent multiple initializations, check the number of elements registered in the LUT.
#if !UNITY_EDITOR
            if (m_PromptsLookup.Count > 0)
                return;
#endif
            
            m_PromptsLookup.Clear();
            foreach (var prompt in prompts)
                m_PromptsLookup.TryAdd(prompt.bindingPath, prompt);
        }
        
        /// <summary>
        /// Finds a prompt reference by control path.
        /// </summary>
        /// <param name="controlPath">Control path of key bound</param>
        /// <param name="prompt">Search result</param>
        /// <returns>True if matching prompt exists</returns>
        public bool TryGetPrompt(string controlPath, out InputPromptData prompt)
        {
            return m_PromptsLookup.TryGetValue(controlPath, out prompt);
        }
        
#if UNITY_EDITOR
        /// <summary>
        /// Set definition properties
        /// </summary>
        /// <param name="targetInputActionAsset">Input action asset that definition references</param>
        /// <param name="targetControlScheme">Name of control scheme</param>
        public void SetProperties(InputActionAsset targetInputActionAsset, string targetControlScheme)
        {
            inputActionAsset = targetInputActionAsset;
            controlScheme = targetControlScheme;
        }
        
        /// <summary>
        /// Caches prompt definitions from the input action asset assigned
        /// </summary>
        [ContextMenu("Cache Prompts")]
        public void CachePrompts()
        {
            if (inputActionAsset == null || string.IsNullOrEmpty(controlScheme))
                return;

            var bindings = inputActionAsset.bindings
                .Where(e => e.GetControlGroups(inputActionAsset.FindAction(e.action)).Equals(controlScheme))
                .Select(e => new InputPromptData(e))
                .Distinct(new InputPromptData.BindingPathComparer()) // remove duplicates: same binding path can be shared across multiple actions
                .ToArray();

            prompts = bindings.ToArray();
        }
#endif
    }
}