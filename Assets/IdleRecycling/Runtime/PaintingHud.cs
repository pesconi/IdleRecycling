using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The painting in the game's HUD (IR.15c): the chip next to the layer line (a thumbnail of the pieces and "3/8") and the
    /// modal "PEÇA NOVA! 4 DE 8" that opens when the layer that gives a piece is cleaned. Everything is built once by
    /// <c>StageHud</c> and only switched on and off here; the painting's picture is loaded when the modal opens and released
    /// when it closes (one big picture at a time, D30). Text goes through <see cref="HudText"/>: nothing is allocated per frame.
    /// </summary>
    public sealed class PaintingHud : MonoBehaviour
    {
        [SerializeField] private Image[] chipCells = new Image[PaintingCatalog.PiecesPerPainting];
        [SerializeField] private TMP_Text chipText;
        [SerializeField] private Color cellOn = Color.white;
        [SerializeField] private Color cellOff = new Color(1f, 1f, 1f, 0.25f);
        [SerializeField] private GameObject modal;
        [SerializeField] private TMP_Text title;
        [SerializeField] private PaintingView view;
        [SerializeField] private Button primary;
        [SerializeField] private TMP_Text primaryLabel;
        [SerializeField] private Button secondary;
        [SerializeField] private TMP_Text secondaryLabel;
        [Tooltip("Where the two buttons of a finished painting stand, left and right of the middle; one button stands in the middle.")]
        [SerializeField] private float pairOffset = 222f;

        private readonly HudText chipLine = new HudText(16);
        private readonly HudText titleLine = new HudText(48);
        private LineSession session;
        private readonly PaintingSlot image = new PaintingSlot();
        private int seen = -1;
        private int chipIndex = -1;
        private int chipRevision = -1;
        private int modalIndex = -1;

        /// <summary>"VER NO ÁLBUM" was tapped on a finished painting: the modal is already closed, the game opens the album.</summary>
        public event Action AlbumRequested;

        /// <summary>The modal's root, for the builder to order it among the HUD's cards.</summary>
        public GameObject ModalRoot => modal;

        public bool ModalShown => modal != null && modal.activeSelf;

        /// <summary>The painting the modal shows, or -1.</summary>
        public int ModalPainting => ModalShown ? modalIndex : -1;

        public bool IsValid
        {
            get
            {
                if (chipCells == null || chipCells.Length != PaintingCatalog.PiecesPerPainting || chipText == null || modal == null
                    || title == null || view == null || !view.IsValid || primary == null || primaryLabel == null || secondary == null || secondaryLabel == null)
                {
                    return false;
                }

                foreach (Image cell in chipCells)
                {
                    if (cell == null)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        private void Awake()
        {
            if (!IsValid)
            {
                Debug.LogError("[PaintingHud] a piece of the painting HUD is missing", this);
                enabled = false;
                return;
            }

            primary.onClick.AddListener(OnPrimary);
            secondary.onClick.AddListener(OnAlbum);
            modal.SetActive(false);
        }

        /// <summary>Called by the HUD with every look at the line: redraws the chip when the pieces changed and opens the modal for a new one.</summary>
        public void Show(LineSession current)
        {
            if (!enabled)
            {
                return;
            }

            session = current;
            PaintingProgress paintings = current.Paintings;
            int world = current.Loop.World;
            int index = PaintingProgress.IndexOf(world, current.Loop.Cycle);
            if (index < 0)
            {
                index = PaintingCatalog.Index(world, PaintingLight.Night); // after the third visit nothing is earned (T52)
            }

            if (index != chipIndex || paintings.Revision != chipRevision)
            {
                chipIndex = index;
                chipRevision = paintings.Revision;
                for (int slot = 0; slot < chipCells.Length; slot++)
                {
                    chipCells[slot].color = paintings.Has(index, PaintingProgress.PieceInSlot(slot)) ? cellOn : cellOff;
                }

                chipLine.Clear().Append(paintings.Count(index)).Append('/').Append(PaintingCatalog.PiecesPerPainting).WriteTo(chipText);
            }

            if (seen < 0 || paintings.Earned < seen)
            {
                seen = paintings.Earned; // the first look at a save: its pieces are not news
            }
            else if (paintings.Earned > seen)
            {
                seen = paintings.Earned;
                Open(paintings);
            }
        }

        private void Open(PaintingProgress paintings)
        {
            modalIndex = paintings.LastIndex;
            int count = paintings.LastCount;
            bool complete = paintings.IsComplete(modalIndex);
            if (complete)
            {
                titleLine.Clear().Append(GameTexts.Get("piece.complete"));
                titleLine.WriteTo(title);
            }
            else
            {
                titleLine.Clear();
                titleLine.Arg(0).Clear().Append(count);
                titleLine.Arg(1).Clear().Append(PaintingCatalog.PiecesPerPainting);
                titleLine.Format(GameTexts.Get("piece.new")).WriteTo(title);
            }

            primaryLabel.text = GameTexts.Get(complete ? "piece.use" : "common.ok");
            RectTransform rect = (RectTransform)primary.transform;
            rect.anchoredPosition = new Vector2(complete ? -pairOffset : 0f, rect.anchoredPosition.y);
            secondaryLabel.text = GameTexts.Get("piece.album");
            secondary.gameObject.SetActive(complete);
            Sprite sprite = image.Set(PaintingCatalog.Resource(PaintingCatalog.At(modalIndex), StageDetail.SmallPaintings));
            view.Show(sprite, paintings, modalIndex, count - 1);
            modal.SetActive(true);
        }

        private void OnPrimary()
        {
            if (session != null && secondary.gameObject.activeSelf)
            {
                session.Paintings.TryChoose(modalIndex); // the background of the home panel
            }

            Close();
        }

        private void OnAlbum()
        {
            Close();
            AlbumRequested?.Invoke();
        }

        /// <summary>Finishes the modal's reveal at once.</summary>
        public void SettleModal() => view.Settle();

        /// <summary>Puts the modal away and lets go of its picture.</summary>
        public void CloseModal() => Close();

        private void Close()
        {
            modal.SetActive(false);
            view.Release();
            image.Clear();
        }

        private void OnDestroy()
        {
            image.Clear();
        }
    }
}
