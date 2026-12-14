using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>One screen of the menu (D23): <see cref="MenuHud"/> opens it, refreshes it and closes it.</summary>
    public abstract class MenuScreen : MonoBehaviour
    {
        protected MenuHud Menu { get; private set; }

        /// <summary>Null when the prefab has every piece.</summary>
        public abstract string Validate();

        /// <summary>Once, at start: the screen listens to its buttons.</summary>
        public void Wire(MenuHud menu)
        {
            Menu = menu;
            Listen();
        }

        protected virtual void Listen()
        {
        }

        /// <summary>The screen came up.</summary>
        public virtual void Opened()
        {
        }

        /// <summary>Writes the screen (when it comes up and on every change of the session).</summary>
        public abstract void Refresh();

        /// <summary>The menu closed: no picture stays held.</summary>
        public virtual void ReleasePictures()
        {
        }
    }
}
