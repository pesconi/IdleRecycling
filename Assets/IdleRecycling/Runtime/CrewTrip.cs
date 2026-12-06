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
        /// <summary>Tipping the load into the funnel.</summary>
        Drop = 4,
        /// <summary>In cover from the villain's throw.</summary>
        Cover = 5,
        /// <summary>Hit by the throw: dizzy for a moment, then slow.</summary>
        Dizzy = 6,
    }

    /// <summary>
    /// One Bibopzi's round trip as a fraction of its length (decision D4): walk to the junk, pick a load up, carry it back,
    /// tip it into the funnel. The pick and the drop take fixed shares; the two walks share the rest. Pure, no state.
    /// </summary>
    public static class CrewTrip
    {
        /// <summary>
        /// The move at <paramref name="progress"/> (0 to 1) of a trip, and in <paramref name="along"/> how far into that
        /// move it is (0 to 1).
        /// </summary>
        public static CrewMove Stage(float progress, float pickShare, float dropShare, out float along)
        {
            pickShare = Mathf.Clamp(pickShare, 0f, 0.45f);
            dropShare = Mathf.Clamp(dropShare, 0f, 0.45f);
            progress = Mathf.Repeat(progress, 1f);
            float walk = (1f - pickShare - dropShare) * 0.5f;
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
            if (progress < walk)
            {
                along = progress / walk;
                return CrewMove.Carry;
            }

            progress -= walk;
            along = dropShare > 0f ? Mathf.Clamp01(progress / dropShare) : 1f;
            return CrewMove.Drop;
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
