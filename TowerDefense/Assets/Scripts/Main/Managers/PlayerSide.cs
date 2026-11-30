using UnityEngine;


namespace TowerDefense.Main.Managers
{
    public class PlayerSide : MonoBehaviour
    {
        [field: SerializeField]
        public bool IsDefender { get; private set; } = true;
    }

}
