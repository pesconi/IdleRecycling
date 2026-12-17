using System;
using JungleDegree.StudioKit.Toon;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Everything only one world has (D18; memory per world, IR.5c), on the root of that world's prefab
    /// (<c>Resources/Worlds</c>): its ground, backdrop and apron, the revival of its park, its villain and the villain's bed,
    /// its own machine on the line in its four models (the Praia's washer, the Ferro-velho's magnet) with the piece that
    /// spins, the backdrop's ink the quality's lowest steps leave out, its light and palette, and its music. <see cref="WorldScenery"/> loads it when its world is shown and unloads it when another is: the other worlds'
    /// art and sound are never in memory. Nothing here points outside the prefab (the builder checks it).
    /// </summary>
    public sealed class WorldSet : MonoBehaviour
    {
        [SerializeField] private MontaoView villain;
        [SerializeField] private TerrainRevival revival;
        [SerializeField] private ToonVinylLook light;
        [SerializeField] private ToonPalette palette;
        [Tooltip("The backdrop's ink: off on the quality's simple-outline steps.")]
        [SerializeField] private Renderer[] ink = Array.Empty<Renderer>();
        [Tooltip("The world's music, looped while the line works (IR.16c); it leaves memory with the world.")]
        [SerializeField] private AudioClip music;
        [Tooltip("How loud it plays: the track's own level as data, tuned by ear against the effects.")]
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;

        [Header("The world's own machine (none: the Lixão)")]
        [Tooltip("The machine's index on the line (LineMachines.Washer, LineMachines.Magnet), -1 for none.")]
        [SerializeField] private int machine = -1;
        [Tooltip("Its models in order, each a group at the machine's place on the line.")]
        [SerializeField] private GameObject[] machineModels = Array.Empty<GameObject>();
        [Tooltip("The piece of each model that spins while junk runs under it (the washer's brush, the magnet's drum), in model order.")]
        [SerializeField] private Transform[] spinners = Array.Empty<Transform>();
        [Tooltip("The axis the spinners turn about, in their own frame.")]
        [SerializeField] private Vector3 spinAxis = Vector3.forward;

        [Header("The villain's sweep across the field (none: the Montão only throws)")]
        [Tooltip("The Marolão's wave or the Ferrugão's rolling scrap: hidden until its tantrum (TantrumView moves it).")]
        [SerializeField] private Transform sweep;
        [Tooltip("The rolling pieces under the sweep, turned about their x axis as they roll, and each one's radius in metres.")]
        [SerializeField] private Transform[] rollers = Array.Empty<Transform>();
        [SerializeField] private float[] rollerRadii = Array.Empty<float>();

        [Header("The park's showcase (IR.34b, D47)")]
        [Tooltip("The ground point that sits on the screen's bottom edge in the clean park: in front of it the machinery stays out of the frame.")]
        [SerializeField] private Vector3 showcaseBottom = new Vector3(0f, 0f, -1.2f);
        [Tooltip("The point that sits on the screen's top edge: the park's far edge, so the scenery fills the screen up to it.")]
        [SerializeField] private Vector3 showcaseTop = new Vector3(0f, 4f, -11f);

        private int inkShown = -1;

        public Vector3 ShowcaseBottom => showcaseBottom;
        public Vector3 ShowcaseTop => showcaseTop;

        public MontaoView Villain => villain;
        public TerrainRevival Revival => revival;
        public ToonVinylLook Light => light;
        public ToonPalette Palette => palette;
        public Renderer[] Ink => ink;
        public AudioClip Music => music;
        public float MusicVolume => musicVolume;
        public int Machine => machine;
        public GameObject[] MachineModels => machineModels;
        public Transform[] Spinners => spinners;
        public Vector3 SpinAxis => spinAxis;
        public Transform Sweep => sweep;
        public Transform[] Rollers => rollers;
        public float[] RollerRadii => rollerRadii;

        public string Validate()
        {
            if (villain == null || revival == null || light == null || palette == null || ink == null)
            {
                return "a world needs its villain, revival, light and palette";
            }

            if (music == null)
            {
                return "a world needs its music";
            }

            if (machine >= 0 && (machineModels == null || machineModels.Length != LineMachines.LastModel + 1
                || spinners == null || spinners.Length != machineModels.Length || spinAxis.sqrMagnitude < 1e-6f))
            {
                return "a world's machine needs its four models, a spinner each and an axis";
            }

            if (machine >= 0)
            {
                for (int i = 0; i < machineModels.Length; i++)
                {
                    if (machineModels[i] == null || spinners[i] == null)
                    {
                        return "a world's machine model or spinner is missing";
                    }
                }
            }

            if (rollers == null || rollerRadii == null || rollers.Length != rollerRadii.Length || (rollers.Length > 0 && sweep == null))
            {
                return "a world's rolling pieces need the sweep they roll with and a radius each";
            }

            foreach (Transform roller in rollers)
            {
                if (roller == null)
                {
                    return "a rolling piece is missing";
                }
            }

            return villain.Validate() ?? revival.Validate() ?? light.Validate() ?? palette.Validate();
        }

        // The backdrop's ink follows the quality's step (StageDetail, set by AdaptiveQuality): a bool read a frame, a change only on a step.
        private void LateUpdate()
        {
            int on = StageDetail.SimpleOutlines ? 0 : 1;
            if (on == inkShown)
            {
                return;
            }

            inkShown = on;
            foreach (Renderer renderer in ink)
            {
                if (renderer != null)
                {
                    renderer.enabled = on == 1;
                }
            }
        }
    }
}
