using UnityEngine;
using ErbilRacing.Vehicle;

namespace ErbilRacing.UI
{
    public class MobileSettingsManager : MonoBehaviour
    {
        [Header("Audio")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        public bool kurdishRadioEnabled = true;

        private void Start()
        {
            ApplySavedSettings();
        }

        // 0 = Low, 1 = Medium, 2 = High, 3 = Ultra
        public void SetGraphicsQuality(int qualityIndex)
        {
            QualitySettings.SetQualityLevel(qualityIndex, true);
            PlayerPrefs.SetInt("GraphicsQuality", qualityIndex);
            PlayerPrefs.Save();
        }

        // 30, 60, 120 FPS
        public void SetTargetFPS(int fps)
        {
            Application.targetFrameRate = fps;
            PlayerPrefs.SetInt("TargetFPS", fps);
            PlayerPrefs.Save();
        }

        // 0 = TouchButtons, 1 = SteeringWheel, 2 = GyroscopeTilt
        public void SetControlStyle(int styleIndex)
        {
            PlayerPrefs.SetInt("ControlStyle", styleIndex);
            PlayerPrefs.Save();

            MobileCarController car = FindFirstObjectByType<MobileCarController>();
            if (car != null)
            {
                car.controlStyle = (MobileControlStyle)styleIndex;
            }
        }

        public void SetVolume(float volume)
        {
            masterVolume = volume;
            AudioListener.volume = masterVolume;
            PlayerPrefs.SetFloat("MasterVolume", masterVolume);
            PlayerPrefs.Save();
        }

        public void ApplySavedSettings()
        {
            SetGraphicsQuality(PlayerPrefs.GetInt("GraphicsQuality", 2));
            SetTargetFPS(PlayerPrefs.GetInt("TargetFPS", 60));
            SetVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
        }
    }
}
