namespace SaintCharbel
{
    // Remembers the visitor's choices while the app runs.
    // "static" means there is only one copy, and it is not attached to any scene,
    // so the values stay the same when a new scene is loaded.
    // They go back to the defaults below only when the app is restarted.
    public static class AppState
    {
        // The chapter being played: 1, 2, 3 or 4.
        public static int CurrentChapter = 1;

        // True if the visitor chose "Move around" on the welcome screen.
        public static bool MovementEnabled = false;
    }
}
