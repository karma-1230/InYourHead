// - ElectricTorchOnOff - Optimized for No-Battery Gameplay

using UnityEngine;

public class ElectricTorchOnOff : MonoBehaviour
{
    EmissionMaterialGlassTorchFadeOut _emissionMaterialFade;

    [Header("Key Bindings")]
    public string onOffLightKey = "F";
    private KeyCode _kCode;

    [Header("Light Settings")]
    public float intensityLight = 2.5F;
    private bool _flashLightOn = false;

    void Start()
    {
        // Locates the asset's glass-glow mesh component in the scene
        GameObject _scriptControllerEmissionFade = GameObject.Find("default");

        if (_scriptControllerEmissionFade != null)
        {
            _emissionMaterialFade = _scriptControllerEmissionFade.GetComponent<EmissionMaterialGlassTorchFadeOut>();
        }
        if (_scriptControllerEmissionFade == null)
        {
            Debug.Log("[Flashlight] Optional 'EmissionMaterialGlassTorchFadeOut' script not found.");
        }

        _kCode = (KeyCode)System.Enum.Parse(typeof(KeyCode), onOffLightKey);
    }

    void Update()
    {
        // Keep the asset's keyboard parsing engine intact
        if (System.Enum.TryParse(onOffLightKey, out _kCode))
        {
            _kCode = (KeyCode)System.Enum.Parse(typeof(KeyCode), onOffLightKey);
        }

        // Run standard continuous light processing
        HandleFlashlightLogic();
    }

    void InputKey()
    {
        if (Input.GetKeyDown(_kCode))
        {
            _flashLightOn = !_flashLightOn;
        }
    }

    void HandleFlashlightLogic()
    {
        Light lightSource = GetComponent<Light>();
        if (lightSource == null) lightSource = GetComponentInChildren<Light>();

        if (_flashLightOn)
        {
            if (lightSource != null) lightSource.intensity = intensityLight;
            if (_emissionMaterialFade != null) _emissionMaterialFade.OnEmission();
        }
        else
        {
            if (lightSource != null) lightSource.intensity = 0.0f;
            if (_emissionMaterialFade != null) _emissionMaterialFade.OffEmission();
        }

        InputKey();
    }
}