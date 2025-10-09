using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    /// <summary>
    /// Manager class of InputGlyphSystem
    /// </summary>
    /// <remarks>The instance of this class must be initialized before any other initialization processes.</remarks>
    [RequireComponent(typeof(PlayerInput))]
    public class InputGlyphSystemManager : MonoBehaviour
    {
        private const string InputGlyphTagSearchPattern = @"<inputGlyph=""([^""]+)""(?:\s+actionMap=""([^""]+)"")?\s*>"; // Regex search pattern for rich text translation.
        private const string InputGlyphInterpretedForm = @"<sprite=""{0}"" name=""{1}"">"; // TMP sprite font format
        private const string InputGlyphInvalidResultTag = @"<invalid_tag>"; // Debugging text when the <inputGlyph> tag is invalid.
        
        private static InputGlyphSystemManager instance;

        [SerializeField] private InputBindingPromptDefinition[] promptDefinitions; // definition assets imported in the current project.
        [SerializeField] private PlayerInput playerInput; // PlayerInput component that detects control device changes

        public static InputGlyphSystemManager Get => instance;

        private InputBindingPromptDefinition CurrentPromptDefinition { get; set; } // Prompt definition of current control scheme
        
        public string CurrentControlScheme => CurrentPromptDefinition != null ? CurrentPromptDefinition.ControlScheme : "<No Detected Device>";

        public static event Action OnDeviceChangedCallback; // Callback triggered when the control device changed

        private void Awake()
        {
            // try set this object as singleton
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
            if (playerInput == null)
                return;
            
            playerInput.onControlsChanged += TryUpdateInputGlyph;
            
            TryUpdateInputGlyph(playerInput);
        }

        private void OnDisable()
        {
            playerInput.onControlsChanged -= TryUpdateInputGlyph;
        }

        /// <summary>
        /// Try update prompt definition with currently using device.
        /// </summary>
        /// <param name="playerInput">PlayerInput component detected device changes</param>
        private void TryUpdateInputGlyph(PlayerInput playerInput)
        {
            if (CurrentPromptDefinition != null &&
                CurrentPromptDefinition.ControlScheme.Equals(playerInput.currentControlScheme))
                return;

            var promptDefinition =
                promptDefinitions.First(e => e.ControlScheme.Equals(playerInput.currentControlScheme));
            if (promptDefinition == null)
                return;

            CurrentPromptDefinition = promptDefinition;
            CurrentPromptDefinition.Setup();
            
            OnDeviceChangedCallback?.Invoke();
        }

        /// <summary>
        /// Returns prompt references of given <paramref name="actionName"/>
        /// </summary>
        /// <param name="actionName">Name of input action</param>
        /// <param name="results">Search result</param>
        /// <param name="actionMapName">Name of action map where the <paramref name="actionName"/> defined in.</param>
        /// <returns>TRUE if valid prompt references found from definition</returns>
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
                    var controlPath = e.binding.isComposite
                        ? e.binding.name
                        : e.binding.path;

                    return CurrentPromptDefinition.TryGetPrompt(controlPath, out var prompt)
                        ? prompt
                        : new InputBindingPromptTuple(e.binding);
                });
            
            return results.Any();
        }

        /// <summary>
        /// Translate <paramref name="text"/> so that can be available for TMP rich text.
        /// </summary>
        /// <param name="text">String to translate.</param>
        /// <param name="translatedStr">Translated string for Unity TMP</param>
        /// <param name="printInvalidTag">Replace invalid tags with invalid message tag</param>
        /// <returns>TRUE if all matching tags translated successfully</returns>
        public bool TryTranslatePromptText(string text, out string translatedStr, bool printInvalidTag = true)
        {
            translatedStr = text;
            
            if (string.IsNullOrEmpty(text))
                return false;

            var failDetected = false;
            translatedStr = Regex.Replace(text, InputGlyphTagSearchPattern, match =>
            {
                var actionName = match.Groups[1].Value;
                var actionMapName = match.Groups[2].Success ? match.Groups[2].Value : string.Empty;

                if (!TryGetInputActionGlyph(actionName, out var prompts, actionMapName))
                {
                    failDetected = true;
                    return printInvalidTag ? InputGlyphInvalidResultTag : string.Empty;
                }

                var tagBuilder = new StringBuilder();
                foreach (var prompt in prompts)
                {
                    tagBuilder.Append(
                        string.Format(InputGlyphInterpretedForm, CurrentPromptDefinition.SpriteFontAssetName, prompt.promptSprite.name));
                }

                return tagBuilder.ToString();
            }, RegexOptions.IgnoreCase);

            return !failDetected;
        }
    }
}