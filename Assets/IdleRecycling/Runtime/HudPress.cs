using UnityEngine;
using UnityEngine.EventSystems;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The press answer of a play-HUD plate (IR.31, style B): while the finger is down the plate shrinks a little, and it is
    /// back when the finger lifts or leaves. It only scales its own face, so the buttons the game moves at run time (the
    /// lower row, the dig-out button) keep their places. Nothing runs per frame and nothing is allocated.
    /// </summary>
    public sealed class HudPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private const float Pressed = 0.95f;

        public void OnPointerDown(PointerEventData eventData) => transform.localScale = new Vector3(Pressed, Pressed, 1f);

        public void OnPointerUp(PointerEventData eventData) => transform.localScale = Vector3.one;

        public void OnPointerExit(PointerEventData eventData) => transform.localScale = Vector3.one;

        private void OnDisable() => transform.localScale = Vector3.one;
    }
}
