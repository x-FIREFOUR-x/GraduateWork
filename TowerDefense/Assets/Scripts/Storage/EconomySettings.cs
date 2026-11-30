using System.Collections.Generic;

using UnityEngine;


namespace TowerDefense.Storage
{
    [CreateAssetMenu(fileName = "EconomySettings", menuName = "Storage/EconomySettings")]
    public class EconomySettings : ScriptableObject
    {
        [field: Header("Start")]
        [field: SerializeField, Min(0)] public int StartDefenderMoney { get; private set; }
        [field: SerializeField, Min(0)] public int FirstWaveUnitCount { get; private set; }

        [field: Header("Defender Income")]
        [field: SerializeField, Min(0)] public int BaseIncome { get; private set; }
        [field: SerializeField, Min(0)] public int IncomeGrowthPerWave { get; private set; }
        [field: SerializeField, Min(1f)] public float IncomeMultiplierPerHealthUpgrade { get; private set; }
        [field: SerializeField] public List<WaveExtraIncome> ExtraIncomeByWave { get; private set; }

        [field: Header("Attacker Budget")]
        [field: SerializeField, Min(0f)] public float AttackerBudgetShareOfDefence { get; private set; }

        [field: Header("Attacker Budget Adjustment")]
        [field: SerializeField] public bool AdjustBudgetByWaveResult { get; private set; }
        [field: SerializeField, Min(0f)] public float BudgetMultiplierIncreaseAfterCleanWave { get; private set; }
        [field: SerializeField, Min(0f)] public float BudgetMultiplierDecreasePerCastleHealthLost { get; private set; }
        [field: SerializeField, Min(0f)] public float MinBudgetMultiplier { get; private set; }
        [field: SerializeField, Min(0f)] public float MaxBudgetMultiplier { get; private set; }

        [field: Header("Selling")]
        [field: SerializeField, Range(0f, 1f)] public float TowerSellPriceShare { get; private set; }
    }
}
