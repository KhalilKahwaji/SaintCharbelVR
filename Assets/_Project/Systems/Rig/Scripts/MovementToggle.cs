using UnityEngine;

namespace SaintCharbel
{
    // Turns teleport and snap turn on or off.
    // Put it on the [VR Rig] and drag the teleport/turn objects into the list.
    public class MovementToggle : MonoBehaviour
    {
        // TODO: use AppState.MovementEnabled when Group 2's AppState is merged.
        [Tooltip("On = the visitor chose Move around (teleport and snap turn).")]
        public bool movementEnabled = false;

        [Tooltip("The objects that make the visitor move, for example the hand teleport interactor groups.")]
        public GameObject[] locomotionObjects;

        // Remembers the last value we applied, so we only change things when the checkbox changes.
        private bool appliedValue;

        void Start()
        {
            Apply();
        }

        void Update()
        {
            // Lets you tick the checkbox in Play mode and see the result right away.
            if (movementEnabled != appliedValue)
            {
                Apply();
            }
        }

        void Apply()
        {
            foreach (GameObject obj in locomotionObjects)
            {
                if (obj != null)
                {
                    obj.SetActive(movementEnabled);
                }
            }
            appliedValue = movementEnabled;
        }
    }
}
