using UnityEngine;
using UnityEngine.InputSystem;

namespace MotoTrails.Bikes
{
    /// <summary>Combines Editor keyboard input with hold-style mobile UI input.</summary>
    public sealed class BikeInputReader : MonoBehaviour
    {
        private bool throttleHeld;
        private bool brakeHeld;
        private bool leftHeld;
        private bool rightHeld;

        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public float Steering { get; private set; }

        public void SetThrottle(bool pressed) => throttleHeld = pressed;
        public void SetBrake(bool pressed) => brakeHeld = pressed;
        public void SetSteerLeft(bool pressed) => leftHeld = pressed;
        public void SetSteerRight(bool pressed) => rightHeld = pressed;

        private void Update()
        {
            bool keyboardThrottle = false;
            bool keyboardBrake = false;
            bool keyboardLeft = false;
            bool keyboardRight = false;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                keyboardThrottle = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
                keyboardBrake = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
                keyboardLeft = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
                keyboardRight = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
            }

            Throttle = throttleHeld || keyboardThrottle ? 1f : 0f;
            Brake = brakeHeld || keyboardBrake ? 1f : 0f;
            Steering = (leftHeld || keyboardLeft ? -1f : 0f)
                      + (rightHeld || keyboardRight ? 1f : 0f);
            Steering = Mathf.Clamp(Steering, -1f, 1f);
        }

        private void OnDisable()
        {
            throttleHeld = false;
            brakeHeld = false;
            leftHeld = false;
            rightHeld = false;
            Throttle = 0f;
            Brake = 0f;
            Steering = 0f;
        }
    }
}
