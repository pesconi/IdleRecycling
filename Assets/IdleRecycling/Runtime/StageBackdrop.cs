using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The painting the player chose, behind the stage (IR.15d): one quad that rides the main camera near its far plane and
    /// fills the view, drawn only where no lot, hill or machine is in front (the shader writes depth). No choice = the quad is
    /// off and the sky is the sky of the world, as before. One image at a time: choosing another, or changing the quality
    /// step's image size (T53), loads the new one and lets the old one go; only an event does that, never a frame. The cover
    /// of the image (it fills the view, cropping the long side) is recalculated only when the view's shape changes.
    /// </summary>
    public sealed class StageBackdrop : MonoBehaviour
    {
        private static readonly int CoverId = Shader.PropertyToID("_Cover");
        private static readonly int MapId = Shader.PropertyToID("_BaseMap");

        [SerializeField] private Camera view;
        [SerializeField] private MeshRenderer quad;
        [Tooltip("The material the quad shows; copied once, so the asset is never changed.")]
        [SerializeField] private Material material;
        [Tooltip("How far in front of the camera the quad stands, as a share of the far plane: just inside it.")]
        [Range(0.5f, 0.99f)] [SerializeField] private float depthShare = 0.97f;

        private readonly PaintingSlot image = new PaintingSlot();
        private Material own;
        private int chosen = PaintingProgress.NoChoice;
        private bool small;
        private float shownFov = -1f;
        private float shownAspect = -1f;

        /// <summary>The painting behind the stage, or -1 (a test and a capture read it).</summary>
        public int Chosen => chosen;

        public bool IsValid => view != null && quad != null && material != null;

        private void Awake() => Prepare();

        // Awake does not run for a scene built outside play mode (a capture, a test), so the first choice prepares it too.
        private bool Prepare()
        {
            if (own != null)
            {
                return true;
            }

            if (!IsValid)
            {
                Debug.LogError("[StageBackdrop] the camera, the quad or the material is missing", this);
                enabled = false;
                return false;
            }

            own = new Material(material) { name = "PaintingBackdrop (run)" };
            quad.sharedMaterial = own;
            quad.enabled = false;
            return true;
        }

        private void OnDestroy()
        {
            image.Clear();
            if (own != null)
            {
                Destroy(own);
            }
        }

        /// <summary>Shows painting <paramref name="index"/> behind the stage (-1: none). The same choice at the same size costs nothing.</summary>
        public void Choose(int index)
        {
            if (!enabled || !Prepare())
            {
                return;
            }

            bool nowSmall = StageDetail.SmallPaintings;
            if (index == chosen && nowSmall == small)
            {
                return;
            }

            chosen = index;
            small = nowSmall;
            Sprite sprite = image.Set(index >= 0 ? PaintingCatalog.Resource(PaintingCatalog.At(index), small) : null);
            quad.enabled = sprite != null;
            own.SetTexture(MapId, sprite != null ? sprite.texture : null);
            shownFov = -1f; // the cover depends on the image's shape
            Fit();
        }

        private void LateUpdate()
        {
            if (chosen >= 0 && StageDetail.SmallPaintings != small)
            {
                Choose(chosen); // the quality step changed the image's size: one load, not one per frame
            }

            Fit();
        }

        // Places and covers the quad; only when the view's shape changed (a capture or a test, where LateUpdate does not run,
        // gets it from Choose).
        private void Fit()
        {
            if (!quad.enabled)
            {
                return;
            }

            float fov = view.fieldOfView;
            float aspect = view.aspect;
            if (fov == shownFov && aspect == shownAspect)
            {
                return;
            }

            shownFov = fov;
            shownAspect = aspect;
            float distance = view.farClipPlane * depthShare;
            float height = 2f * distance * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
            Transform t = quad.transform;
            t.localPosition = new Vector3(0f, 0f, distance);
            t.localRotation = Quaternion.identity;
            t.localScale = new Vector3(height * aspect, height, 1f);

            // "Cover": the image fills the view and the long side is cropped, centred.
            float picture = (float)PaintingCatalog.PixelWidth / PaintingCatalog.PixelHeight;
            float scaleX = Mathf.Min(1f, aspect / picture);
            float scaleY = Mathf.Min(1f, picture / aspect);
            own.SetVector(CoverId, new Vector4((1f - scaleX) * 0.5f, (1f - scaleY) * 0.5f, scaleX, scaleY));
        }
    }
}
