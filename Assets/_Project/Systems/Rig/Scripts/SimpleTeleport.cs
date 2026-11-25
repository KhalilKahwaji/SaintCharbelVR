using UnityEngine;

namespace SaintCharbel
{
    // Joystick teleport and snap turn for a seated visitor. No smooth movement, no gravity.
    // Right thumbstick forward: aim (green line = you can land there). Let go: teleport.
    // Right thumbstick left or right: turn 45 degrees.
    // Put it on an object inside [VR Rig] and add that object to MovementToggle's list.
    [RequireComponent(typeof(LineRenderer))]
    public class SimpleTeleport : MonoBehaviour
    {
        [Tooltip("The [VR Rig] root. This is what we move and turn.")]
        public Transform rig;

        [Tooltip("CenterEyeAnchor: the visitor's head.")]
        public Transform centerEye;

        [Tooltip("RightControllerAnchor: where the aiming line starts.")]
        public Transform aimFrom;

        public float maxDistance = 10f;
        public float snapAngle = 45f;

        private LineRenderer line;
        private bool aiming;
        private bool hasTarget;
        private Vector3 target;
        private bool turnReady = true;

        void Start()
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.01f;
            line.endWidth = 0.01f;
            line.useWorldSpace = true;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.enabled = false;
        }

        void OnDisable()
        {
            // When MovementToggle turns movement off, hide the line and stop aiming.
            aiming = false;
            if (line != null) line.enabled = false;
        }

        void Update()
        {
            Vector2 stick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.RTouch);
            UpdateTeleport(stick);
            UpdateTurn(stick);
        }

        void UpdateTeleport(Vector2 stick)
        {
            // Stick pushed forward: start (or keep) aiming.
            if (stick.y > 0.7f)
            {
                aiming = true;
            }

            if (aiming)
            {
                Aim();

                // Stick back in the middle: teleport if we found a good spot.
                if (stick.y < 0.3f)
                {
                    if (hasTarget) TeleportTo(target);
                    aiming = false;
                    line.enabled = false;
                }
            }
        }

        void Aim()
        {
            Vector3 start = aimFrom.position;
            Vector3 end = start + aimFrom.forward * maxDistance;
            hasTarget = false;

            if (Physics.Raycast(start, aimFrom.forward, out RaycastHit hit, maxDistance))
            {
                end = hit.point;
                // Only floors with a TeleportArea count.
                if (hit.collider.GetComponentInParent<TeleportArea>() != null)
                {
                    hasTarget = true;
                    target = hit.point;
                }
            }

            line.enabled = true;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            Color color = hasTarget ? Color.green : Color.red;
            line.startColor = color;
            line.endColor = color;
        }

        void TeleportTo(Vector3 point)
        {
            // Move the rig sideways so the head ends up above the point.
            // We don't change the height, so a seated visitor stays at the same eye height.
            Vector3 offset = point - centerEye.position;
            offset.y = 0f;
            rig.position += offset;
        }

        void UpdateTurn(Vector2 stick)
        {
            // Flick left or right: turn once. Let the stick come back to the middle before the next turn.
            if (turnReady && Mathf.Abs(stick.x) > 0.7f)
            {
                float angle = stick.x > 0 ? snapAngle : -snapAngle;
                // Turn around the head, so the visitor doesn't slide sideways.
                rig.RotateAround(centerEye.position, Vector3.up, angle);
                turnReady = false;
            }
            else if (Mathf.Abs(stick.x) < 0.3f)
            {
                turnReady = true;
            }
        }
    }
}
