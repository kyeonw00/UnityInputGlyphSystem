using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    public static class InputGlyphSystem
    {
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

        public static string GetControlGroups(this InputBinding binding, InputAction inputAction)
        {
            if (!binding.isComposite)
                return binding.groups;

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

        public static string GetBindingControlPath(this InputBinding binding)
        {
            if (!binding.isComposite)
                return binding.path;

            return binding.name;
        }
    }
    
    [RequireComponent(typeof(PlayerInput))]
    public class InputGlyphSystemManager : MonoBehaviour
    {
        private static InputGlyphSystemManager instance;

        public static event Action OnDeviceChangedCallback;

        public InputBindingPromptDefinition[] promptDefinitions;

        public PlayerInput playerInput;

        public static InputGlyphSystemManager Get => instance;
        
        public InputBindingPromptDefinition CurrentPromptDefinition { get; set; }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            if (!TryGetComponent(out playerInput))
                Debug.LogError("[InputGlyphSystemManager] InputGlyphSystemManager requires a player input component");
            
            TryUpdateInputGlyph(playerInput);
        }

        private void OnEnable()
        {
            playerInput.onControlsChanged += TryUpdateInputGlyph;
        }

        private void OnDisable()
        {
            playerInput.onControlsChanged -= TryUpdateInputGlyph;
        }

        private void TryUpdateInputGlyph(PlayerInput playerInput)
        {
            Debug.Log(playerInput.currentControlScheme);
            
            if (CurrentPromptDefinition != null &&
                CurrentPromptDefinition.controlScheme.Equals(playerInput.currentControlScheme))
                return;
            
            Debug.Log(playerInput.currentControlScheme);

            var promptDefinition =
                promptDefinitions.First(e => e.controlScheme.Equals(playerInput.currentControlScheme));
            if (promptDefinition == null)
                return;

            CurrentPromptDefinition = promptDefinition;
            CurrentPromptDefinition.Setup();
            
            OnDeviceChangedCallback?.Invoke();
        }

        public bool TryGetInputActionGlyph(string actionName, out IEnumerable<InputBindingPromptTuple> results,
            string actionMapName = "")
        {
            results = null;
            
            if (CurrentPromptDefinition == null || string.IsNullOrEmpty(actionName))
                return false;

            InputAction inputAction;
            if (!string.IsNullOrEmpty(actionMapName))
            {
                var actionMap = playerInput.actions.FindActionMap(actionMapName);
                inputAction = actionMap != null ? actionMap[actionName] : playerInput.actions[actionName];
            }
            else
                inputAction = playerInput.actions[actionName];
            
            if (inputAction == null)
                return false;

            var bindings = inputAction.bindings
                .Select((binding, index) => (binding, index))
                .Where(e => e.binding.GetControlGroups(inputAction).Equals(playerInput.currentControlScheme) && !e.binding.isPartOfComposite);

            results = bindings
                .Select(e =>
                {
                    string controlPath;
                    if (e.binding.isComposite)
                        controlPath = e.binding.GetBindingControlPath();
                    else
                        inputAction.GetBindingDisplayString(e.index, out _, out controlPath);

                    return CurrentPromptDefinition.TryGetPrompt(controlPath, out var prompt)
                        ? prompt
                        : new InputBindingPromptTuple(e.binding);
                });
            
            return results.Any();
        }
        
        private const string InputGlyphTagSearchPattern = @"<inputGlyph=""([^""]+)""(?:\s+actionMap=""([^""]+)"")?\s*>";

        private const string InputGlyphInterpretedForm = @"<sprite=""{0}"" name=""{1}"">";

        private const string InputGlyphInvalidResultTag = @"<invalid_tag>";

        public string TranslatePromptText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            return Regex.Replace(text, InputGlyphTagSearchPattern, match =>
            {
                var actionName = match.Groups[1].Value;
                var actionMapName = match.Groups[2].Success ? match.Groups[2].Value : string.Empty;

                if (!TryGetInputActionGlyph(actionName, out var prompts, actionMapName))
                    return InputGlyphInvalidResultTag;

                var tagBuilder = new StringBuilder();
                foreach (var prompt in prompts)
                {
                    tagBuilder.Append(string.Format(
                        InputGlyphInterpretedForm, CurrentPromptDefinition.spriteFontAssetName, prompt.promptSprite.name));
                }

                return tagBuilder.ToString();
            }, RegexOptions.IgnoreCase);
        }
    }
}