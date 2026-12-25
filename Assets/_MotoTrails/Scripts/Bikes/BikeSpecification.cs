using UnityEngine;

namespace MotoTrails.Bikes
{
    [CreateAssetMenu(fileName = "BikeSpecification", menuName = "Moto Trails/Bikes/Bike Specification")]
    public sealed class BikeSpecification : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string bikeName = "New Motorcycle";

        [Header("Performance")]
        [Min(1f)] [SerializeField] private float topSpeedKph = 120f;
        [Min(0f)] [SerializeField] private float acceleration = 6f;
        [Min(0f)] [SerializeField] private float braking = 12f;
        [Min(1f)] [SerializeField] private float steeringDegreesPerSecond = 85f;

        [Header("Handling")]
        [Range(5f, 55f)] [SerializeField] private float maximumVisualLeanAngle = 32f;
        [Min(0.1f)] [SerializeField] private float visualLeanSpeed = 7f;
        [Min(1f)] [SerializeField] private float massKg = 180f;

        public string BikeName => bikeName;
        public float TopSpeedKph => topSpeedKph;
        public float Acceleration => acceleration;
        public float Braking => braking;
        public float SteeringDegreesPerSecond => steeringDegreesPerSecond;
        public float MaximumVisualLeanAngle => maximumVisualLeanAngle;
        public float VisualLeanSpeed => visualLeanSpeed;
        public float MassKg => massKg;

        private void OnValidate()
        {
            topSpeedKph = Mathf.Max(1f, topSpeedKph);
            acceleration = Mathf.Max(0f, acceleration);
            braking = Mathf.Max(0f, braking);
            steeringDegreesPerSecond = Mathf.Max(1f, steeringDegreesPerSecond);
            massKg = Mathf.Max(1f, massKg);
        }
    }
}
