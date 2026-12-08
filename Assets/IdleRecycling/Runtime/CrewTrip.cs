using JungleDegree.StudioCast;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>What a Bibopzi is doing on the lot (decision D4); <see cref="HelperCrew.PoseOf"/> maps each to the cast's clip.</summary>
    public enum CrewMove
    {
        /// <summary>Waiting (the park's party).</summary>
        Stand = 0,
        /// <summary>Walking empty-handed to the junk.</summary>
        Walk = 1,
        /// <summary>Bending down and picking the load up.</summary>
        Pick = 2,
        /// <summary>Walking back with the load.</summary>
        Carry = 3,
        /// <summary>Throwing the load into the funnel (D5: it flies from the hands in an arc).</summary>
        Drop = 4,
        /// <summary>In cover from the villain's throw.</summary>
        Cover = 5,
        /// <summary>Hit by the throw and dented (D13): dizzy where it was hit, and again at the workshop while it is mended.</summary>
        Dizzy = 6,
        /// <summary>Dented, walking to the workshop or back from it (D13).</summary>
        Limp = 7,
    }

    /// <summary>
    /// One Bibopzi's round trip as a fraction of its length (decision D4): walk to the junk, pick a load up, carry it back,
    /// throw it into the funnel (D5). The pick and the throw take fixed shares; the two walks share the rest, the carry
    /// <c>carryRatio</c> times as long as the walk out (the kit's figures carry slower than they walk:
    /// <c>BibopziMoves.WalkSpeed / CarrySpeed</c>), so both legs cover the same ground. Pure, no state.
    /// </summary>
    public static class CrewTrip
    {
        /// <summary>Seconds a Bibopzi takes to pick a load up, and to throw it into the funnel (IR.4e: fixed times, the walks
        /// take the rest of the trip).</summary>
        public const float PickSeconds = 1.0f;
        public const float DropSeconds = 1.1f;

        /// <summary>
        /// The round trip to junk <paramref name="metres"/> from where the load is thrown in, at the cast's pace for a figure of
        /// <paramref name="figureSize"/> (out at <c>BibopziMoves.WalkSpeed</c>, back at <c>CarrySpeed</c>, both times the size),
        /// with the pick and the throw: the economy's trip times
        /// (<c>LineTuning</c>'s table per area) come from this, so the step never slides (IR.4e, T17).
        /// </summary>
        public static float TripSeconds(float metres, float figureSize) =>
            PickSeconds + DropSeconds
            + Mathf.Max(0f, metres) / Mathf.Max(0.01f, figureSize) * (1f / BibopziMoves.WalkSpeed + 1f / BibopziMoves.CarrySpeed);

        /// <summary>
        /// The move at <paramref name="progress"/> (0 to 1) of a trip, and in <paramref name="along"/> how far into that
        /// move it is (0 to 1).
        /// </summary>
        public static CrewMove Stage(float progress, float pickShare, float dropShare, out float along, float carryRatio = 1f)
        {
            pickShare = Mathf.Clamp(pickShare, 0f, 0.45f);
            dropShare = Mathf.Clamp(dropShare, 0f, 0.45f);
            carryRatio = Mathf.Clamp(carryRatio, 0.25f, 4f);
            progress = Mathf.Repeat(progress, 1f);
            float walking = 1f - pickShare - dropShare;
            float walk = walking / (1f + carryRatio);
            float carry = walking - walk;
            if (progress < walk)
            {
                along = progress / walk;
                return CrewMove.Walk;
            }

            progress -= walk;
            if (progress < pickShare)
            {
                along = progress / pickShare;
                return CrewMove.Pick;
            }

            progress -= pickShare;
            if (progress < carry)
            {
                along = progress / carry;
                return CrewMove.Carry;
            }

            progress -= carry;
            along = dropShare > 0f ? Mathf.Clamp01(progress / dropShare) : 1f;
            return CrewMove.Drop;
        }

        /// <summary>Shares of the throw (the drop move): the load leaves the hands here, after the swing...</summary>
        public const float ThrowLeaves = 0.3f;

        /// <summary>...and lands in the funnel here; the rest is the follow-through.</summary>
        public const float ThrowLands = 0.8f;

        /// <summary>
        /// Where a load thrown from <paramref name="hands"/> to <paramref name="mouth"/> is at <paramref name="along"/> of the
        /// drop move: held up while the Bibopzi swings, then a parabola <paramref name="height"/> over the straight line.
        /// False once it has landed (nothing to draw).
        /// </summary>
        public static bool Thrown(Vector3 hands, Vector3 mouth, float along, float height, out Vector3 position)
        {
            if (along >= ThrowLands)
            {
                position = mouth;
                return false;
            }

            float t = Mathf.Clamp01((along - ThrowLeaves) / (ThrowLands - ThrowLeaves));
            position = Vector3.Lerp(hands, mouth, t) + Vector3.up * (4f * height * t * (1f - t));
            return true;
        }

        /// <summary>Degrees about Y that face the walk from <paramref name="from"/> to <paramref name="to"/> (0 faces the camera, +Z).</summary>
        public static float Facing(Vector3 from, Vector3 to, float fallback)
        {
            float dx = to.x - from.x;
            float dz = to.z - from.z;
            return dx * dx + dz * dz < 1e-6f ? fallback : Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
        }
    }
}
