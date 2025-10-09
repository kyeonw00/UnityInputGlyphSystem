using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    [CreateAssetMenu]
    public class InputBindingPromptDefinition : ScriptableObject
    {
        public InputActionAsset inputActionAsset;
        
        public string controlScheme;
        
        public string spriteFontAssetName;
        
        public InputBindingPromptTuple[] prompts;

        private Dictionary<string, InputBindingPromptTuple> m_PromptsLookup = new();

        [ContextMenu("Cache Prompts")]
        private void CachePrompts()
        {
            if (inputActionAsset == null || string.IsNullOrEmpty(controlScheme))
                return;

            var bindings = inputActionAsset.bindings
                .Where(e => e.GetControlGroups(inputActionAsset.FindAction(e.action)).Equals(controlScheme))
                .Select(e => new InputBindingPromptTuple(e))
                .Distinct(new InputBindingPromptTuple.BindingPathComparer())
                .ToArray();

            prompts = bindings;
        }

        public void Setup()
        {
            m_PromptsLookup.Clear();

            foreach (var prompt in prompts)
            {
                m_PromptsLookup.TryAdd(prompt.bindingPath, prompt);
            }
        }

        public bool TryGetPrompt(string controlPath, out InputBindingPromptTuple prompt)
        {
            return m_PromptsLookup.TryGetValue(controlPath, out prompt);
        }
    }
}