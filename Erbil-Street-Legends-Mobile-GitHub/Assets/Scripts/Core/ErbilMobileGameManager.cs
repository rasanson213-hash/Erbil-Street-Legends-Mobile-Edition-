using UnityEngine;
using UnityEngine.SceneManagement;

namespace ErbilRacing.Core
{
    public enum GameModeType
    {
        FreeRoam,       // گەڕانی ئازاد لە هەولێر
        OfflineRace,    // پێشبڕکێی ئۆفلاین لەگەڵ AI
        OnlineRace,     // پێشبڕکێی ئۆنلاین
        DriftChallenge, // چالنجی دریفت
        CareerStage     // مەرحەلەکان
    }

    public enum ErbilDistrict
    {
        CitadelCenter,  // قەڵای هەولێر و ناوەندی شار
        Street100m,     // شەقامی ١٠٠ مەتری
        SamiPark,       // پارکی سامی عەبدولڕەحمان
        ShaqlawaRoad    // ڕێگای شەقڵاوە و کۆڕەک
    }

    public class ErbilMobileGameManager : MonoBehaviour
    {
        public static ErbilMobileGameManager Instance;

        [Header("Game State")]
        public GameModeType currentMode = GameModeType.FreeRoam;
        public ErbilDistrict currentDistrict = ErbilDistrict.CitadelCenter;
        public int currentStageIndex = 1;

        [Header("Match Metrics")]
        public float driftPoints = 0f;
        public float raceTimer = 0f;
        public bool isMatchActive = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if (isMatchActive)
            {
                raceTimer += Time.deltaTime;
            }
        }

        public void StartGameMode(GameModeType selectedMode, ErbilDistrict district)
        {
            currentMode = selectedMode;
            currentDistrict = district;
            driftPoints = 0f;
            raceTimer = 0f;
            isMatchActive = true;

            switch (currentMode)
            {
                case GameModeType.FreeRoam:
                    Debug.Log("گەڕانی ئازاد لە شاری هەولێر دەستیپێکرد");
                    break;
                case GameModeType.OfflineRace:
                    Debug.Log("پێشبڕکێی ئۆفلاین لەگەڵ AI دەستیپێکرد");
                    break;
                case GameModeType.OnlineRace:
                    Debug.Log("پەیوەندی کردن بە سێرڤەری ئۆنلاینی هەولێر...");
                    break;
                case GameModeType.DriftChallenge:
                    Debug.Log("چالنجی دریفت دەستیپێکرد");
                    break;
                case GameModeType.CareerStage:
                    Debug.Log($"مەرحەلەی ژمارە {currentStageIndex} دەستیپێکرد");
                    break;
            }
        }

        public void FinishMatch(int playerRank)
        {
            isMatchActive = false;
            int cashEarned = 2000;

            if (playerRank == 1) cashEarned += 5000;
            else if (playerRank == 2) cashEarned += 2500;

            cashEarned += Mathf.RoundToInt(driftPoints * 0.25f);

            Economy.GarageAndEconomyManager.Instance.AddCash(cashEarned);

            if (currentMode == GameModeType.CareerStage && playerRank <= 3)
            {
                Economy.GarageAndEconomyManager.Instance.UnlockNextStage(currentStageIndex + 1);
            }

            Debug.Log($"یاری تەواو بوو! بڕی ${cashEarned} کۆکرایەوە.");
        }
    }
}
