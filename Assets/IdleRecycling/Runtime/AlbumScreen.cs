using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The album (IR.15d): the nine paintings (the worlds in rows, the lights in columns) as thumbnails, finished ones whole,
    /// the ones under way with their pieces, the rest locked ("???"). A tap on a painting under way or finished opens it big;
    /// a finished one can be made the background (behind the home panel and behind the stage), and tapped again, put away.
    /// Memory (D30, T53): the thumbnails are the half-size images, only of the paintings the player has pieces of; the big one
    /// is one image at a time, whole or half size by the quality step of the phone; all of it is let go when the screen closes.
    /// Everything is built once by the Editor builder; showing only switches things on and off.
    /// </summary>
    public sealed class AlbumScreen : MenuScreen
    {
        [Serializable]
        public struct Cell
        {
            public Button button;
            public PaintingView view;
            public GameObject chosen;
            public TMP_Text tag;
        }

        [SerializeField] private Cell[] cells = new Cell[PaintingCatalog.Count];
        [SerializeField] private GameObject grid;
        [SerializeField] private TMP_Text summary;
        [SerializeField] private GameObject viewer;
        [SerializeField] private TMP_Text viewerTitle;
        [SerializeField] private PaintingView viewerView;
        [SerializeField] private TMP_Text viewerNote;
        [SerializeField] private Button use;
        [SerializeField] private TMP_Text useLabel;
        [SerializeField] private Button back;
        [SerializeField] private TMP_Text backLabel;

        private readonly PaintingSlot[] thumbnails = new PaintingSlot[PaintingCatalog.Count];
        private readonly PaintingSlot big = new PaintingSlot();
        private readonly HudText line = new HudText(48);
        private int viewing = -1;

        /// <summary>The painting open big, or -1 (a capture reads it).</summary>
        public int Viewing => viewing;

        public override string Validate()
        {
            if (cells == null || cells.Length != PaintingCatalog.Count || grid == null || summary == null || viewer == null
                || viewerTitle == null || viewerView == null || !viewerView.IsValid || viewerNote == null || use == null
                || useLabel == null || back == null || backLabel == null)
            {
                return "a piece of the album is missing";
            }

            foreach (Cell cell in cells)
            {
                if (cell.button == null || cell.view == null || !cell.view.IsValid || cell.chosen == null || cell.tag == null)
                {
                    return "a painting of the album is missing a piece";
                }
            }

            return null;
        }

        protected override void Listen()
        {
            for (int i = 0; i < thumbnails.Length; i++)
            {
                thumbnails[i] = new PaintingSlot();
                int index = i;
                cells[i].button.onClick.AddListener(() => OpenPainting(index));
            }

            use.onClick.AddListener(ToggleBackground);
            back.onClick.AddListener(CloseViewer);
        }

        public override void Opened()
        {
            CloseViewer();
        }

        public override void Refresh()
        {
            LineSession session = Menu.Session;
            if (session == null)
            {
                return;
            }

            PaintingProgress paintings = session.Paintings;
            for (int i = 0; i < cells.Length; i++)
            {
                int pieces = paintings.Count(i);
                Cell cell = cells[i];
                PaintingId id = PaintingCatalog.At(i);
                // The half-size image, and only of a painting the player has pieces of: a locked one is held as nothing.
                Sprite sprite = thumbnails[i].Set(pieces > 0 ? PaintingCatalog.SmallResource(id) : null);
                cell.view.Show(sprite, paintings, i);
                cell.button.interactable = pieces > 0;
                bool chosen = paintings.Chosen == i;
                cell.chosen.SetActive(chosen);
                if (chosen)
                {
                    cell.tag.text = GameTexts.Get("album.chosen");
                }
                else if (pieces == 0)
                {
                    cell.tag.text = GameTexts.Get("album.locked");
                }
                else if (pieces < PaintingCatalog.PiecesPerPainting)
                {
                    line.Clear();
                    line.Arg(0).Clear().Append(pieces);
                    line.Arg(1).Clear().Append(PaintingCatalog.PiecesPerPainting);
                    line.Format(GameTexts.Get("album.pieces")).WriteTo(cell.tag);
                }
                else
                {
                    cell.tag.text = GameTexts.Get(PaintingCatalog.NameKey(id));
                }
            }

            line.Clear();
            line.Arg(0).Clear().Append(paintings.CompleteCount);
            line.Arg(1).Clear().Append(PaintingCatalog.Count);
            line.Format(GameTexts.Get("album.done")).WriteTo(summary);
            if (viewing >= 0)
            {
                WriteViewer(paintings);
            }
        }

        public override void ReleasePictures()
        {
            CloseViewer();
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].view.Release();
                thumbnails[i].Clear();
            }
        }

        private void OnDisable()
        {
            // Backing out to the home panel hides the screen without closing the menu: the big image goes now.
            if (viewing >= 0 && Menu != null)
            {
                CloseViewer();
            }
        }

        /// <summary>Opens painting <paramref name="index"/> big (a tap on its thumbnail; a capture calls it too).</summary>
        public void OpenPainting(int index)
        {
            LineSession session = Menu.Session;
            if (session == null || session.Paintings.Count(index) == 0)
            {
                return;
            }

            Menu.RaiseTapped();
            viewing = index;
            PaintingProgress paintings = session.Paintings;
            Sprite sprite = big.Set(PaintingCatalog.Resource(PaintingCatalog.At(index), StageDetail.SmallPaintings));
            viewerView.Show(sprite, paintings, index);
            grid.SetActive(false);
            viewer.SetActive(true);
            WriteViewer(paintings);
        }

        private void WriteViewer(PaintingProgress paintings)
        {
            PaintingId id = PaintingCatalog.At(viewing);
            viewerTitle.text = GameTexts.Get(PaintingCatalog.NameKey(id));
            bool complete = paintings.IsComplete(viewing);
            use.gameObject.SetActive(complete);
            viewerNote.gameObject.SetActive(!complete);
            if (complete)
            {
                useLabel.text = GameTexts.Get(paintings.Chosen == viewing ? "album.remove" : "piece.use");
            }
            else
            {
                line.Clear();
                line.Arg(0).Clear().Append(paintings.Count(viewing));
                line.Arg(1).Clear().Append(PaintingCatalog.PiecesPerPainting);
                line.Format(GameTexts.Get("album.pieces")).WriteTo(viewerNote);
            }

            backLabel.text = GameTexts.Get("album.back");
        }

        private void ToggleBackground()
        {
            LineSession session = Menu.Session;
            if (session == null || viewing < 0)
            {
                return;
            }

            Menu.RaiseTapped();
            PaintingProgress paintings = session.Paintings;
            paintings.TryChoose(paintings.Chosen == viewing ? PaintingProgress.NoChoice : viewing);
            Refresh();
        }

        private void CloseViewer()
        {
            viewing = -1;
            big.Clear();
            viewerView.Release();
            viewer.SetActive(false);
            grid.SetActive(true);
        }
    }
}
