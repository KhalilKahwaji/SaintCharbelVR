using System.Collections;
using UnityEngine;

namespace SaintCharbel
{
    // A black sphere around the visitor's head. It hides the whole view when it is
    // opaque (alpha 1) and shows the scene when it is invisible (alpha 0).
    // Put one [Screen Fader] in every scene. It starts black and fades in.
    public class ScreenFader : MonoBehaviour
    {
        // The fader of the scene that is open now. SceneFlow uses it.
        public static ScreenFader Instance;

        [Tooltip("How long a fade takes, in seconds.")]
        public float fadeDuration = 1f;

        [Tooltip("Wait this long in black before fading in, so the new scene can finish loading.")]
        public float delayBeforeFadeIn = 0.3f;

        private Material sphereMaterial;

        void Awake()
        {
            Instance = this;

            // Our own copy of the material, so we can change its alpha.
            sphereMaterial = GetComponent<MeshRenderer>().material;

            // Black from the very first frame: the visitor never sees the scene "pop" in.
            SetAlpha(1f);
        }

        void Start()
        {
            // Stick the sphere to the visitor's head, wherever the rig moves.
            if (Camera.main != null)
            {
                transform.SetParent(Camera.main.transform, false);
                transform.localPosition = Vector3.zero;
            }
            else
            {
                Debug.LogWarning("ScreenFader: no camera tagged MainCamera in this scene.");
            }

            StartCoroutine(FadeInAfterDelay());
        }

        IEnumerator FadeInAfterDelay()
        {
            yield return new WaitForSeconds(delayBeforeFadeIn);
            yield return Fade(1f, 0f);
        }

        // Black → scene.
        public IEnumerator FadeIn()
        {
            yield return Fade(1f, 0f);
        }

        // Scene → black.
        public IEnumerator FadeOut()
        {
            yield return Fade(0f, 1f);
        }

        // Changes the alpha from "from" to "to" over fadeDuration seconds.
        IEnumerator Fade(float from, float to)
        {
            float time = 0f;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                SetAlpha(Mathf.Lerp(from, to, time / fadeDuration));
                yield return null; // wait one frame
            }
            SetAlpha(to);
        }

        void SetAlpha(float alpha)
        {
            Color color = sphereMaterial.color;
            color.a = alpha;
            sphereMaterial.color = color;
        }
    }
}
