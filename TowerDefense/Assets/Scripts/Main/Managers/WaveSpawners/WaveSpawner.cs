using System;
using System.Collections.Generic;

using UnityEngine;

using TowerDefense.Storage;
using TowerDefense.Main.Units;
using TowerDefense.Main.Units.Squad;


namespace TowerDefense.Main.Managers.WaveSpawners
{
    public abstract class WaveSpawner: MonoBehaviour
    {
        protected UnitsStorage unitsStorage;

        [SerializeField]
        protected UnlockScheduleController unlockScheduleController;

        public Transform SpawnPoint { get; protected set; }
        [field: SerializeField]
        public float UnitSpawnInterval { get; private set; } = 0.5f;

        [SerializeField]
        private PauseBetweenWavesSettings pauseBetweenWavesSettings;
        public float TimeToNextSpawn { get; protected set; }
        public float TimeBetweenWaves { get; private set; }

        [SerializeField]
        private float healthUpgradeMultiplier = 1.25f;
        public float HealthMultiplier { get; private set; } = 1f;
        public int HealthUpgradeCount { get; private set; }

        public int WaveNumber { get; protected set; } = 1;
        public event Action<int> WaveNumberChanged;

        protected List<UnitType> nextWave;
        public IReadOnlyList<UnitType> LastWave => (IReadOnlyList<UnitType>)nextWave ?? Array.Empty<UnitType>();
        
        protected int countAllUnitsCurrentWave;
        protected int countSpawnedUnitsInThisWave;
        protected bool AllCurrentWaveUnitsSpawned;

        private readonly List<SquadLeader> squadLeadersAbleToRecruit = new();

        public virtual void Initialize(Transform spawn)
        {
            SpawnPoint = spawn;
            unitsStorage = Resources.Load<UnitsStorage>($"{nameof(UnitsStorage)}");

            countAllUnitsCurrentWave = 0;
            countSpawnedUnitsInThisWave = 0;
            AllCurrentWaveUnitsSpawned = false;

            if (pauseBetweenWavesSettings == null)
                pauseBetweenWavesSettings = Resources.Load<PauseBetweenWavesSettings>(nameof(PauseBetweenWavesSettings));
            if (pauseBetweenWavesSettings == null)
            {
                Debug.LogError($"{nameof(PauseBetweenWavesSettings)} is not found in Resources, pauses between waves are zero.");
                pauseBetweenWavesSettings = ScriptableObject.CreateInstance<PauseBetweenWavesSettings>();
            }

            StartPause();
        }

        private void StartPause()
        {
            TimeBetweenWaves = CalculatePauseSeconds();
            TimeToNextSpawn = TimeBetweenWaves;
        }

        private float CalculatePauseSeconds()
        {
            int attackerMoney = Economy.Instance != null ? Economy.Instance.AttackerMoney : 0;
            float pauseSeconds = pauseBetweenWavesSettings.MinPauseSeconds + pauseBetweenWavesSettings.PauseSecondsPer100AttackerMoney * attackerMoney / 100f;
            return Mathf.Clamp(pauseSeconds, pauseBetweenWavesSettings.MinPauseSeconds, pauseBetweenWavesSettings.MaxPauseSeconds);
        }


        public bool WaveFinished()
        {
            return countSpawnedUnitsInThisWave == countAllUnitsCurrentWave && GameObject.FindGameObjectsWithTag(Unit.unitTag).Length == 0;
        }

        protected void SpawnUnit(UnitType unitType)
        {
            countSpawnedUnitsInThisWave++;
            GameObject unitObject = Instantiate(unitsStorage.Units[(int)unitType], SpawnPoint.position, SpawnPoint.rotation);
            Unit unit = unitObject.GetComponent<Unit>();
            unit.ApplyHealthMultiplier(HealthMultiplier);

            RecruitToSquad(unit);

            if (unit is SquadLeader squadLeader)
                squadLeadersAbleToRecruit.Add(squadLeader);
        }

        private void RecruitToSquad(Unit unit)
        {
            squadLeadersAbleToRecruit.RemoveAll(squadLeader => !squadLeader.CanRecruit);

            foreach (SquadLeader squadLeader in squadLeadersAbleToRecruit)
            {
                if (squadLeader.TryRecruit(unit))
                    return;
            }
        }

        protected void OperationPrevStartWave()
        {
            countSpawnedUnitsInThisWave = 0;
            countAllUnitsCurrentWave = nextWave.Count;
            squadLeadersAbleToRecruit.Clear();
        }

        protected void OperationAfterFinishWave()
        {
            WaveNumber++;
            UpdateGameStats();

            if (Economy.Instance != null)
                Economy.Instance.OnWaveFinished(WaveNumber - 1, HealthUpgradeCount);

            StartPause();
            WaveNumberChanged?.Invoke(WaveNumber);
        }

        protected void UpdateGameStats()
        {
            if (WaveNumber % 5 == 0)
            {
                HealthMultiplier *= healthUpgradeMultiplier;
                HealthUpgradeCount++;
            }
        }
    }

}
