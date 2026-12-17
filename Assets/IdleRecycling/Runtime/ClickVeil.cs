using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// A clear layer that takes a tap (IR.34): the park's card puts itself away when the player taps beside it. It is not a
    /// button (it is no control to size or space), only the ground under the card.
    /// </summary>
    public sealed class ClickVeil : MonoBehaviour, IPointerClickHandler
    {
        /// <summary>The layer was tapped.</summary>
        public event Action Clicked;

        public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke();
    }
}
