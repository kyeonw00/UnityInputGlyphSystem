using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    public static class InputGlyphSystemUtilities
    {
        /// <summary>
        /// Retrieves parent composite action's name
        /// </summary>
        /// <param name="binding">Input binding to find parent of.</param>
        /// <param name="inputAction">Input action instance that holds <paramref name="binding"/> as a child.</param>
        /// <returns></returns>
        // public static string GetCompositeParentName(this InputBinding binding, InputAction inputAction)
        // {
        //     if (!binding.isPartOfComposite)
        //         return string.Empty;
        //
        //     var bindings = inputAction.bindings;
        //     for (var i = 0; i < bindings.Count; i++)
        //     {
        //         if (bindings[i].id != binding.id)
        //             continue;
        //
        //         for (var r = i - 1; r >= 0; r--)
        //         {
        //             if (bindings[r].isComposite)
        //                 return bindings[r].name;
        //
        //             if (!bindings[r].isPartOfComposite)
        //                 break;
        //         }
        //     }
        //
        //     return string.Empty;
        // }

        /// <summary>
        /// Retrieves <paramref name="binding"/>'s control group name.
        /// </summary>
        /// <param name="binding">Input binding instance</param>
        /// <param name="inputAction">Input action instance that holds <paramref name="binding"/>.</param>
        /// <returns>Name of <paramref name="binding"/>'s control group</returns>
        public static string GetControlGroups(this InputBinding binding, InputAction inputAction)
        {
            if (!binding.isComposite)
                return binding.groups;

            // find binding's index
            var index = -1;
            for (var i = 0; i < inputAction.bindings.Count; i++)
            {
                if (inputAction.bindings[i].id != binding.id)
                    continue;

                index = i;
                break;
            }

            if (index == -1)
                return string.Empty;
            
            for (var i = index + 1; i < inputAction.bindings.Count; i++)
            {
                if (inputAction.bindings[i].isPartOfComposite)
                    return inputAction.bindings[i].groups;

                if (!inputAction.bindings[i].isComposite && !inputAction.bindings[i].isPartOfComposite)
                    break;
            }

            return string.Empty;
        }

        /// <summary>
        /// Returns <paramref name="binding"/>'s binding path.
        /// </summary>
        /// <returns>
        /// Binding path of <paramref name="binding"/>.
        /// If <paramref name="binding"/> is composite input binding, returns its name as a binding path.
        /// </returns>
        public static string GetEffectiveBindingPath(this InputBinding binding)
        {
            return binding.isComposite ? binding.name : binding.path;
        }
    }
}