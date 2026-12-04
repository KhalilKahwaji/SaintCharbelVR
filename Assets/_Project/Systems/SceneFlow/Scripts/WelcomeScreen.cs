using UnityEngine;

namespace SaintCharbel
{
    // The welcome screen: the visitor chooses "Stay seated" or "Move around".
    // Connect each button's On Click event to ChooseStaySeated() or ChooseMoveAround().
    // If nobody chooses in time, it picks Stay seated by itself.
    // After the choice it saves it in AppState and goes to the menu.
    public class WelcomeScreen : MonoBehaviour
    {
        [Tooltip("The scene to open after the choice.")]
        public string menuScene = "01_Menu"; // TODO: 01_Menu is made by my partner. Until it exists, test with SceneFlow_Test.

        [Tooltip("Seconds to wait before choosing Stay seated by itself.")]
        public float secondsBeforeDefault = 10f;

        // True after the first choice, so a second press (or the timer) does nothing.
        private bool hasChosen = false;

        void Start()
        {
            // The welcome screen is where a new visitor starts, so begin again at chapter 1.
            AppState.CurrentChapter = 1;

            // Choose Stay seated by itself if nobody presses a button in time.
            Invoke(nameof(ChooseStaySeated), secondsBeforeDefault);
        }

        public void ChooseStaySeated()
        {
            Choose(false);
        }

        public void ChooseMoveAround()
        {
            Choose(true);
        }

        void Choose(bool moveAround)
        {
            if (hasChosen)
            {
                return;
            }
            hasChosen = true;

            // Stop the 10-second timer, so it doesn't choose again later.
            CancelInvoke(nameof(ChooseStaySeated));

            AppState.MovementEnabled = moveAround;
            Debug.Log("WelcomeScreen: MovementEnabled = " + moveAround);

            SceneFlow.GoTo(menuScene);
        }
    }
}
