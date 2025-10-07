using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InputGlyphSystem
{
    public class InputGlyphViewer : MonoBehaviour
    {
        public string inputActionName;
        public bool preferComposited;

        [Space]
        public Image keyBindingImage;
        public TextMeshProUGUI keyDisplayText;

        private void OnEnable()
        {
            InputGlyphSystemManager.OnDeviceChangedCallback += UpdateInputGlyph;
        }

        private void OnDisable()
        {
            InputGlyphSystemManager.OnDeviceChangedCallback -= UpdateInputGlyph;
        }

        private void Start()
        {
            UpdateInputGlyph();
        }

        private void UpdateInputGlyph()
        {
            if (string.IsNullOrEmpty(inputActionName))
                return;
            
            if (!InputGlyphSystemManager.Get.TryGetInputActionGlyph(
                    inputActionName, preferComposited, out var prompts))
               return;

            var prompt = prompts.ElementAt(0);
            if (prompt == null)
                return;
            
            keyBindingImage.sprite = prompt.promptSprite;
            keyDisplayText.text = prompt.displayName;
        }
    }
}