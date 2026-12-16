using TMPro;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Keeps the layers of a 3D title (shadow, rim, ink) showing what the face's text says, for a title the game writes at run
    /// time. Compares the string by reference each frame while the title is shown (no allocation); a modal is hidden most of the time.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TextEcho : MonoBehaviour
    {
        [SerializeField] private TMP_Text source;
        [SerializeField] private TMP_Text[] echoes = System.Array.Empty<TMP_Text>();

        private string last;

        public void Setup(TMP_Text face, TMP_Text[] layers)
        {
            source = face;
            echoes = layers;
        }

        private void LateUpdate()
        {
            string now = source.text;
            if (ReferenceEquals(now, last))
            {
                return;
            }

            last = now;
            for (int i = 0; i < echoes.Length; i++)
            {
                echoes[i].text = now;
            }
        }
    }
}
