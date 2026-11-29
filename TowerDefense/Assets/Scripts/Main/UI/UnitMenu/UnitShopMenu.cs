using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TowerDefense.Main.Managers;
using TowerDefense.Main.Units;


namespace TowerDefense.Main.UI.UnitMenu
{
    public class UnitShopMenu : MonoBehaviour
    {
        [SerializeField]
        private List<UnitShopComponent> UnitShopComponents;


        [Header("Expand")]
        [SerializeField]
        private Image iconExpand;
        [SerializeField]
        private GridLayoutGroup gridLayout;
        [SerializeField]
        private List<RectTransform> expandedRects;
        [SerializeField]
        private Sprite spriteCollapsed;
        [SerializeField]
        private Sprite spriteExpanded;

        private bool isExpanded = false;


        private List<UnitType> units = new List<UnitType>();

        public static string currencySymbol = "$";


        [Header("Unlock Schedule")]
        [SerializeField]
        private bool usingUnlockSchedule = true;
        [SerializeField]
        private UnlockScheduleController unlockScheduleController;


        void Start()
        {
            foreach (var unitShopComponent in UnitShopComponents)
            {
                unitShopComponent.Initialize();
            }

            gridLayout.constraintCount = 1;
            iconExpand.sprite = spriteCollapsed;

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
            foreach (var unitShopComponent in UnitShopComponents)
            {
                UnitType unit = unitShopComponent.UnitType;
                bool isLocked = unlockScheduleController != null && !unlockScheduleController.IsUnlocked(unit);
                unitShopComponent.ApplyLockState(isLocked, unlockScheduleController != null ? unlockScheduleController.GetWaveNumberForUnlock(unit) : null);
            }
        }

        public void SwitchExpand()
        {
            isExpanded = !isExpanded;

            float delta = gridLayout.cellSize.x + gridLayout.spacing.x;
            if (!isExpanded)
                delta = -delta;

            foreach (var rect in expandedRects)
            {
                rect.sizeDelta += new Vector2(delta, 0);
                rect.anchoredPosition += new Vector2(delta * (rect.pivot.x - rect.anchorMin.x), 0);
            }

            gridLayout.constraintCount = isExpanded ? 2 : 1;
            iconExpand.sprite = isExpanded ? spriteExpanded : spriteCollapsed;
        }

        public bool AddUnit(UnitType unit, int price, int countAddUnits = 1)
        {
            if (PlayerStats.GetPlayerMoney() < price * countAddUnits)
                return false;

            for (int i = 0; i < countAddUnits; i++)
            {
                units.Add(unit);
                PlayerStats.AddPlayerMoney(-price);
            }

            return true;
        }

        public bool SubUnit(UnitType unit, int price, int countExistUnits, int countSubUnits = 1)
        {
            if (countExistUnits < countSubUnits)
                return false;

            for (int i = 0; i < countSubUnits; i++)
            {
                units.RemoveAt(units.LastIndexOf(unit));
                PlayerStats.AddPlayerMoney(price);
            }

            return true;
        }

        public List<UnitType> TakeUnits()
        {
            List<UnitType> takedUnits = units.GetRange(0, units.Count);
            units = new List<UnitType>();

            foreach (var unitShopComponent in UnitShopComponents)
            {
                unitShopComponent.ClearCount();
            }

            return takedUnits;
        }
    }

}
