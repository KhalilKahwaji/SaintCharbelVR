using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaintCharbel
{
    // Put this on the [VR Rig] prefab.
    // If the headset stays off for 10 seconds, the app goes back to the welcome screen,
    // ready for the next visitor.
    public class HeadsetOffReset : MonoBehaviour
    {
        [Tooltip("Seconds without the headset before going back to the welcome screen.")]
        public float secondsOff = 10f;

        [Tooltip("The welcome scene's name.")]
        public string welcomeScene = "00_Welcome";

        private bool headsetOff;
        private DateTime takenOffAt;

        void OnEnable()
        {
            // OVRManager tells us when the headset is taken off (Unmounted) or put on (Mounted).
            OVRManager.HMDUnmounted += OnHeadsetOff;
            OVRManager.HMDMounted += OnHeadsetOn;
        }

        void OnDisable()
        {
            // Always unsubscribe, or the old scene's script would still react after a scene change.
            OVRManager.HMDUnmounted -= OnHeadsetOff;
            OVRManager.HMDMounted -= OnHeadsetOn;
        }

        void OnHeadsetOff()
        {
            headsetOff = true;
            // We use the real clock, because the Quest may pause the app while the headset is off.
            takenOffAt = DateTime.Now;
        }

        void OnHeadsetOn()
        {
            // The app may have been paused, so check the time here too.
            if (headsetOff && SecondsSinceTakenOff() >= secondsOff)
            {
                GoToWelcome();
            }
            headsetOff = false;
        }

        void Update()
        {
            // If the app keeps running while the headset is off, go back as soon as the time is up.
            if (headsetOff && SecondsSinceTakenOff() >= secondsOff)
            {
                headsetOff = false;
                GoToWelcome();
            }
        }

        float SecondsSinceTakenOff()
        {
            return (float)(DateTime.Now - takenOffAt).TotalSeconds;
        }

        void GoToWelcome()
        {
            // Already on the welcome screen: nothing to do.
            if (SceneManager.GetActiveScene().name == welcomeScene) return;

            if (!Application.CanStreamedLevelBeLoaded(welcomeScene))
            {
                Debug.LogWarning("HeadsetOffReset: '" + welcomeScene + "' is not in the Build Profiles scene list yet.");
                return;
            }

            Debug.Log("HeadsetOffReset: headset off for " + secondsOff + " s, going back to " + welcomeScene);
            // TODO: use SceneFlow.GoTo(welcomeScene) when Group 2's SceneFlow is merged (it fades out and in).
            SceneManager.LoadScene(welcomeScene);
        }

        // For testing without a headset: right-click the component in the Inspector and choose this.
        [ContextMenu("Test: take headset off")]
        void TestHeadsetOff()
        {
            OnHeadsetOff();
        }
    }
}
