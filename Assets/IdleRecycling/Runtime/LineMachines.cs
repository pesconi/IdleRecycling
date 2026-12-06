using System;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The three upgraded machines of the line (funnel, belt, crusher), each with its models in order (the art sheet's
    /// wood, steel blue, safety bands, bigger and doubled: one object per model with its body, ink and shadow), the one of
    /// the machine's tier shown. A purchase squashes the machine for a moment; a new model pops in bigger. The lift of a
    /// model is how much higher than the first model it carries the junk. One <c>Update</c> over the three.
    /// </summary>
    public sealed class LineMachines : MonoBehaviour
    {
        public const int Count = 3;

        [Serializable]
        public struct Machine
        {
            [Tooltip("The models in order; a tier past the last shows the last.")]
            public GameObject[] models;
            [Tooltip("Metres each model raises the junk it carries, over the first model.")]
            public float[] lifts;
        }

        [SerializeField] private Machine[] machines = new Machine[Count];
        [Tooltip("Seconds of a squash after a purchase.")]
        [SerializeField, Min(0.05f)] private float squashSeconds = 0.28f;
        [SerializeField, Range(0f, 0.4f)] private float squash = 0.12f;

        private int[] shown;
        private float[] squashLeft;
        private float[] squashStrength;

        public string Validate()
        {
            if (machines == null || machines.Length != Count)
            {
                return "the line has " + Count + " machines";
            }

            foreach (Machine machine in machines)
            {
                if (machine.models == null || machine.models.Length == 0 || machine.lifts == null || machine.lifts.Length != machine.models.Length)
                {
                    return "every machine needs its models and a lift per model";
                }

                foreach (GameObject model in machine.models)
                {
                    if (model == null)
                    {
                        return "a machine model is missing";
                    }
                }
            }

            return null;
        }

        private void Awake()
        {
            Prepare();
        }

        private void Prepare()
        {
            if (shown != null)
            {
                return;
            }

            shown = new int[Count];
            squashLeft = new float[Count];
            squashStrength = new float[Count];
            for (int i = 0; i < Count; i++)
            {
                shown[i] = -1;
            }
        }

        /// <summary>The model index a tier shows for <paramref name="machine"/>.</summary>
        public int ModelFor(int machine, int tier) => Mathf.Clamp(tier, 0, machines[machine].models.Length - 1);

        public int Shown(int machine)
        {
            Prepare();
            return shown[machine];
        }

        /// <summary>Metres the junk rides higher on <paramref name="machine"/>'s model now.</summary>
        public float Lift(int machine)
        {
            Prepare();
            return machine < 0 || shown[machine] < 0 ? 0f : machines[machine].lifts[shown[machine]];
        }

        /// <summary>Shows the model of <paramref name="tier"/>; true when it changed (a new model came in).</summary>
        public bool SetTier(int machine, int tier)
        {
            Prepare();
            int model = ModelFor(machine, tier);
            if (model == shown[machine])
            {
                return false;
            }

            GameObject[] models = machines[machine].models;
            for (int i = 0; i < models.Length; i++)
            {
                models[i].SetActive(i == model);
            }

            bool changed = shown[machine] >= 0;
            shown[machine] = model;
            if (changed)
            {
                Squash(machine, 2.5f);
            }

            return changed;
        }

        /// <summary>The middle of a machine's shown model, a little above it (for effects and labels).</summary>
        public Vector3 Top(int machine)
        {
            Prepare();
            Transform model = machines[machine].models[Mathf.Max(0, shown[machine])].transform;
            return model.position + Vector3.up * (1.2f + Lift(machine));
        }

        /// <summary>Squashes a machine for a moment (a purchase: 1; a new model: stronger).</summary>
        public void Squash(int machine, float strength = 1f)
        {
            Prepare();
            squashLeft[machine] = squashSeconds;
            squashStrength[machine] = strength;
        }

        private void Update()
        {
            for (int i = 0; i < Count; i++)
            {
                if (squashLeft[i] <= 0f || shown[i] < 0)
                {
                    continue;
                }

                squashLeft[i] = Mathf.Max(0f, squashLeft[i] - Time.deltaTime);
                float t = 1f - squashLeft[i] / squashSeconds;
                float wave = Mathf.Sin(t * Mathf.PI * 2f) * (1f - t) * squash * squashStrength[i];
                machines[i].models[shown[i]].transform.localScale = new Vector3(1f + wave * 0.5f, 1f - wave, 1f + wave * 0.5f);
            }
        }
    }
}
