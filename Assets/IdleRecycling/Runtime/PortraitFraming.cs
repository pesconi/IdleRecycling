using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Frames the lot on every portrait phone (IR.4e): the camera's horizontal field of view is fixed (the line keeps its
    /// width) and the vertical one follows the screen's shape; the camera tilts so the line's lowest edge (the truck) sits
    /// just over the HUD (D5: the line at the bottom, over the money) and the field fills the rest up to the villain. On a
    /// screen too short for the villain's top to stay under the tantrum's banner (16:9), the camera also moves back from
    /// <see cref="pivot"/> until it fits, so the whole scene shows a little smaller there (decision T17, a technical
    /// exception to T10). The world is the same on every phone: only the camera changes. Recomputed only when the shape or
    /// the safe area changes (a frame allocates nothing).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class PortraitFraming : MonoBehaviour
    {
        /// <summary>How far the camera may move back at most (the line at 1/1.3 of its size).</summary>
        public const float MostDistance = 1.3f;

        /// <summary>With the home panel's title over the top (IR.26) the scene may step back further, so the villain stays under it.</summary>
        public const float HomeMostDistance = 1.8f;

        [Tooltip("Degrees across the screen's width.")]
        [Range(5f, 120f)] [SerializeField] private float horizontalFov = 22f;

        [Tooltip("Heading of the camera, degrees about the vertical.")]
        [SerializeField] private float yaw = 180f;

        [Tooltip("Where the camera stands on a tall enough screen.")]
        [SerializeField] private Vector3 basePosition = new Vector3(0f, 15f, 14f);

        [Tooltip("The point the camera moves away from when the screen is too short (the lot's middle).")]
        [SerializeField] private Vector3 pivot = Vector3.zero;

        [Tooltip("The line's lowest edge on the ground, nearest the camera: it sits on the HUD's top.")]
        [SerializeField] private Vector3 lineBottom = new Vector3(0f, 0f, 3.35f);

        [Tooltip("The HUD's top over the safe area's bottom, canvas units (with a small margin).")]
        [SerializeField, Min(0f)] private float hudTop = 582f;

        [Tooltip("The villain's top: it stays under the tantrum's banner.")]
        [SerializeField] private Vector3 villainTop = new Vector3(0f, 2.4f, -8.7f);

        [Tooltip("The tantrum banner's bottom under the safe area's top, canvas units (with a small margin).")]
        [SerializeField, Min(0f)] private float bannerBottom = 168f;

        [Tooltip("The canvas's width in units (the HUD scales with the screen's width).")]
        [SerializeField, Min(1f)] private float canvasWidth = 1080f;

        private Camera view;
        private float framedAspect = -1f;
        private Rect framedSafe;
        private float titleZone;
        private float stackZone;
        private float framedZone;
        private float framedStack;
        private bool settling;
        private bool homeUp;
        private Vector3 targetPosition;
        private float targetPitch;
        private float targetDistance;
        private bool showcaseUp;
        private bool framedShowcase;
        private Vector3 showcaseBottom;
        private Vector3 showcaseTop;
        private float followRate = HomeFollow;

        /// <summary>How fast the camera eases to a new framing (the title's zone), and to the showcase (slower: a glide).</summary>
        public const float HomeFollow = 9f;
        public const float ShowcaseFollow = 2.6f;

        /// <summary>The camera never comes closer than this (a multiple of the base distance) in the showcase, so the scene's width keeps showing.</summary>
        public const float ShowcaseNearest = 0.62f;

        public float HorizontalFov => horizontalFov;

        /// <summary>Whether the park's showcase framing is the one asked for (IR.34b).</summary>
        public bool Showcase => showcaseUp;

        /// <summary>The camera's distance from <see cref="pivot"/> in the last framing, as a multiple of the base one.</summary>
        public float Distance { get; private set; } = 1f;

        /// <summary>The vertical field of view (degrees) that shows <paramref name="horizontalDegrees"/> across a screen of <paramref name="aspect"/> (width / height).</summary>
        public static float VerticalFov(float horizontalDegrees, float aspect)
        {
            float halfWidth = Mathf.Tan(horizontalDegrees * 0.5f * Mathf.Deg2Rad);
            return 2f * Mathf.Atan(halfWidth / Mathf.Max(0.01f, aspect)) * Mathf.Rad2Deg;
        }

        /// <summary>Degrees below the horizon from <paramref name="camera"/> to <paramref name="point"/>, looking along <paramref name="yawDegrees"/>.</summary>
        public static float Depression(Vector3 camera, Vector3 point, float yawDegrees)
        {
            Vector3 ahead = Quaternion.Euler(0f, yawDegrees, 0f) * Vector3.forward;
            float along = Vector3.Dot(point - camera, ahead);
            return Mathf.Atan2(camera.y - point.y, along) * Mathf.Rad2Deg;
        }

        /// <summary>The pitch (degrees down) that shows <paramref name="point"/> at <paramref name="viewportY"/> (0 bottom, 1 top).</summary>
        public static float PitchToPin(Vector3 camera, Vector3 point, float viewportY, float verticalFov, float yawDegrees)
        {
            float halfTan = Mathf.Tan(verticalFov * 0.5f * Mathf.Deg2Rad);
            return Depression(camera, point, yawDegrees) - Mathf.Atan((1f - 2f * viewportY) * halfTan) * Mathf.Rad2Deg;
        }

        /// <summary>Where <paramref name="point"/> shows on the screen's height (0 bottom, 1 top) from a camera at <paramref name="pitch"/>.</summary>
        public static float ViewportY(Vector3 camera, float pitch, Vector3 point, float verticalFov, float yawDegrees)
        {
            float below = (Depression(camera, point, yawDegrees) - pitch) * Mathf.Deg2Rad;
            return 0.5f - Mathf.Tan(below) / (2f * Mathf.Tan(verticalFov * 0.5f * Mathf.Deg2Rad));
        }

        /// <summary>
        /// The framing for a screen of <paramref name="aspect"/> whose safe area leaves <paramref name="safeBottom"/> and
        /// <paramref name="safeTop"/> of its height out: the camera's position and pitch, and its distance as a multiple of
        /// the base one (1 when the villain fits).
        /// </summary>
        public void Solve(float aspect, float safeBottom, float safeTop, out Vector3 position, out float pitch, out float distance) =>
            Solve(aspect, safeBottom, safeTop, 0f, 0f, out position, out pitch, out distance);

        /// <summary>
        /// As above, with a free zone of <paramref name="titleUnits"/> canvas units under the safe area's top (the home panel's
        /// title, IR.26): the villain's top stays under it, the scene stepping back as far as <see cref="HomeMostDistance"/>.
        /// </summary>
        public void Solve(float aspect, float safeBottom, float safeTop, float titleUnits, float stackUnits, out Vector3 position, out float pitch, out float distance)
        {
            float vertical = VerticalFov(horizontalFov, aspect);
            float unit = aspect / canvasWidth; // one canvas unit, as a share of the screen's height
            float bottom = safeBottom + Mathf.Max(hudTop, stackUnits) * unit;
            float top = 1f - safeTop - Mathf.Max(bannerBottom, titleUnits) * unit;
            distance = 1f;
            if (!Fits(distance, vertical, bottom, top, out position, out pitch))
            {
                float near = 1f, far = titleUnits > bannerBottom ? HomeMostDistance : MostDistance;
                for (int step = 0; step < 24; step++)
                {
                    float middle = 0.5f * (near + far);
                    if (Fits(middle, vertical, bottom, top, out _, out _))
                    {
                        far = middle;
                    }
                    else
                    {
                        near = middle;
                    }
                }

                distance = far;
                Fits(distance, vertical, bottom, top, out position, out pitch);
            }
        }

        /// <summary>
        /// The park's showcase framing (IR.34b, D47): the whole screen is the scene. <paramref name="bottomPoint"/> (a ground
        /// point in front of the park, which the machinery stands behind the camera's edge of) sits on the screen's bottom edge
        /// and <paramref name="topPoint"/> (the park's far edge) on its top edge, the camera coming closer or going back along
        /// the base line until both fit. The machinery, in front of the bottom point, is out of the frame.
        /// </summary>
        public void SolveShowcase(float aspect, float safeBottom, float safeTop, Vector3 bottomPoint, Vector3 topPoint,
            out Vector3 position, out float pitch, out float distance)
        {
            float vertical = VerticalFov(horizontalFov, aspect);
            float top = 1f - safeTop;
            float near = ShowcaseNearest, far = MostDistance;
            for (int step = 0; step < 24; step++)
            {
                float middle = 0.5f * (near + far);
                Vector3 at = pivot + (basePosition - pivot) * middle;
                float tilt = PitchToPin(at, bottomPoint, safeBottom, vertical, yaw);
                if (ViewportY(at, tilt, topPoint, vertical, yaw) >= top)
                {
                    near = middle; // the far edge is still past the top: step back
                }
                else
                {
                    far = middle;
                }
            }

            distance = far;
            position = pivot + (basePosition - pivot) * distance;
            pitch = PitchToPin(position, bottomPoint, safeBottom, vertical, yaw);
        }

        /// <summary>
        /// The clean park takes the whole screen (IR.34b, D47): the camera glides (or cuts, in reduced motion) to the framing
        /// that leaves the machinery out; false gives the line's framing back. The two points are the world's own data.
        /// </summary>
        public void SetShowcase(bool up, Vector3 bottomPoint, Vector3 topPoint)
        {
            showcaseUp = up;
            showcaseBottom = bottomPoint;
            showcaseTop = topPoint;
        }

        private void SolveNow(float aspect, float safeBottom, float safeTop, out Vector3 position, out float pitch, out float distance)
        {
            if (showcaseUp)
            {
                SolveShowcase(aspect, safeBottom, safeTop, showcaseBottom, showcaseTop, out position, out pitch, out distance);
            }
            else
            {
                Solve(aspect, safeBottom, safeTop, titleZone, stackZone, out position, out pitch, out distance);
            }
        }

        private bool Fits(float distance, float vertical, float bottom, float top, out Vector3 position, out float pitch)
        {
            position = pivot + (basePosition - pivot) * distance;
            pitch = PitchToPin(position, lineBottom, bottom, vertical, yaw);
            return ViewportY(position, pitch, villainTop, vertical, yaw) <= top;
        }

        /// <summary>Frames the camera for <paramref name="aspect"/> with no safe-area insets (captures call it for a render texture's shape).</summary>
        public void Frame(float aspect) => Frame(aspect, 0f, 0f);

        /// <summary>The aspect (width / height) of the last framing.</summary>
        public float Aspect => framedAspect;

        /// <summary>Raised after each framing, with the aspect (the home panel fits its title to the screen's shape).</summary>
        public event System.Action<float> Framed;

        /// <summary>
        /// While the home panel is up its title and its stack of buttons take the top and the bottom (<see cref="HomeLayout"/>)
        /// and the camera leaves them free; false gives them back. The camera eases to the new framing.
        /// </summary>
        public void SetHome(bool up)
        {
            homeUp = up;
            titleZone = ZoneFor(framedAspect);
            stackZone = up ? HomeLayout.StackZone : 0f;
        }

        private float ZoneFor(float aspect) => homeUp ? HomeLayout.TitleZone(aspect) : 0f;

        public void Frame(float aspect, float safeBottom, float safeTop)
        {
            if (view == null)
            {
                view = GetComponent<Camera>();
            }

            titleZone = ZoneFor(aspect);
            SolveNow(aspect, safeBottom, safeTop, out Vector3 position, out float pitch, out float distance);
            view.fieldOfView = VerticalFov(horizontalFov, aspect);
            transform.SetPositionAndRotation(position, Quaternion.Euler(pitch, yaw, 0f));
            Distance = distance;
            framedAspect = aspect;
            Framed?.Invoke(aspect);
        }

        private void LateUpdate()
        {
            if (view == null)
            {
                view = GetComponent<Camera>();
            }

            float aspect = view.aspect;
            Rect safe = Screen.safeArea;
            if (Mathf.Approximately(aspect, framedAspect) && safe == framedSafe)
            {
                if (!Mathf.Approximately(titleZone, framedZone) || !Mathf.Approximately(stackZone, framedStack) || showcaseUp != framedShowcase)
                {
                    followRate = showcaseUp != framedShowcase ? ShowcaseFollow : HomeFollow;
                    framedZone = titleZone;
                    framedStack = stackZone;
                    framedShowcase = showcaseUp;
                    float h = Mathf.Max(1f, Screen.height);
                    SolveNow(aspect, safe.yMin / h, (h - safe.yMax) / h, out targetPosition, out targetPitch, out targetDistance);
                    settling = true;
                }

                if (settling)
                {
                    Settle();
                }

                return;
            }

            framedSafe = safe;
            framedZone = titleZone;
            framedStack = stackZone;
            framedShowcase = showcaseUp;
            settling = false;
            float height = Mathf.Max(1f, Screen.height);
            Frame(aspect, safe.yMin / height, (height - safe.yMax) / height);
        }

        // Eases the camera to the target framing (the title's zone came or went); a frame allocates nothing.
        private void Settle()
        {
            Transform eye = transform;
            float follow = ReduceMotion.Active ? 1f : 1f - Mathf.Exp(-followRate * Time.unscaledDeltaTime);
            Vector3 position = Vector3.Lerp(eye.position, targetPosition, follow);
            float pitch = Mathf.LerpAngle(eye.eulerAngles.x, targetPitch, follow);
            Distance = Mathf.Lerp(Distance, targetDistance, follow);
            if ((position - targetPosition).sqrMagnitude < 1e-6f && Mathf.Abs(Mathf.DeltaAngle(pitch, targetPitch)) < 0.01f)
            {
                position = targetPosition;
                pitch = targetPitch;
                Distance = targetDistance;
                settling = false;
            }

            eye.SetPositionAndRotation(position, Quaternion.Euler(pitch, yaw, 0f));
        }
    }
}
