using UnityEngine;
using UnityEngine.InputSystem;

namespace CatAdventure.Input
{
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;

        private InputActionAsset runtimeActions;
        private InputAction move;
        private InputAction sprint;
        private InputAction jump;
        private bool hasFocus = true;
        private double jumpPressedAt = double.NegativeInfinity;

        public Vector2 Move => hasFocus && move != null ? move.ReadValue<Vector2>() : Vector2.zero;
        public bool SprintHeld => hasFocus && sprint != null && sprint.IsPressed();

        private void OnEnable()
        {
            hasFocus = Application.isFocused || Application.isBatchMode;
            if (actions == null)
            {
                Debug.LogError("Assign the project's Input Actions asset to PlayerInputReader.", this);
                enabled = false;
                return;
            }

            // Each player owns its actions; disabling this reader cannot disable another consumer.
            runtimeActions = Instantiate(actions);
            move = runtimeActions.FindAction("Player/Move", true);
            sprint = runtimeActions.FindAction("Player/Sprint", true);
            sprint.AddBinding("<Keyboard>/rightShift");
            jump = runtimeActions.FindAction("Player/Jump", true);
            jump.performed += OnJump;
            move.Enable();
            sprint.Enable();
            jump.Enable();
        }

        public bool HasBufferedJump(float duration)
        {
            return hasFocus && Time.timeAsDouble - jumpPressedAt <= duration;
        }

        public void ClearJump()
        {
            jumpPressedAt = double.NegativeInfinity;
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (hasFocus)
                jumpPressedAt = Time.timeAsDouble;
        }

        private void OnApplicationFocus(bool focus)
        {
            hasFocus = focus || Application.isBatchMode;
            ClearJump();
        }

        private void OnDisable()
        {
            ClearJump();
            if (runtimeActions == null)
                return;

            jump.performed -= OnJump;
            runtimeActions.Disable();
            Destroy(runtimeActions);
            runtimeActions = null;
            move = sprint = jump = null;
        }
    }
}
