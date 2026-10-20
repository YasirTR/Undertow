using UnityEngine;
using UnityEngine.InputSystem;

namespace Undertow.Player
{
    /// <summary>Temporary first-person traversal for Ege's GDD blockout; no quest state.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class BlockoutFirstPerson : MonoBehaviour
    {
        [SerializeField] private Transform view;
        [SerializeField, Min(0.1f)] private float walkSpeed = 3.5f;
        [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.12f;
        private CharacterController controller;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private float pitch;
        private float verticalSpeed;

        public void SetView(Transform cameraTransform) => view = cameraTransform;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        private void Start() => SetCapture(true);

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || view == null) return;
            if (keyboard.escapeKey.wasPressedThisFrame) SetCapture(false);
            if (Application.isFocused && mouse != null && mouse.leftButton.wasPressedThisFrame)
                SetCapture(true);
            if (!Application.isFocused || Cursor.lockState != CursorLockMode.Locked) return;
            if (keyboard.rKey.wasPressedThisFrame)
            {
                ResetToSpawn();
                return;
            }

            if (mouse != null)
            {
                // Mouse delta is already displacement this frame; do not multiply by deltaTime.
                Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
                transform.Rotate(0f, delta.x, 0f);
                pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
                view.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
            Vector2 input = new Vector2(
                (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            input = Vector2.ClampMagnitude(input, 1f);
            Vector3 move = (transform.right * input.x + transform.forward * input.y) * walkSpeed;
            if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
            verticalSpeed += Physics.gravity.y * Time.deltaTime;
            move.y = verticalSpeed;
            controller.Move(move * Time.deltaTime);
            if (transform.position.y < -8f) ResetToSpawn();
        }

        private void ResetToSpawn()
        {
            controller.enabled = false;
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            controller.enabled = true;
            pitch = 0f;
            verticalSpeed = 0f;
            view.localRotation = Quaternion.identity;
        }

        private static void SetCapture(bool capture)
        {
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) SetCapture(false);
        }

        private void OnDisable() => SetCapture(false);

        private void OnGUI()
        {
            GUI.Box(new Rect(12, 12, 580, 58),
                "UNDERTOW / GDD BLOCKOUT — EGE\nWASD: hareket | Fare: bakis | Esc: imlec | Tikla: devam | R: baslangic");
        }
    }
}
