using UnityEngine;
using UnityEngine.EventSystems;

namespace BharatDrive.UI
{
    /// <summary>
    /// Zero-latency mobile touch button for pedals and steering.
    /// </summary>
    public class MobileTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public bool IsPressed { get; private set; }

        public void OnPointerDown(PointerEventData eventData) => IsPressed = true;
        public void OnPointerUp(PointerEventData eventData) => IsPressed = false;
        public void OnPointerExit(PointerEventData eventData) => IsPressed = false;
    }
}
