using System;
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
        private const string InputGlyphInterpretedForm = @"<sprite=""{0}"" name=""{1}"">"; // TMP sprite font format
        private const string InputGlyphInvalidResultTag = "<invalid_tag>"; // Debugging text when the <inputGlyph> tag is invalid.
        
        private static InputGlyphSystemManager instance;

        [SerializeField] private InputPromptSchemeAsset[] promptDefinitions; // definition assets imported in the current project.
        [SerializeField] private PlayerInput playerInput; // PlayerInput component that detects control device changes

        private InputPromptSchemeAsset CurrentPromptSchemeAsset { get; set; } // Prompt definition of current control scheme
        
        public static string CurrentControlScheme => (instance != null && instance.CurrentPromptSchemeAsset != null)
            ? instance.CurrentPromptSchemeAsset.ControlScheme
            : "<No Detected Device>";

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
            {
                Debug.LogError("[InputGlyphSystemManager] InputGlyphSystemManager requires a player input component", this);
                
                instance = null;
                gameObject.SetActive(false);
                return;
            }
            
            playerInput.onControlsChanged += TryUpdateInputGlyph;
            
            // do first update
            TryUpdateInputGlyph(playerInput);
        }

        /// <summary>
        /// Try update prompt definition with currently using device.
        /// </summary>
        /// <param name="playerInput">PlayerInput component detected device changes</param>
        private void TryUpdateInputGlyph(PlayerInput playerInput)
        {
            if (CurrentPromptSchemeAsset != null &&
                CurrentPromptSchemeAsset.ControlScheme.Equals(playerInput.currentControlScheme))
                return;

            var promptDefinition =
                promptDefinitions.FirstOrDefault(e => e.ControlScheme.Equals(playerInput.currentControlScheme));
            if (promptDefinition == null)
            {
                Debug.LogWarning($"[InputGlyphSystem] No prompt definition found for {playerInput.currentControlScheme}.");
                return;
            }

            CurrentPromptSchemeAsset = promptDefinition;
            CurrentPromptSchemeAsset.Setup();
            
            OnDeviceChangedCallback?.Invoke();
        }

        /// <summary>
        /// Returns prompt references of given <paramref name="actionName"/>
        /// </summary>
        /// <param name="actionName">Name of input action</param>
        /// <param name="results">Search result</param>
        /// <param name="actionMapName">Name of action map where the <paramref name="actionName"/> defined in.</param>
        /// <returns>TRUE if valid prompt references found from definition</returns>
        public static bool TryGetInputActionGlyph(string actionName, out InputPromptData[] results,
            string actionMapName = "")
        {
            results = null;
            
            if (instance.CurrentPromptSchemeAsset == null || string.IsNullOrEmpty(actionName))
            {
                Debug.LogWarning("[InputGlyphSystem] No prompt definition set currently.");
                return false;
            }

            InputAction inputAction;
            if (!string.IsNullOrEmpty(actionMapName))
            {
                var actionMap = instance.playerInput.actions.FindActionMap(actionMapName);
                inputAction = actionMap != null ? actionMap[actionName] : instance.playerInput.actions[actionName];
            }
            else
                inputAction = instance.playerInput.actions[actionName];
            
            if (inputAction == null)
            {
                Debug.LogWarning($"[InputGlyphSystem] There was no input action of name {actionName}.");
                return false;
            }

            var bindings = inputAction.bindings
                .Select((binding, index) => (binding, index))
                .Where(e => e.binding.GetControlGroups(inputAction).Equals(instance.playerInput.currentControlScheme) && !e.binding.isPartOfComposite);

            results = bindings
                .Select(e =>
                {
                    var controlPath = e.binding.GetEffectiveBindingPath();

                    return instance.CurrentPromptSchemeAsset.TryGetPrompt(controlPath, out var prompt)
                        ? prompt
                        : new InputPromptData(e.binding);
                })
                .ToArray();
            
            return results.Any();
        }

        private static readonly Regex InputGlyphTagRegex = new(
            @"<inputGlyph=""([^""]+)""(?:\s+actionMap=""([^""]+)"")?\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Translate <paramref name="text"/> so that can be available for TMP rich text.
        /// </summary>
        /// <param name="text">String to translate.</param>
        /// <param name="translatedStr">Translated string for Unity TMP</param>
        /// <param name="printInvalidTag">Replace invalid tags with invalid message tag</param>
        /// <returns>TRUE if all matching tags translated successfully</returns>
        public static bool TryTranslatePromptText(string text, out string translatedStr, bool printInvalidTag = true)
        {
            translatedStr = text;
            
            if (string.IsNullOrEmpty(text))
                return false;

            var failDetected = false;
            translatedStr = InputGlyphTagRegex.Replace(text, match =>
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
                        string.Format(InputGlyphInterpretedForm, instance.CurrentPromptSchemeAsset.SpriteFontAssetName, prompt.promptSprite.name));
                }

                return tagBuilder.ToString();
            });

            return !failDetected;
        }
    }
}