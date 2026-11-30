using UnityEngine;

using TowerDefense.Main.Units;


namespace TowerDefense.Main.Projectiles
{
    public class CatapultStone : Projectile
    {
        [field: SerializeField]
        public float ExplosionRadius { get; private set; } = 4f;
        public const float MinFlightTime = 0.1f;

        [SerializeField, Min(0.01f)]
        private float hitEffectRadius = 5f;

        [Header("Flight")]
        [SerializeField]
        private float arcHeightPerDistance = 0.3f;
        [SerializeField]
        private float minArcHeight = 2f;
        [SerializeField]
        private float tumbleSpeed = 400f;

        private Vector3 startPosition;
        private Vector3 aimPoint;
        private float arcHeight;
        private float flightTime;
        private float elapsed;
        private Vector3 tumbleAxis;
        private bool isLaunched;

        [Header("Components")]
        [SerializeField]
        private Transform graphic;


        public override void Seek(Unit target, bool aimAtGround)
        {
            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            Launch(target.AimPoint(aimAtGround), 0f);
        }

        public void Launch(Vector3 point, float timeSpent)
        {
            startPosition = transform.position;
            aimPoint = point;

            arcHeight = Mathf.Max(minArcHeight, HorizontalDistance(startPosition, aimPoint) * arcHeightPerDistance);
            flightTime = Mathf.Max(Vector3.Distance(startPosition, aimPoint) / Speed - timeSpent, MinFlightTime);
            elapsed = 0f;
            tumbleAxis = Random.onUnitSphere;
            isLaunched = true;
        }

        void Update()
        {
            if (!isLaunched)
                return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flightTime);

            transform.position = Vector3.Lerp(startPosition, aimPoint, t) + Vector3.up * (arcHeight * 4f * t * (1f - t));

            if (graphic != null)
                graphic.Rotate(tumbleAxis, tumbleSpeed * Time.deltaTime, Space.World);

            if (t >= 1f)
                HitTarget();
        }


        protected override void HitTarget()
        {
            GameObject effect = SpawnHitEffect(aimPoint, Quaternion.identity);
            effect.transform.localScale *= ExplosionRadius / hitEffectRadius;

            ExplodeDamage();

            Disappear();
        }

        private void ExplodeDamage()
        {
            Collider[] hitItems = Physics.OverlapSphere(aimPoint, ExplosionRadius);
            foreach (Collider hitItem in hitItems)
            {
                if (hitItem.tag != Unit.unitTag)
                    continue;

                Unit unit = hitItem.transform.GetComponent<Unit>();
                if (IsTargetable(unit))
                    unit.TakeDamage(Damage);
            }
        }

        private static float HorizontalDistance(Vector3 from, Vector3 to)
        {
            return new Vector2(to.x - from.x, to.z - from.z).magnitude;
        }
    }

}
