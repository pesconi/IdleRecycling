using System.Collections.Generic;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Loads the paintings' images on demand and lets them go when nobody holds them (IR.15d). The home panel, the album, the
    /// new-piece modal and the background behind the stage may ask for the same image: it is loaded once and unloaded only
    /// when the last of them lets it go, so one of them closing never blanks another. Loads happen on events (a screen coming
    /// up, a choice), never per frame.
    /// </summary>
    public static class PaintingLoader
    {
        private sealed class Entry
        {
            public Sprite sprite;
            public int users;
        }

        private static readonly Dictionary<string, Entry> Entries = new Dictionary<string, Entry>(16);

        /// <summary>The number of different images held (a test reads it).</summary>
        public static int Held => Entries.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Entries.Clear();

        /// <summary>The image of <paramref name="resource"/> (null when the file is missing), counted as held until <see cref="Release"/>.</summary>
        public static Sprite Acquire(string resource)
        {
            if (!Entries.TryGetValue(resource, out Entry entry))
            {
                entry = new Entry { sprite = Resources.Load<Sprite>(resource) };
                Entries.Add(resource, entry);
            }

            entry.users++;
            return entry.sprite;
        }

        /// <summary>One holder lets go of <paramref name="resource"/>; the last one unloads it.</summary>
        public static void Release(string resource)
        {
            if (!Entries.TryGetValue(resource, out Entry entry))
            {
                return;
            }

            if (--entry.users > 0)
            {
                return;
            }

            Entries.Remove(resource);
            if (entry.sprite != null)
            {
                Resources.UnloadAsset(entry.sprite.texture);
            }
        }
    }

    /// <summary>One place that holds at most one painting image: setting another lets the old one go.</summary>
    public sealed class PaintingSlot
    {
        private string resource;
        private Sprite sprite;

        public Sprite Sprite => sprite;

        /// <summary>Holds <paramref name="next"/> (null: nothing) and returns its image; the same name again costs nothing.</summary>
        public Sprite Set(string next)
        {
            if (next == resource)
            {
                return sprite;
            }

            Clear();
            if (next != null)
            {
                sprite = PaintingLoader.Acquire(next);
                resource = next;
            }

            return sprite;
        }

        public void Clear()
        {
            if (resource != null)
            {
                PaintingLoader.Release(resource);
                resource = null;
                sprite = null;
            }
        }
    }
}
