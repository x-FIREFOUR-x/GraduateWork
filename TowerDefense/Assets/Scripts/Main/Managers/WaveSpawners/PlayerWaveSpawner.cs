using System.Collections;

using UnityEngine;

using TowerDefense.Main.UI.UnitMenu;


namespace TowerDefense.Main.Managers.WaveSpawners
{
    public class PlayerWaveSpawner : WaveSpawner
    {
        [Header("ShopMenu")]
        [SerializeField]
        private UnitShopMenu unitShopMenu;

        public override void Initialize(Transform spawn)
        {
            base.Initialize(spawn);
        }

        void Update()
        {
            if (!WaveFinished())
            {
                return;
            }
            else
            {
                if (AllCurrentWaveUnitsSpawned)
                {
                    OperationAfterFinishWave();
                    AllCurrentWaveUnitsSpawned = false;
                }
            }

            if (TimeToNextSpawn <= 0f)
            {
                StartCoroutine(SpawnWave());
                TimeToNextSpawn = TimeBetweenWaves;
            }
            TimeToNextSpawn -= Time.deltaTime;
            TimeToNextSpawn = Mathf.Clamp(TimeToNextSpawn, 0f, Mathf.Infinity);
        }

        private IEnumerator SpawnWave()
        {
            nextWave = unitShopMenu.TakeUnits();
            OperationPrevStartWave();

            for (int i = 0; i < nextWave.Count; i++)
            {
                SpawnUnit(nextWave[i]);
                yield return new WaitForSeconds(UnitSpawnInterval);
            }

            AllCurrentWaveUnitsSpawned = true;
        }
    }

}
