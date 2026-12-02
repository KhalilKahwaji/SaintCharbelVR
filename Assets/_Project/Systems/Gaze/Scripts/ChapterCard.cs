using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaintCharbel
{
    // One card of the chapter menu (01_Menu).
    // It knows its chapter number and the first scene of that chapter.
    // Connect GazeTarget's On Selected () to Open() in the Inspector.
    public class ChapterCard : MonoBehaviour
    {
        // The last chapter the visitor opened (0 = none yet).
        // "static" means it is shared by all cards and kept when scenes change,
        // so when the visitor comes back to the menu, ChapterMenu knows which chapter is next.
        public static int lastOpened = 0;

        // True once a card is opening, so a second card (or the 10-second timer) can't open another one.
        // ChapterMenu sets it back to false each time the menu starts.
        public static bool opening = false;

        [Tooltip("The chapter this card opens: 1, 2, 3 or 4.")]
        public int chapterNumber = 1;

        [Tooltip("The exact name of the chapter's first scene, for example C1_S01_TheMountain. Empty = only a message in the Console.")]
        public string firstScene;

        [Tooltip("Optional: an object behind the card that shows it is the next chapter. Hidden unless ChapterMenu turns it on.")]
        public GameObject highlight;

        // Turns the highlight on or off.
        public void SetHighlighted(bool on)
        {
            if (highlight != null)
            {
                highlight.SetActive(on);
            }
        }

        // Opens this card's chapter.
        public void Open()
        {
            if (opening)
            {
                return;
            }

            opening = true;
            lastOpened = chapterNumber;
            Debug.Log("Chapter card: opening chapter " + chapterNumber);

            // TODO: AppState.CurrentChapter = chapterNumber; (when Christy's AppState is merged, PR #11)

            if (string.IsNullOrEmpty(firstScene))
            {
                Debug.LogWarning(name + ": no First Scene set in the Inspector, so nothing is loaded.");
                return;
            }

            // TODO: use SceneFlow.GoTo(firstScene) when Christy's fader is merged (PR #11). It fades out first.
            SceneManager.LoadScene(firstScene);
        }
    }
}
