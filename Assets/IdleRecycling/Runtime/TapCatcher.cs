using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// A touch on the lot itself (D19: the junk in the air, a find): an invisible full-screen graphic behind every HUD control
    /// (its colour's alpha is 0 and its CanvasRenderer culls it, so it is never drawn) that tells where the finger went down,
    /// in screen pixels. Taps on a button never reach it.
    /// </summary>
    public sealed class TapCatcher : MonoBehaviour, IPointerDownHandler
    {
        public event Action<Vector2> Tapped;

        public void OnPointerDown(PointerEventData eventData)
        {
            Tapped?.Invoke(eventData.position);
        }
    }
}
