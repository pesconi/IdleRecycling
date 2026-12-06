using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Keeps the line the same size on every portrait phone: the camera's horizontal field of view is fixed and the
    /// vertical one follows the screen's shape. A phone taller than the reference shape shows more of the lot, and the
    /// camera tilts to share that extra: the top edge moves up by <see cref="TopShare"/> of it, the bottom edge down by the
    /// rest (D5: the line lies at the bottom, just over the HUD, so most of the extra goes to the field and the villain).
    /// Recomputed only when the shape changes (a frame allocates nothing).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class PortraitFraming : MonoBehaviour
    {
        [Tooltip("Degrees across the screen's width.")]
        [Range(5f, 120f)] [SerializeField] private float horizontalFov = 20f;

        [Tooltip("Degrees below the horizon the camera looks on the reference shape.")]
        [Range(0f, 90f)] [SerializeField] private float pitch = 45f;

        [Tooltip("Heading of the camera, degrees about the vertical.")]
        [SerializeField] private float yaw;

        [Tooltip("Width / height of the shape the pitch is set for (16:9 portrait, the shortest of the four).")]
        [Range(0.3f, 1f)] [SerializeField] private float referenceAspect = 9f / 16f;

        [Tooltip("Share of a taller phone's extra view that goes to the top of the screen; the rest goes to the bottom.")]
        [Range(0f, 1f)] [SerializeField] private float topShare = 0.6f;

        private Camera view;
        private float framedAspect = -1f;

        public float HorizontalFov => horizontalFov;
        public float TopShare => topShare;

        /// <summary>The vertical field of view (degrees) that shows <paramref name="horizontalDegrees"/> across a screen of <paramref name="aspect"/> (width / height).</summary>
        public static float VerticalFov(float horizontalDegrees, float aspect)
        {
            float halfWidth = Mathf.Tan(horizontalDegrees * 0.5f * Mathf.Deg2Rad);
            return 2f * Mathf.Atan(halfWidth / Mathf.Max(0.01f, aspect)) * Mathf.Rad2Deg;
        }

        /// <summary>The camera's pitch on a screen of <paramref name="aspect"/>: the reference pitch, turned down by the
        /// part of the extra view that goes to the bottom.</summary>
        public static float PitchFor(float referencePitch, float horizontalDegrees, float referenceAspect, float aspect, float topShare)
        {
            float extra = VerticalFov(horizontalDegrees, aspect) - VerticalFov(horizontalDegrees, referenceAspect);
            return referencePitch + extra * (0.5f - topShare);
        }

        /// <summary>Frames the camera for <paramref name="aspect"/> (captures call it for a render texture's shape).</summary>
        public void Frame(float aspect)
        {
            if (view == null)
            {
                view = GetComponent<Camera>();
            }

            view.fieldOfView = VerticalFov(horizontalFov, aspect);
            transform.rotation = Quaternion.Euler(PitchFor(pitch, horizontalFov, referenceAspect, aspect, topShare), yaw, 0f);
            framedAspect = aspect;
        }

        private void LateUpdate()
        {
            if (view == null)
            {
                view = GetComponent<Camera>();
            }

            float aspect = view.aspect;
            if (!Mathf.Approximately(aspect, framedAspect))
            {
                Frame(aspect);
            }
        }
    }
}
