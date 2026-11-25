using UnityEngine;

namespace SaintCharbel
{
    // Only for testing AppState in the SceneFlow test scenes. Not used in the app.
    // In the first scene tick "Change Values": it changes AppState.
    // In the second scene leave it off: it only prints AppState, so you can see the values were kept.
    public class AppStateTest : MonoBehaviour
    {
        public bool changeValues = false;

        void Start()
        {
            if (changeValues)
            {
                AppState.CurrentChapter = 3;
                AppState.MovementEnabled = true;
                Debug.Log("AppStateTest: changed AppState to chapter 3, movement on.");
            }

            Debug.Log("AppStateTest: CurrentChapter = " + AppState.CurrentChapter
                      + ", MovementEnabled = " + AppState.MovementEnabled);
        }
    }
}
