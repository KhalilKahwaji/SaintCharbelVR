using UnityEngine;

namespace SaintCharbel
{
    // Scrolls the credits text slowly upwards, like the end of a film.
    // When it has moved far enough, it goes back to the welcome screen.
    public class CreditsScroller : MonoBehaviour
    {
        [Tooltip("The UI object that holds all the credits text. It moves up.")]
        public RectTransform content;

        [Tooltip("How fast the credits move up, in canvas units per second.")]
        public float scrollSpeed = 40f;

        [Tooltip("How far the credits move up before we leave. Make it about the height of the text.")]
        public float scrollDistance = 1500f;

        [Tooltip("The scene to open when the credits are finished.")]
        public string welcomeScene = "00_Welcome";

        private float startY;
        private bool finished = false;

        void Start()
        {
            // Remember where the text started, so we know how far it has moved.
            startY = content.anchoredPosition.y;
        }

        void Update()
        {
            if (finished)
            {
                return;
            }

            // Move the text up a little every frame. Time.deltaTime keeps the speed
            // the same on fast and slow computers.
            content.anchoredPosition += new Vector2(0f, scrollSpeed * Time.deltaTime);

            // When it has moved far enough, go back to the welcome screen (only once).
            if (content.anchoredPosition.y - startY >= scrollDistance)
            {
                finished = true;
                SceneFlow.GoTo(welcomeScene);
            }
        }
    }
}
