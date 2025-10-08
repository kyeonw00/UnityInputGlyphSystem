using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    public static class InputGlyphSystem
    {
        public static string GetCompositeParentName(this InputBinding binding, InputAction inputAction)
        {
            if (!binding.isPartOfComposite)
                return string.Empty;

            var bindings = inputAction.bindings;
            for (var i = 0; i < bindings.Count; i++)
            {
                if (bindings[i].id != binding.id)
                    continue;

                for (var r = i - 1; r >= 0; r--)
                {
                    if (bindings[r].isComposite)
                        return bindings[r].name;

                    if (!bindings[r].isPartOfComposite)
                        break;
                }
            }

            return string.Empty;
        }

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

    public static class TextUtility
    {
        private const string InputGlyphTagPattern = @"<inputGlyph=""""([^""""]+)""""(?:\s+composited=""""(true|false)"""")?\s*>";
        
        public static bool TryParseInputAction(in string str, out string result, out bool composited)
        {
            result = string.Empty;
            composited = false;

            if (string.IsNullOrEmpty(str))
                return false;

            var regexMatch = Regex.Match(str, InputGlyphTagPattern, RegexOptions.IgnoreCase);

            if (!regexMatch.Success)
                return false;

            result = regexMatch.Groups[1].Value;

            if (regexMatch.Groups[2].Success)
                composited = regexMatch.Groups[2].Value.Equals("true", System.StringComparison.OrdinalIgnoreCase);

            return true;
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
            if (CurrentPromptDefinition != null &&
                CurrentPromptDefinition.controlScheme.Equals(playerInput.currentControlScheme))
                return;

            var promptDefinition =
                promptDefinitions.First(e => e.controlScheme.Equals(playerInput.currentControlScheme));
            if (promptDefinition == null)
                return;

            CurrentPromptDefinition = promptDefinition;
            CurrentPromptDefinition.Setup();
            
            OnDeviceChangedCallback?.Invoke();
        }

        public bool TryGetInputActionGlyph(string actionName, out IEnumerable<InputBindingPromptTuple> results)
        {
            results = null;
            
            if (CurrentPromptDefinition == null || string.IsNullOrEmpty(actionName))
                return false;

            var inputAction = playerInput.actions[actionName];
            if (inputAction == null)
                return false;
            
            var bindings = inputAction.bindings
                .Select((binding, index) => (binding, index))
                .Where(e => e.binding.groups.Equals(playerInput.currentControlScheme) && !e.binding.isComposite);

            results = bindings
                .Select(e =>
                {
                    var displayText =
                        inputAction.GetBindingDisplayString(e.index, out var layoutName, out var controlPath);

                    return CurrentPromptDefinition.TryGetPrompt(controlPath, out var prompt)
                        ? prompt
                        : new InputBindingPromptTuple(controlPath, displayText);
                });
            
            return true;
        }

        public bool TryGetInputActionGlyph(string actionName, bool preferComposited, out IEnumerable<InputBindingPromptTuple> results)
        {
            results = null;
            
            if (CurrentPromptDefinition == null || string.IsNullOrEmpty(actionName))
                return false;

            var inputAction = playerInput.actions[actionName];
            if (inputAction == null)
                return false;
            
            var bindings = inputAction.bindings
                .Select((binding, index) => (binding, index))
                .Where(e =>
                {
                    if (e.binding.groups.Equals(playerInput.currentControlScheme))
                        return true;

                    if (preferComposited)
                        return e.binding.isComposite || !e.binding.isPartOfComposite;

                    return !e.binding.isComposite;
                });

            results = bindings
                .Select(e =>
                {
                    var controlPath = string.Empty;
                    if (e.binding.isComposite && preferComposited)
                        controlPath = e.binding.GetBindingControlPath();
                    else
                        inputAction.GetBindingDisplayString(e.index, out _, out controlPath);

                    return CurrentPromptDefinition.TryGetPrompt(controlPath, out var prompt)
                        ? prompt
                        : new InputBindingPromptTuple();
                });
            
            return true;
        }

        public string TranslateInputGlyphTag(string str)
        {
            return str;
        }
    }
}