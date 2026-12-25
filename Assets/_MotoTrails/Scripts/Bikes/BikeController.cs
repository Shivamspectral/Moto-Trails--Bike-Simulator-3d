using UnityEngine;

namespace MotoTrails.Bikes
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class BikeController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private BikeSpecification specification;
        [SerializeField] private BikeInputReader input;

        [Header("Visuals")]
        [Tooltip("Assign the motorcycle mesh root. Leave empty to disable visual leaning.")]
        [SerializeField] private Transform visualRoot;

        [Header("Ground Detection")]
        [Tooltip("Place this near the bottom of the motorcycle. If empty, the Rigidbody centre is used.")]
        [SerializeField] private Transform groundProbe;
        [SerializeField] private LayerMask groundLayers = ~0;
        [Min(0.1f)] [SerializeField] private float groundCheckDistance = 0.8f;

        [Header("Stability")]
        [SerializeField] private bool lowerCentreOfMass = true;
        [Min(0f)] [SerializeField] private float centreOfMassDrop = 0.35f;
        [Min(0f)] [SerializeField] private float coastDrag = 0.12f;

        private Rigidbody body;
        private Quaternion visualRestRotation;
        private float currentLean;

        public float SpeedKph { get; private set; }
        public bool IsGrounded { get; private set; }
        public BikeSpecification Specification => specification;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            if (specification != null)
                body.mass = specification.MassKg;

            if (lowerCentreOfMass)
                body.centerOfMass += Vector3.down * centreOfMassDrop;

            if (visualRoot != null)
                visualRestRotation = visualRoot.localRotation;

            if (input == null)
                input = GetComponent<BikeInputReader>();

            if (input == null)
                Debug.LogError("BikeController needs a BikeInputReader reference or component.", this);

            if (specification == null)
                Debug.LogError("Assign a BikeSpecification asset to BikeController.", this);
        }

        private void FixedUpdate()
        {
            if (specification == null || input == null)
                return;

            UpdateGroundedState();

            Vector3 velocity = body.linearVelocity;
            Vector3 flatVelocity = Vector3.ProjectOnPlane(velocity, Vector3.up);
            SpeedKph = flatVelocity.magnitude * 3.6f;

            float forwardSpeed = Vector3.Dot(flatVelocity, transform.forward);
            float maximumSpeed = specification.TopSpeedKph / 3.6f;

            if (input.Throttle > 0f && forwardSpeed < maximumSpeed)
                body.AddForce(transform.forward * (input.Throttle * specification.Acceleration), ForceMode.Acceleration);

            if (input.Brake > 0f && flatVelocity.sqrMagnitude > 0.04f)
                body.AddForce(-flatVelocity.normalized * (input.Brake * specification.Braking), ForceMode.Acceleration);

            if (input.Throttle < 0.01f && input.Brake < 0.01f && flatVelocity.sqrMagnitude > 0.04f)
                body.AddForce(-flatVelocity.normalized * coastDrag, ForceMode.Acceleration);

            if (IsGrounded && flatVelocity.magnitude > 0.5f)
            {
                float speedFactor = Mathf.Clamp01(flatVelocity.magnitude / 4f);
                float turn = input.Steering * specification.SteeringDegreesPerSecond
                           * speedFactor * Time.fixedDeltaTime;
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, turn, 0f));
            }

            UpdateVisualLean();
        }

        private void UpdateGroundedState()
        {
            Vector3 origin = groundProbe != null
                ? groundProbe.position
                : body.worldCenterOfMass + Vector3.up * 0.1f;

            IsGrounded = Physics.Raycast(origin, Vector3.down, groundCheckDistance,
                groundLayers, QueryTriggerInteraction.Ignore);
        }

        private void UpdateVisualLean()
        {
            if (visualRoot == null)
                return;

            float targetLean = -input.Steering * specification.MaximumVisualLeanAngle;
            currentLean = Mathf.Lerp(currentLean, targetLean,
                Time.fixedDeltaTime * specification.VisualLeanSpeed);
            visualRoot.localRotation = visualRestRotation * Quaternion.Euler(0f, 0f, currentLean);
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origin = groundProbe != null
                ? groundProbe.position
                : transform.position + Vector3.up * 0.1f;

            Gizmos.color = IsGrounded ? Color.green : Color.yellow;
            Gizmos.DrawLine(origin, origin + Vector3.down * groundCheckDistance);
        }
    }
}
