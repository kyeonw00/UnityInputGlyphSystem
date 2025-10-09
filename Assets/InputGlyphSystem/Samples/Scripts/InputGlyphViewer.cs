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
        public string actionMapName;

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
            if (string.IsNullOrEmpty(inputActionName) ||
                !InputGlyphSystemManager.Get.TryGetInputActionGlyph(inputActionName, out var prompts, actionMapName))
            {
                SetVisibleState(false);
                return;
            }

            SetVisibleState(true);

            var prompt = prompts.ElementAt(0);
            keyBindingImage.sprite = prompt.promptSprite;
            keyDisplayText.text = prompt.displayName;
        }

        private void SetVisibleState(bool visible)
        {
            keyBindingImage.gameObject.SetActive(visible);
            keyDisplayText.gameObject.SetActive(visible);
        }
    }
}