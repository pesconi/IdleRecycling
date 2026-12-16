using UnityEngine;
using UnityEngine.EventSystems;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The touch half of a pressable plate (P11, IR.26): it only tells <see cref="HomeJuice"/>, which owns the one
    /// <c>Update</c> that animates every plate, whether this one is held. Nothing runs per frame here.
    /// </summary>
    public sealed class PressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private HomeJuice juice;
        [SerializeField] private int index;

        public void Bind(HomeJuice owner, int plate)
        {
            juice = owner;
            index = plate;
        }

        public void OnPointerDown(PointerEventData eventData) => juice.Hold(index, true);

        public void OnPointerUp(PointerEventData eventData) => juice.Hold(index, false);

        public void OnPointerExit(PointerEventData eventData) => juice.Hold(index, false);

        private void OnDisable()
        {
            if (juice != null)
            {
                juice.Hold(index, false);
            }
        }
    }
}
