#if UNITY_EDITOR
using UnityEngine.InputSystem;

namespace CatAdventure.Tests
{
    // A hidden batch Editor has no focused Game View. Route virtual test devices
    // to gameplay without changing the saved project's input/focus configuration.
    internal sealed class InputTestContext : System.IDisposable
    {
        private readonly InputSettings.BackgroundBehavior background;
        private readonly InputSettings.EditorInputBehaviorInPlayMode editor;
        public InputTestContext()
        {
            background = InputSystem.settings.backgroundBehavior;
            editor = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        }
        public void Dispose()
        {
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editor;
        }
    }
}
#endif
