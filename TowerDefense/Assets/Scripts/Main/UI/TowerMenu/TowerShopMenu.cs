using System.Collections.Generic;

using UnityEngine;

using TowerDefense.Main.Managers;
using TowerDefense.Main.Managers.TowerBuilders;
using TowerDefense.Main.Towers;
using TowerDefense.Storage;


namespace TowerDefense.Main.UI.TowerMenu
{
    public class TowerShopMenu : MonoBehaviour
    {
        [SerializeField]
        private List<TowerShopComponent> towerShopComponents;

        [Header("Unlock Schedule")]
        [SerializeField]
        private bool usingUnlockSchedule = true;
        [SerializeField]
        private UnlockScheduleController unlockScheduleController;

        private TowerBuildManager towerBuildManager;

        public static string currencySymbol = "$";


        void Start()
        {
            towerBuildManager = TowerBuildManager.instance;

            MapSizeParamsStorage mapSizeParams = Resources.Load<MapSizeParamsStorage>($"{nameof(MapSizeParamsStorage)}");
            float unitSizeTile = mapSizeParams.OffsetTile.x + mapSizeParams.SizeTile.x;
            foreach (var towerShopComponent in towerShopComponents)
            {
                TowerType towerType = towerShopComponent.TowerType;
                towerShopComponent.Initialize(towerBuildManager.GetTowerPrefab(towerType).GetComponent<Tower>().Price, unitSizeTile);
                towerShopComponent.ButtonSelect.onClick.AddListener(() => ChooseTower(towerType));
            }

            if (!usingUnlockSchedule)
                return;

            if (unlockScheduleController == null)
                unlockScheduleController = FindAnyObjectByType<UnlockScheduleController>();
            if (unlockScheduleController != null)
                unlockScheduleController.NewTypesUnlocked += RefreshLocks;
            RefreshLocks();
        }

        private void OnDestroy()
        {
            if (unlockScheduleController != null)
                unlockScheduleController.NewTypesUnlocked -= RefreshLocks;
        }

        private void RefreshLocks()
        {
            foreach (var towerShopComponent in towerShopComponents)
            {
                TowerType towerType = towerShopComponent.TowerType;
                bool isLocked = unlockScheduleController != null && !unlockScheduleController.IsUnlocked(towerType);
                towerShopComponent.ApplyLockState(isLocked, unlockScheduleController != null ? unlockScheduleController.GetWaveNumberForUnlock(towerType) : null);
            }
        }

        public void ChooseTower(TowerType towerType)
        {
            TowerShopComponent chosenComponent = towerShopComponents.Find(towerShopComponent => towerShopComponent.TowerType == towerType);
            if (chosenComponent == null)
                return;

            if (chosenComponent.IsSelected)
            {
                towerBuildManager.DisetChosenTower();
                return;
            }

            towerBuildManager.SetChosenTower(towerBuildManager.GetTowerPrefab(towerType));

            AllComponentSetNotSelected();
            chosenComponent.SetComponentSelected(true);
        }

        public void AllComponentSetNotSelected()
        {
            foreach (var shopComponent in towerShopComponents)
            {
                shopComponent.SetComponentSelected(false);
            }
        }
    }

}
