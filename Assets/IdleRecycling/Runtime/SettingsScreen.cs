using System;
using JungleDegree.StudioKit.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The settings (D23): music, sounds and vibration (the kit's own switches, kept under their own preferences, never in the
    /// line's save), the ads' privacy choices when Google asks for that way back, the privacy policy once it has a page
    /// (IR.9) and the game's version.
    /// </summary>
    public sealed class SettingsScreen : MenuScreen
    {
        [Serializable]
        public struct Switch
        {
            public Button button;
            public Image face;
            public TMP_Text label;
        }

        [Tooltip("Music, sounds, vibration.")]
        [SerializeField] private Switch[] switches = new Switch[3];
        [SerializeField] private Button privacyAds;
        [SerializeField] private Button policy;
        [SerializeField] private TMP_Text version;
        [Tooltip("The privacy policy's page (https); empty hides its button.")]
        [SerializeField] private string policyUrl = "";

        private readonly HudText versionText = new HudText(96);
        private string appVersion;

        public override string Validate()
        {
            if (switches.Length != 3 || privacyAds == null || policy == null || version == null)
            {
                return "a piece of the settings is missing";
            }

            foreach (Switch one in switches)
            {
                if (one.button == null || one.face == null || one.label == null)
                {
                    return "a settings switch is missing a piece";
                }
            }

            return policyUrl.Length == 0 || policyUrl.StartsWith("https://", StringComparison.Ordinal)
                ? null
                : "the privacy policy's page must be https";
        }

        protected override void Listen()
        {
            switches[0].button.onClick.AddListener(() => Toggle(() => GameAudio.SetMusicMuted(!GameAudio.MusicMuted)));
            switches[1].button.onClick.AddListener(() => Toggle(() => GameAudio.SetSoundMuted(!GameAudio.SoundMuted)));
            switches[2].button.onClick.AddListener(() => Toggle(() => GameHaptics.SetEnabled(!GameHaptics.Enabled)));
            privacyAds.onClick.AddListener(() =>
            {
                Menu.RaiseTapped();
                Menu.RaisePrivacy();
            });
            policy.onClick.AddListener(() =>
            {
                Menu.RaiseTapped();
                Application.OpenURL(policyUrl);
            });
        }

        private void Toggle(Action flip)
        {
            flip();
            Menu.RaiseTapped(); // after the switch: a sound turned on is heard
            Refresh();
        }

        public override void Refresh()
        {
            Write(switches[0], !GameAudio.MusicMuted, "settings.on", "settings.off");
            Write(switches[1], !GameAudio.SoundMuted, "settings.on.plural", "settings.off.plural");
            Write(switches[2], GameHaptics.Enabled, "settings.on", "settings.off");
            privacyAds.gameObject.SetActive(Menu.PrivacyOptionsRequired);
            policy.gameObject.SetActive(policyUrl.Length > 0);
            // Read once: the property makes a new string on every call.
            appVersion ??= Application.version;
            versionText.Arg(0).Clear().Append(appVersion);
            versionText.Clear().Format(GameTexts.Get("settings.version")).WriteTo(version);
        }

        private void Write(Switch one, bool on, string onKey, string offKey)
        {
            one.label.text = GameTexts.Get(on ? onKey : offKey);
            Menu.Face(one.face, one.label, on);
        }
    }
}
