using System;
using TMPro;
using UnityEngine;

namespace InputGlyphSystem
{
    public class DeviceNameViewer : MonoBehaviour
    {
        public TextMeshProUGUI deviceNameText;

        private void OnEnable()
        {
            InputGlyphSystemManager.OnDeviceChangedCallback += UpdateDeviceName;
            
            UpdateDeviceName();
        }

        private void OnDisable()
        {
            InputGlyphSystemManager.OnDeviceChangedCallback -= UpdateDeviceName;
        }

        private void UpdateDeviceName()
        {
            deviceNameText.text = InputGlyphSystemManager.Get.CurrentControlScheme;
        }
    }
}