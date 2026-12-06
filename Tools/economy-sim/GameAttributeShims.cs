using System;

// Outside Unity only: the inspector attribute this game's tuning uses and the kit's stand-ins do not cover.
// Unity never compiles this file (Tools is outside Assets).
namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class HeaderAttribute : Attribute
    {
        public HeaderAttribute(string header)
        {
        }
    }
}
