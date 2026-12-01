using System.Linq;

using UnityEngine;

using TowerDefense.Main.Map.Buildings;
using TowerDefense.Storage;


namespace TowerDefense.Main.Managers
{
    public class Economy : MonoBehaviour
    {
        public static Economy Instance { get; private set; }

        [SerializeField]
        private EconomySettings economySettings;
        [SerializeField]
        private UnlockScheduleController unlockScheduleController;
        [SerializeField]
        private PlayerSide playerSide;
        [SerializeField]
        private EndBuilding endBuilding;

        public int DefenderMoney { get; private set; }
        public int MoneySpentOnTowers { get; private set; }
        public int AttackerMoney { get; private set; }
        public float AttackerBudgetMultiplier { get; private set; } = 1f;

        public int PlayerMoney => playerSide != null && playerSide.IsDefender ? DefenderMoney : AttackerMoney;

        private int unitsFinishedInWave;
        private int castleDamageInWave;
        private int lastFinishedWaveNumber;
        private int lastHealthUpgradeCount;


        private void Awake()
        {
            Instance = this;

            if (playerSide == null && !TryGetComponent(out playerSide))
                playerSide = FindAnyObjectByType<PlayerSide>();

            if (economySettings == null)
                economySettings = Resources.Load<EconomySettings>(nameof(EconomySettings));
            if (economySettings == null)
            {
                Debug.LogError($"{nameof(EconomySettings)} is not found in Resources, all economy values are zero.");
                economySettings = ScriptableObject.CreateInstance<EconomySettings>();
            }

            DefenderMoney = economySettings.StartDefenderMoney + ExtraIncome(1);
        }

        private void Start()
        {
            if (unlockScheduleController == null)
                unlockScheduleController = FindAnyObjectByType<UnlockScheduleController>();

            AttackerMoney = FirstWaveBudget();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool CanBuyTower(int price) => DefenderMoney >= price;

        public bool TryBuyTower(int price)
        {
            if (!CanBuyTower(price))
                return false;

            DefenderMoney -= price;
            MoneySpentOnTowers += price;
            return true;
        }

        public int GetTowerSellPrice(int price) => Mathf.RoundToInt(price * economySettings.TowerSellPriceShare);

        public void SellTower(int price)
        {
            DefenderMoney += GetTowerSellPrice(price);
        }

        public bool TryBuyUnits(int price, int count)
        {
            int cost = price * count;
            if (AttackerMoney < cost)
                return false;

            AttackerMoney -= cost;
            return true;
        }

        public void CancelUnitsPurchase(int price, int count)
        {
            AttackerMoney += price * count;
        }

        public void ReportUnitFinished(int castleDamage)
        {
            unitsFinishedInWave++;
            castleDamageInWave += castleDamage;
        }

        public void OnWaveFinished(int finishedWaveNumber, int healthUpgradeCount)
        {
            DefenderMoney += Income(finishedWaveNumber, healthUpgradeCount) + ExtraIncome(finishedWaveNumber + 1);
            AttackerBudgetMultiplier = economySettings.AdjustBudgetByWaveResult ? NextBudgetMultiplier() : 1f;
            AttackerMoney = Mathf.RoundToInt((DefenderMoney + MoneySpentOnTowers) * economySettings.AttackerBudgetShareOfDefence * AttackerBudgetMultiplier);

            Debug.Log($"Economy after wave {finishedWaveNumber}: defender {DefenderMoney}, spent on towers {MoneySpentOnTowers}, attacker budget {AttackerMoney}, attacker budget multiplier {AttackerBudgetMultiplier:0.00}");

            unitsFinishedInWave = 0;
            castleDamageInWave = 0;
            lastFinishedWaveNumber = finishedWaveNumber;
            lastHealthUpgradeCount = healthUpgradeCount;
        }

        public int AttackerBudgetAfterWaves(int forecastWaveCount)
        {
            if (forecastWaveCount <= 0)
                return AttackerMoney;

            int futureDefenceCapital = DefenderMoney + MoneySpentOnTowers;
            int lastForecastWaveNumber = lastFinishedWaveNumber + forecastWaveCount;
            for (int futureWaveNumber = lastFinishedWaveNumber + 1; futureWaveNumber <= lastForecastWaveNumber; futureWaveNumber++) 
            {
                futureDefenceCapital += Income(futureWaveNumber, lastHealthUpgradeCount) + ExtraIncome(futureWaveNumber + 1);
            }

            return Mathf.RoundToInt(futureDefenceCapital * economySettings.AttackerBudgetShareOfDefence * AttackerBudgetMultiplier);
        }

        private int FirstWaveBudget()
        {
            if (unlockScheduleController == null)
                return 0;

            int[] prices = unlockScheduleController.UnlockedUnits
                .Where(unit => unlockScheduleController.UnitPrices.ContainsKey(unit))
                .Select(unit => unlockScheduleController.UnitPrices[unit])
                .ToArray();
            return prices.Length == 0 ? 0 : economySettings.FirstWaveUnitCount * prices.Min();
        }

        private int Income(int finishedWaveNumber, int healthUpgradeCount)
        {
            float income = economySettings.BaseIncome + economySettings.IncomeGrowthPerWave * (finishedWaveNumber - 1);
            return Mathf.RoundToInt(income * Mathf.Pow(economySettings.IncomeMultiplierPerHealthUpgrade, healthUpgradeCount));
        }

        private int ExtraIncome(int waveNumber)
        {
            if (economySettings.ExtraIncomeByWave == null)
                return 0;

            return economySettings.ExtraIncomeByWave
                .Where(extraIncome => extraIncome.WaveNumber == waveNumber)
                .Sum(extraIncome => extraIncome.Money);
        }

        private float NextBudgetMultiplier()
        {
            if (unitsFinishedInWave == 0)
                return AttackerBudgetMultiplier;

            float next = castleDamageInWave == 0
                ? AttackerBudgetMultiplier + economySettings.BudgetMultiplierIncreaseAfterCleanWave
                : AttackerBudgetMultiplier - economySettings.BudgetMultiplierDecreasePerCastleHealthLost * CastleLostShare();
            return Mathf.Clamp(next, economySettings.MinBudgetMultiplier, economySettings.MaxBudgetMultiplier);
        }

        private float CastleLostShare()
        {
            if (endBuilding == null)
                endBuilding = FindAnyObjectByType<EndBuilding>();
            if (endBuilding == null || endBuilding.MaxHealth <= 0)
                return 0f;

            return Mathf.Min(1f, (float)castleDamageInWave / endBuilding.MaxHealth);
        }
    }
}
