using UnityEngine;
using UnityEngine.EventSystems;
using MotoTrails.Bikes;

namespace MotoTrails.UI
{
    public sealed class BikeHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum Control { Throttle, Brake, SteerLeft, SteerRight }

        [SerializeField] private BikeInputReader input;
        [SerializeField] private Control control;

        public void OnPointerDown(PointerEventData eventData) => SetPressed(true);
        public void OnPointerUp(PointerEventData eventData) => SetPressed(false);
        public void OnPointerExit(PointerEventData eventData) => SetPressed(false);

        private void OnDisable() => SetPressed(false);

        private void SetPressed(bool pressed)
        {
            if (input == null)
                return;

            switch (control)
            {
                case Control.Throttle: input.SetThrottle(pressed); break;
                case Control.Brake: input.SetBrake(pressed); break;
                case Control.SteerLeft: input.SetSteerLeft(pressed); break;
                case Control.SteerRight: input.SetSteerRight(pressed); break;
            }
        }
    }
}
