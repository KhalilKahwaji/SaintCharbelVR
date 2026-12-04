using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaintCharbel
{
    // Changes scene with a fade. Anyone can call it from any script:
    //     SceneFlow.GoTo("01_Menu");
    // It fades to black, loads the scene, and the new scene's [Screen Fader] fades in.
    public static class SceneFlow
    {
        // True while we are fading out, so a second GoTo does not start a second load.
        private static bool isLoading = false;

        public static void GoTo(string sceneName)
        {
            if (isLoading)
            {
                return;
            }

            // The scene must be in the Build Profiles scene list, or Unity can't load it.
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError("SceneFlow: can't load scene '" + sceneName + "'. Check the name and that it is in the Build Profiles scene list.");
                return;
            }

            // No fader in this scene? Just load the scene, without a fade.
            if (ScreenFader.Instance == null)
            {
                Debug.LogWarning("SceneFlow: no [Screen Fader] in this scene, loading without a fade.");
                SceneManager.LoadScene(sceneName);
                return;
            }

            // A static class can't run a coroutine, so we ask the fader to run it for us.
            ScreenFader.Instance.StartCoroutine(FadeOutAndLoad(sceneName));
        }

        private static IEnumerator FadeOutAndLoad(string sceneName)
        {
            isLoading = true;

            // Wait until the view is completely black.
            yield return ScreenFader.Instance.FadeOut();

            isLoading = false;

            // Load the new scene. Its own [Screen Fader] starts black and fades in.
            SceneManager.LoadScene(sceneName);
        }
    }
}
