using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The crew (D23): who is working (the specials first, as on the lot), the hats to change among the ones owned and the
    /// three special Bibopzis. Nothing is bought here: a hat not owned or a special out of the crew opens the shop on it.
    /// </summary>
    public sealed class CrewScreen : MenuScreen
    {
        [Serializable]
        public struct Special
        {
            public Image picture;
            public TMP_Text name;
            public TMP_Text deed;
            public Button button;
            public Image face;
            public TMP_Text label;
        }

        [SerializeField] private Image[] lineUp = new Image[0];
        [SerializeField] private TMP_Text working;
        [SerializeField] private ShopScreen.Thumb[] hats = new ShopScreen.Thumb[ShopCatalog.Slots];
        [SerializeField] private Special[] specials = new Special[LineTuning.SpecialCount];

        private readonly HudText workingText = new HudText(64);

        public override string Validate()
        {
            if (working == null || lineUp.Length == 0 || hats.Length != ShopCatalog.Slots || specials.Length != LineTuning.SpecialCount)
            {
                return "a piece of the crew's screen is missing";
            }

            foreach (Image figure in lineUp)
            {
                if (figure == null)
                {
                    return "a figure of the crew is missing";
                }
            }

            foreach (ShopScreen.Thumb hat in hats)
            {
                if (hat.button == null || hat.selected == null || hat.picture == null || hat.locked == null || hat.tag == null)
                {
                    return "a crew hat is missing a piece";
                }
            }

            foreach (Special special in specials)
            {
                if (special.picture == null || special.name == null || special.deed == null || special.button == null
                    || special.face == null || special.label == null)
                {
                    return "a special's row is missing a piece";
                }
            }

            return null;
        }

        protected override void Listen()
        {
            for (int i = 0; i < hats.Length; i++)
            {
                int hat = i;
                hats[i].button.onClick.AddListener(() => PickHat(hat));
            }

            for (int i = 0; i < specials.Length; i++)
            {
                int slot = i;
                specials[i].button.onClick.AddListener(() => SeeSpecial(slot));
            }
        }

        public override void Refresh()
        {
            WorldLoop loop = Menu.Session.Loop;
            int helpers = Menu.Session.Helpers;
            workingText.Arg(0).Clear().Append(helpers);
            workingText.Clear().Format(GameTexts.Get("crew.working")).WriteTo(working);

            // The line up: the owned specials first, then the crew's colour, as many as work (the screen holds up to its slots).
            int shown = 0;
            for (int i = 0; i < LineTuning.SpecialCount && shown < Math.Min(helpers, lineUp.Length); i++)
            {
                if (ShopCatalog.State(loop, ShopTab.Specials, i) == ItemState.InCrew)
                {
                    Figure(lineUp[shown++], loop.Hat, 1 + i);
                }
            }

            while (shown < Math.Min(helpers, lineUp.Length))
            {
                Figure(lineUp[shown++], loop.Hat, 0);
            }

            for (int i = 0; i < lineUp.Length; i++)
            {
                lineUp[i].gameObject.SetActive(i < shown);
            }

            for (int i = 0; i < hats.Length; i++)
            {
                ShopScreen.Thumb hat = hats[i];
                bool owned = loop.OwnsHat(i);
                Figure(hat.picture, i, 0);
                hat.selected.SetActive(loop.Hat == i);
                hat.locked.SetActive(!owned);
                hat.tag.text = GameTexts.Get(ShopCatalog.Name(ShopTab.Hats, i));
            }

            for (int i = 0; i < specials.Length; i++)
            {
                Special special = specials[i];
                bool here = ShopCatalog.State(loop, ShopTab.Specials, i) == ItemState.InCrew;
                Figure(special.picture, loop.Hat, 1 + i);
                special.name.text = GameTexts.Get(ShopLooks.SpecialNames[i]);
                special.deed.text = GameTexts.Get(ShopLooks.SpecialDeeds[i]);
                special.label.text = GameTexts.Get(here ? "seeds.in_crew" : "crew.see_in_shop");
                Menu.Face(special.face, special.label, !here);
            }
        }

        public override void ReleasePictures()
        {
            foreach (Image figure in lineUp)
            {
                figure.sprite = null;
            }

            foreach (ShopScreen.Thumb hat in hats)
            {
                hat.picture.sprite = null;
            }

            foreach (Special special in specials)
            {
                special.picture.sprite = null;
            }
        }

        private void Figure(Image image, int hat, int body)
        {
            image.sprite = Menu.Picture(ShopCatalog.Figure(hat, body));
            image.enabled = image.sprite != null;
        }

        private void PickHat(int hat)
        {
            if (Menu.Session.Loop.OwnsHat(hat))
            {
                Menu.RaiseHat(hat);
            }
            else
            {
                OpenShop(ShopTab.Hats, hat);
            }
        }

        private void SeeSpecial(int slot)
        {
            if (ShopCatalog.State(Menu.Session.Loop, ShopTab.Specials, slot) != ItemState.InCrew)
            {
                OpenShop(ShopTab.Specials, slot);
            }
        }

        private void OpenShop(ShopTab tab, int slot)
        {
            Menu.RaiseTapped();
            Menu.Screen<ShopScreen>().Show(tab, slot);
            Menu.Open(MenuPage.Shop);
        }
    }
}
