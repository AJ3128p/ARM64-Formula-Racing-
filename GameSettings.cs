using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Basic in-game settings: master volume, graphics quality, steering sensitivity,
/// and camera shake. Connect the public UI controls in the Inspector.
/// </summary>
public class GameSettings : MonoBehaviour
{
    [Header("UI Controls (optional)")]
    public Slider volumeSlider;
    public Slider steeringSlider;
    public Dropdown graphicsDropdown;
    public Toggle cameraShakeToggle;
    public Text volumeValueLabel;
    public Text steeringValueLabel;

    public static float SteeringSensitivity { get; private set; } = 1f;
    public static bool CameraShakeEnabled { get; private set; } = true;

    private const string VolumeKey = "settings.volume";
    private const string SteeringKey = "settings.steering";
    private const string QualityKey = "settings.quality";
    private const string ShakeKey = "settings.cameraShake";

    private void Start()
    {
        float volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        float steering = PlayerPrefs.GetFloat(SteeringKey, 1f);
        int quality = PlayerPrefs.GetInt(QualityKey, Mathf.Max(0, QualitySettings.GetQualityLevel()));
        CameraShakeEnabled = PlayerPrefs.GetInt(ShakeKey, 1) == 1;
        SteeringSensitivity = steering;

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (steeringSlider != null)
        {
            steeringSlider.minValue = 0.5f;
            steeringSlider.maxValue = 2f;
            steeringSlider.value = steering;
            steeringSlider.onValueChanged.AddListener(SetSteeringSensitivity);
        }

        if (graphicsDropdown != null)
        {
            graphicsDropdown.ClearOptions();
            graphicsDropdown.AddOptions(new System.Collections.Generic.List<string>
                { "Low", "Medium", "High" });
            graphicsDropdown.value = Mathf.Clamp(quality, 0, 2);
            graphicsDropdown.onValueChanged.AddListener(SetGraphicsQuality);
        }

        if (cameraShakeToggle != null)
        {
            cameraShakeToggle.isOn = CameraShakeEnabled;
            cameraShakeToggle.onValueChanged.AddListener(SetCameraShake);
        }

        UpdateLabels();
        ApplyVolume(volume);
        ApplyGraphics(Mathf.Clamp(quality, 0, 2));
    }

    public void SetVolume(float value)
    {
        ApplyVolume(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
        UpdateLabels();
        PlayerPrefs.Save();
    }

    public void SetSteeringSensitivity(float value)
    {
        SteeringSensitivity = value;
        PlayerPrefs.SetFloat(SteeringKey, value);
        UpdateLabels();
        PlayerPrefs.Save();
    }

    public void SetGraphicsQuality(int index)
    {
        ApplyGraphics(index);
        PlayerPrefs.SetInt(QualityKey, index);
        PlayerPrefs.Save();
    }

    public void SetCameraShake(bool enabled)
    {
        CameraShakeEnabled = enabled;
        PlayerPrefs.SetInt(ShakeKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ResetSettings()
    {
        PlayerPrefs.DeleteKey(VolumeKey);
        PlayerPrefs.DeleteKey(SteeringKey);
        PlayerPrefs.DeleteKey(QualityKey);
        PlayerPrefs.DeleteKey(ShakeKey);
        PlayerPrefs.Save();
        if (volumeSlider != null) volumeSlider.value = 0.8f;
        if (steeringSlider != null) steeringSlider.value = 1f;
        if (graphicsDropdown != null) graphicsDropdown.value = 1;
        if (cameraShakeToggle != null) cameraShakeToggle.isOn = true;
        SetVolume(0.8f);
        SetSteeringSensitivity(1f);
        SetGraphicsQuality(1);
        SetCameraShake(true);
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
    }

    private void ApplyGraphics(int index)
    {
        QualitySettings.SetQualityLevel(Mathf.Clamp(index, 0, 2), true);
        Application.targetFrameRate = index == 0 ? 30 : 60;
    }

    private void UpdateLabels()
    {
        if (volumeValueLabel != null && volumeSlider != null)
            volumeValueLabel.text = Mathf.RoundToInt(volumeSlider.value * 100f) + "%";
        if (steeringValueLabel != null && steeringSlider != null)
            steeringValueLabel.text = steeringSlider.value.ToString("0.0") + "x";
    }
}
