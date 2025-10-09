using System;
using System.Text;
using TMPro;
using UnityEngine;

namespace InputGlyphSystem
{
    public class InputGlyphText : MonoBehaviour
    {
        [TextArea] public string glyphText;
        public TextMeshProUGUI textComponent;

        private void OnEnable()
        {
            InputGlyphSystemManager.OnDeviceChangedCallback += UpdateGlyphText;
            
            UpdateGlyphText();
        }

        private void OnDisable()
        {
            InputGlyphSystemManager.OnDeviceChangedCallback -= UpdateGlyphText;
        }

        private void UpdateGlyphText()
        {
            textComponent.text = InputGlyphSystemManager.Get.TryTranslatePromptText(glyphText, out var translatedStr)
                ? translatedStr
                : string.Empty;
        }
    }
}