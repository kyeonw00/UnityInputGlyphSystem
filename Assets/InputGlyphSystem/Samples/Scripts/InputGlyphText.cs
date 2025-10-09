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
            textComponent.text = InputGlyphSystemManager.Get.TranslatePromptText(glyphText);
        }
    }
}