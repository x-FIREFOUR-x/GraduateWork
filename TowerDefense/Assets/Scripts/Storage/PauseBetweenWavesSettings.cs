using UnityEngine;


namespace TowerDefense.Storage
{
    [CreateAssetMenu(fileName = "PauseBetweenWavesSettings", menuName = "Storage/PauseBetweenWavesSettings")]
    public class PauseBetweenWavesSettings : ScriptableObject
    {
        [field: SerializeField, Min(0f)] public float MinPauseSeconds { get; private set; }
        [field: SerializeField, Min(0f)] public float PauseSecondsPer100AttackerMoney { get; private set; }
        [field: SerializeField, Min(0f)] public float MaxPauseSeconds { get; private set; }
    }
}
