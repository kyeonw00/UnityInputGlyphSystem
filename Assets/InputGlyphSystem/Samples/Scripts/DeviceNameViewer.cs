using InputGlyphSystem;
using TMPro;
using UnityEngine;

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
        Debug.Log($"[InputGlyphSystem] Device Changed to {InputGlyphSystemManager.Get.CurrentControlScheme}!");
            
        deviceNameText.text = InputGlyphSystemManager.Get.CurrentControlScheme;
    }
}