using System.Collections.Generic;
using UnityEngine;

namespace ErbilRacing.Economy
{
    [System.Serializable]
    public class CarItem
    {
        public string carID;
        public string displayName;
        public int price;
        public int engineLevel = 1;
    }

    public class GarageAndEconomyManager : MonoBehaviour
    {
        public static GarageAndEconomyManager Instance;

        public int playerCash = 15000;
        public int highestUnlockedStage = 1;
        public string selectedCarID = "LandCruiser_2024";
        public List<string> ownedCarIDs = new List<string> { "LandCruiser_2024" };

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadProgress();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void AddCash(int amount)
        {
            playerCash += amount;
            SaveProgress();
        }

        public bool BuyCar(string carID, int price)
        {
            if (playerCash >= price && !ownedCarIDs.Contains(carID))
            {
                playerCash -= price;
                ownedCarIDs.Add(carID);
                selectedCarID = carID;
                SaveProgress();
                return true;
            }
            return false;
        }

        public bool UpgradeEngine(string carID, int upgradeCost)
        {
            if (playerCash >= upgradeCost && ownedCarIDs.Contains(carID))
            {
                playerCash -= upgradeCost;
                int currentLvl = PlayerPrefs.GetInt($"EngineLvl_{carID}", 1);
                PlayerPrefs.SetInt($"EngineLvl_{carID}", currentLvl + 1);
                SaveProgress();
                return true;
            }
            return false;
        }

        public void UnlockNextStage(int nextStage)
        {
            if (nextStage > highestUnlockedStage)
            {
                highestUnlockedStage = nextStage;
                SaveProgress();
            }
        }

        public void SaveProgress()
        {
            PlayerPrefs.SetInt("PlayerCash", playerCash);
            PlayerPrefs.SetInt("HighestStage", highestUnlockedStage);
            PlayerPrefs.SetString("SelectedCar", selectedCarID);
            PlayerPrefs.SetString("OwnedCars", string.Join(",", ownedCarIDs));
            PlayerPrefs.Save();
        }

        public void LoadProgress()
        {
            playerCash = PlayerPrefs.GetInt("PlayerCash", 15000);
            highestUnlockedStage = PlayerPrefs.GetInt("HighestStage", 1);
            selectedCarID = PlayerPrefs.GetString("SelectedCar", "LandCruiser_2024");

            string savedCars = PlayerPrefs.GetString("OwnedCars", "LandCruiser_2024");
            ownedCarIDs = new List<string>(savedCars.Split(','));
        }
    }
}
