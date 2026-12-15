using JungleDegree.IdleRecycling.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// One painting of the album with its pieces (IR.15c): the picture and, over it, a 2×4 grid of dark covers with a "?" that
    /// hide the pieces not earned yet. A piece just earned can fade its cover away. Nothing is created at runtime: the covers
    /// are built once by the Editor builder, and showing a painting only switches them on and off.
    /// </summary>
    public sealed class PaintingView : MonoBehaviour
    {
        public const float RevealSeconds = 0.7f;

        [SerializeField] private Image picture;
        [Tooltip("The covers, one per slot of the grid (PaintingProgress.SlotOf), each with its \"?\" as a child.")]
        [SerializeField] private Image[] covers = new Image[PaintingCatalog.PiecesPerPainting];
        [SerializeField] private Color paintingEmpty = new Color(0.82f, 0.76f, 0.7f, 1f);

        private int revealing = -1;
        private float revealLeft;

        public bool IsValid
        {
            get
            {
                if (picture == null || covers == null || covers.Length != PaintingCatalog.PiecesPerPainting)
                {
                    return false;
                }

                foreach (Image cover in covers)
                {
                    if (cover == null)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// Shows <paramref name="sprite"/> with the pieces of painting <paramref name="index"/> the player has. With
        /// <paramref name="revealPiece"/> (0..7) that piece's cover fades away instead of being gone from the start.
        /// </summary>
        public void Show(Sprite sprite, PaintingProgress progress, int index, int revealPiece = -1)
        {
            if (picture.sprite != sprite)
            {
                picture.sprite = sprite;
            }

            picture.color = sprite == null ? paintingEmpty : Color.white;
            revealing = revealPiece >= 0 && progress.Has(index, revealPiece) ? PaintingProgress.SlotOf(revealPiece) : -1;
            revealLeft = revealing >= 0 ? RevealSeconds : 0f;
            for (int slot = 0; slot < covers.Length; slot++)
            {
                Image cover = covers[slot];
                bool hidden = !progress.Has(index, PaintingProgress.PieceInSlot(slot)) || slot == revealing;
                if (cover.gameObject.activeSelf != hidden)
                {
                    cover.gameObject.SetActive(hidden);
                }

                if (hidden)
                {
                    SetAlpha(cover, 1f);
                }
            }

            enabled = revealing >= 0;
        }

        public void Release()
        {
            picture.sprite = null;
            revealing = -1;
            enabled = false;
        }

        /// <summary>Finishes a reveal at once (a capture wants the piece shown, not mid-fade).</summary>
        public void Settle()
        {
            if (revealing >= 0)
            {
                covers[revealing].gameObject.SetActive(false);
                revealing = -1;
                enabled = false;
            }
        }

        private void Update()
        {
            if (revealing < 0)
            {
                enabled = false;
                return;
            }

            revealLeft -= Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(revealLeft / RevealSeconds);
            SetAlpha(covers[revealing], t);
            if (revealLeft <= 0f)
            {
                covers[revealing].gameObject.SetActive(false);
                revealing = -1;
                enabled = false;
            }
        }

        // The cover and its "?" share the alpha through the cover's CanvasGroup.
        private static void SetAlpha(Image cover, float alpha)
        {
            cover.GetComponent<CanvasGroup>().alpha = alpha;
        }
    }
}
