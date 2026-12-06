using System;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The Bibopzis on the line, one more for each one bought (P2: they appear one by one). The studio cast's stage draws a
    /// fixed set of figures, so the crew is one prepared stage per head count (0 to the most), each with its contact
    /// shadows, and only the stage of the count bought is on: one instanced draw whatever the count. The stage with n
    /// figures holds the first n working spots (<see cref="Spot"/>).
    /// </summary>
    public sealed class HelperCrew : MonoBehaviour
    {
        [Tooltip("Element n: the stage with n Bibopzis (element 0 may be empty).")]
        [SerializeField] private GameObject[] crews = Array.Empty<GameObject>();
        [Tooltip("Where each Bibopzi works, in the order they arrive.")]
        [SerializeField] private Vector3[] spots = Array.Empty<Vector3>();

        private int shown = -1;

        public int Most => crews.Length - 1;
        public int Shown => shown;

        public string Validate()
        {
            if (crews == null || crews.Length < 2 || spots == null || spots.Length < crews.Length - 1)
            {
                return "the crew needs a stage per head count and a spot per Bibopzi";
            }

            for (int i = 1; i < crews.Length; i++)
            {
                if (crews[i] == null)
                {
                    return "the crew of " + i + " is missing";
                }
            }

            return null;
        }

        public Vector3 Spot(int index) => spots[Mathf.Clamp(index, 0, spots.Length - 1)];

        /// <summary>Shows <paramref name="count"/> Bibopzis; true when one more arrived.</summary>
        public bool SetCount(int count)
        {
            count = Mathf.Clamp(count, 0, Most);
            if (count == shown)
            {
                return false;
            }

            for (int i = 0; i < crews.Length; i++)
            {
                if (crews[i] != null)
                {
                    crews[i].SetActive(i == count);
                }
            }

            bool arrived = shown >= 0 && count > shown;
            shown = count;
            return arrived;
        }
    }
}
