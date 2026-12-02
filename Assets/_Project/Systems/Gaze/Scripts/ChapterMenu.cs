using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaintCharbel
{
    // The chapter menu (01_Menu). Put it on the Menu object.
    // When the menu starts, it highlights the next chapter and opens it by itself
    // after autoStartSeconds, unless the visitor chooses a card first.
    // After the last chapter, it goes to the credits instead.
    public class ChapterMenu : MonoBehaviour
    {
        [Tooltip("The 4 cards, in order: chapter 1, 2, 3, 4.")]
        public ChapterCard[] cards;

        [Tooltip("Seconds before the highlighted chapter starts by itself.")]
        public float autoStartSeconds = 10f;

        [Tooltip("The scene to open after the last chapter.")]
        public string creditsScene = "99_Credits";

        // The card that starts by itself (null = go to the credits).
        private ChapterCard nextCard;

        // Seconds left before the next card opens by itself.
        private float timeLeft;

        void Start()
        {
            // A new visit to the menu: nothing is opening yet.
            ChapterCard.opening = false;

            // The chapter after the last one opened (chapter 1 on the first visit).
            int nextChapter = ChapterCard.lastOpened + 1;

            // Highlight only that card, and hide the other highlights.
            nextCard = null;
            foreach (ChapterCard card in cards)
            {
                bool isNext = card.chapterNumber == nextChapter;
                card.SetHighlighted(isNext);
                if (isNext)
                {
                    nextCard = card;
                }
            }

            if (nextCard == null)
            {
                // All chapters are done: go to the credits.
                Debug.Log("Chapter menu: all chapters played, going to " + creditsScene);
                // TODO: use SceneFlow.GoTo(creditsScene) when Christy's fader is merged (PR #11).
                if (Application.CanStreamedLevelBeLoaded(creditsScene))
                {
                    SceneManager.LoadScene(creditsScene);
                }
                else
                {
                    Debug.LogWarning("Chapter menu: can't load '" + creditsScene + "'. It doesn't exist yet or isn't in the Build Profiles list.");
                }
                return;
            }

            timeLeft = autoStartSeconds;
            Debug.Log("Chapter menu: chapter " + nextChapter + " starts in " + autoStartSeconds + " seconds");
        }

        void Update()
        {
            // Nothing to count: no next card, or a card is already opening.
            if (nextCard == null || ChapterCard.opening)
            {
                return;
            }

            timeLeft -= Time.deltaTime;

            if (timeLeft <= 0f)
            {
                Debug.Log("Chapter menu: nobody chose, opening chapter " + nextCard.chapterNumber);
                nextCard.Open();
            }
        }
    }
}
