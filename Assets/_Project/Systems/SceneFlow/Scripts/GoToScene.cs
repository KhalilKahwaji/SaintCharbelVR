using UnityEngine;

namespace SaintCharbel
{
    // Lets you use SceneFlow.GoTo from the Inspector, without writing code.
    // - Call Go() from a button's event (for example On Click, or a UnityEvent).
    // - Or set goAfterSeconds to go there by itself after that many seconds.
    public class GoToScene : MonoBehaviour
    {
        [Tooltip("The exact name of the scene to open, for example 01_Menu.")]
        public string sceneName;

        [Tooltip("0 = only when Go() is called. More than 0 = go there by itself after that many seconds.")]
        public float goAfterSeconds = 0f;

        void Start()
        {
            if (goAfterSeconds > 0f)
            {
                Invoke(nameof(Go), goAfterSeconds);
            }
        }

        public void Go()
        {
            SceneFlow.GoTo(sceneName);
        }
    }
}
