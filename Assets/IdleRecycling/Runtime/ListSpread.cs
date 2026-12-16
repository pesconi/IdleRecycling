using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Spreads the items of an inner screen down its body, so the tall phones (20:9, 21:9) do not leave a block of empty paper
    /// under the list: the items keep their sizes, the gaps between them grow up to a cap, and what is still left is split above
    /// and below so the group sits in the middle. Items are top-anchored and top-pivoted; rects of one row share the same slot.
    /// Runs only when the body's size changes (no per-frame work, no allocation).
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class ListSpread : MonoBehaviour
    {
        [Tooltip("The items from the top down. A rect listed after one flagged 'sameRow' shares its slot.")]
        [SerializeField] private RectTransform[] items = System.Array.Empty<RectTransform>();
        [Tooltip("The gap between two items on the shortest screen.")]
        [SerializeField] private float baseGap = 24f;
        [Tooltip("The most each gap may grow by on the tall screens.")]
        [SerializeField] private float maxExtraGap = 90f;
        [Tooltip("Room kept free at the foot of the body (text anchored to the bottom).")]
        [SerializeField] private float bottomReserve;
        [SerializeField] private float topMargin = 12f;

        private RectTransform self;

        public void Setup(RectTransform[] list, float gap, float extra, float reserve, float top)
        {
            items = list;
            baseGap = gap;
            maxExtraGap = extra;
            bottomReserve = reserve;
            topMargin = top;
        }

        private void OnEnable()
        {
            Apply();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled)
            {
                Apply();
            }
        }

        private void Apply()
        {
            if (items == null || items.Length == 0)
            {
                return;
            }

            if (self == null)
            {
                self = (RectTransform)transform;
            }

            float total = 0f;
            for (int i = 0; i < items.Length; i++)
            {
                total += items[i].sizeDelta.y;
            }

            int gaps = items.Length - 1;
            float room = self.rect.height - bottomReserve - topMargin - total - gaps * baseGap;
            float extra = gaps > 0 ? Mathf.Clamp(room / (gaps + 1), 0f, maxExtraGap) : 0f;
            float lead = Mathf.Max(0f, (room - extra * gaps) * 0.5f);
            float y = topMargin + lead;
            for (int i = 0; i < items.Length; i++)
            {
                Vector2 at = items[i].anchoredPosition;
                at.y = -y;
                items[i].anchoredPosition = at;
                y += items[i].sizeDelta.y + baseGap + extra;
            }
        }
    }
}
