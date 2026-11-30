using UnityEngine;

using TowerDefense.Storage;
using TowerDefense.Main.Map.Tile;
using TowerDefense.Main.Towers;
using TowerDefense.Main.UI.TowerMenu;


namespace TowerDefense.Main.Managers.TowerBuilders
{
    public class TowerBuildManager : TowerBuilder
    {
        public static TowerBuildManager instance;

        private Tower chosenTower;
        private ClickableTowerTile chosenTowerTile;

        private TowersStorage towersStorage;


        [SerializeField]
        private TowerSellMenu towerSeller;
        [SerializeField]
        private TowerShopMenu towerShop;

        [Header("Effect")]
        [SerializeField]
        private GameObject effectBuildingPrefab;
        [SerializeField]
        private float timeEffectBuilding;


        private void Awake()
        {
            chosenTower = null;
            if (instance == null)
            {
                instance = this;
            }

            towersStorage = Resources.Load<TowersStorage>($"{nameof(TowersStorage)}");
        }

        public GameObject GetTowerPrefab(TowerType towerType)
        {
            return towersStorage.Towers[(int)towerType].gameObject;
        }

        public Tower GetChosenTower()
        {
            return chosenTower;
        }

        public void SetChosenTower(GameObject tower)
        {
            chosenTower = tower.GetComponent<Tower>();
            SetChosenTowerTile(null);

            towerSeller.Hide();
        }


        public void CloseOrOpenTowerSellerForTowerTile(ClickableTowerTile towerTile)
        {
            if (chosenTowerTile == towerTile)
            {
                towerSeller.Close();
            }
            else
            {
                SetChosenTowerTile(towerTile);
                chosenTower = null;

                towerSeller.ActiveSellMenu(
                    chosenTowerTile.GetTowerBuildPosition(),
                    Economy.Instance.GetTowerSellPrice(chosenTowerTile.Tower.GetComponent<Tower>().Price));
            }
        }

        public void DisetChosenTowerTile()
        {
            SetChosenTowerTile(null);
        }

        private void SetChosenTowerTile(ClickableTowerTile towerTile)
        {
            if (chosenTowerTile != null)
                chosenTowerTile.HideTowerRange();

            chosenTowerTile = towerTile;

            if (chosenTowerTile != null)
                chosenTowerTile.ShowTowerRange();
        }

        public void DisetChosenTower()
        {
            chosenTower = null;
            towerShop.AllComponentSetNotSelected();
        }

        public bool CanBuild()
        {
            return chosenTower != null && Economy.Instance.CanBuyTower(chosenTower.Price);
        }


        public void BuildTower(TowerTile tile)
        {
            if (!Economy.Instance.TryBuyTower(chosenTower.Price))
                return;

            GameObject tower = Instantiate(chosenTower.gameObject, tile.GetTowerBuildPosition(), tile.transform.rotation);
            tile.Tower = tower;

            GameObject effect = Instantiate(effectBuildingPrefab, tile.GetTowerBuildPosition(), tile.transform.rotation);
            Destroy(effect, timeEffectBuilding);
        }

        public void DestroyTower()
        {
            Economy.Instance.SellTower(chosenTowerTile.Tower.GetComponent<Tower>().Price);
            Destroy(chosenTowerTile.Tower);
            SetChosenTowerTile(null);
            towerShop.AllComponentSetNotSelected();
        }

        public float GetShootRangeChosenTower()
        {
            return chosenTower != null ? chosenTower.ShootRange : 0;
        }
    }

}