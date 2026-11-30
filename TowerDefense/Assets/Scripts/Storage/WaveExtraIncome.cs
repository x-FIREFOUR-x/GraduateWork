using System;

using UnityEngine;


namespace TowerDefense.Storage
{
    [Serializable]
    public struct WaveExtraIncome
    {
        [field: SerializeField, Min(1)] public int WaveNumber { get; private set; }
        [field: SerializeField, Min(0)] public int Money { get; private set; }
    }
}
