using UnityEngine;

namespace SaintCharbel
{
    // TEST TOOL ONLY (sandbox): draws a laser from this object, forwards.
    // Red = hits nothing. Green = hits an object with a collider; its name is printed in the Console.
    // Put it on a hand anchor (for example RightHandAnchor) or on CenterEyeAnchor.
    [RequireComponent(typeof(LineRenderer))]
    public class DebugRay : MonoBehaviour
    {
        [Tooltip("How far the laser reaches, in metres.")]
        public float maxDistance = 10f;

        public Color missColor = Color.red;
        public Color hitColor = Color.green;

        private LineRenderer line;
        private GameObject lastHit;

        void Start()
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.005f;
            line.endWidth = 0.005f;
            line.useWorldSpace = true;
            // A simple built-in material, so the line isn't pink in URP.
            line.material = new Material(Shader.Find("Sprites/Default"));
        }

        void Update()
        {
            Vector3 start = transform.position;
            Vector3 end = start + transform.forward * maxDistance;
            GameObject hitObject = null;

            // Shoot an invisible ray forwards and see if it hits a collider.
            if (Physics.Raycast(start, transform.forward, out RaycastHit hit, maxDistance))
            {
                end = hit.point;
                hitObject = hit.collider.gameObject;
            }

            line.SetPosition(0, start);
            line.SetPosition(1, end);

            Color color = hitObject != null ? hitColor : missColor;
            line.startColor = color;
            line.endColor = color;

            // Only print when the laser moves onto a new object, not every frame.
            if (hitObject != lastHit && hitObject != null)
            {
                Debug.Log("DebugRay hit: " + hitObject.name);
            }
            lastHit = hitObject;
        }
    }
}
