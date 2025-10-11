using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    /// <summary>
    /// Data class for referencing InputBinding's metadata
    /// </summary>
    [Serializable]
    public class InputPromptData
    {
        public string displayName; // Prompt name for displaying
        public string bindingPath; // Key binding path
        public Sprite promptSprite; // Prompt sprite of binding

        /// <summary>
        /// Sets properties with given <paramref name="binding"/>.
        /// </summary>
        /// <param name="binding">Source InputBinding</param>
        public InputPromptData(InputBinding binding)
        {
            bindingPath = binding.isComposite ? binding.name : binding.path;
            displayName = binding.isComposite ? binding.action : binding.ToDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
        }

        /// <summary>
        /// Compares InputBindingPromptTuple instances by binding path value. Compares the equality only.
        /// </summary>
        public class BindingPathComparer : IEqualityComparer<InputPromptData>
        {
            public bool Equals(InputPromptData a, InputPromptData b)
            {
                if (a == null || b == null)
                    return a == b;

                return a.bindingPath == b.bindingPath;
            }

            public int GetHashCode(InputPromptData obj)
            {
                return obj.bindingPath.GetHashCode();
            }
        }
    }
}