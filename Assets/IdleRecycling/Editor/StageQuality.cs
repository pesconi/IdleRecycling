using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The adaptive quality's steps and steering (decision D8, technique T16), written into the scene's
    /// <see cref="AdaptiveQuality"/> as data. The resolution comes down first, to the floor of 70%; then the scenery's and
    /// the small pieces' ink, then the scenery's projected shadows. Characters, machines and the truck keep their ink and
    /// shadows on every step (the art standard's list), multisampling never changes and the HUD stays at full resolution.
    /// </summary>
    public static class StageQuality
    {
        public static readonly QualityTier[] Tiers =
        {
            new QualityTier(1f),
            new QualityTier(0.9f),
            new QualityTier(0.8f),
            new QualityTier(QualityLadder.RenderScaleFloor),
            new QualityTier(QualityLadder.RenderScaleFloor, simpleOutlines: true, smallPaintings: true),
            new QualityTier(QualityLadder.RenderScaleFloor, simpleShadows: true, simpleOutlines: true, smallPaintings: true),
            new QualityTier(QualityLadder.RenderScaleFloor, simpleShadows: true, simpleOutlines: true, sparseGround: true, plainCard: true, smallPaintings: true),
        };

        /// <summary>
        /// At 30 fps (33,3 ms a frame): over 26 ms of GPU the step comes down within ~4 s; under 18 ms it may go up after
        /// 15 s of calm (18 ms grows to ~23 ms with the largest step up, 0,8 → 0,9 of the resolution, still under 26).
        /// Without the GPU's time, missing frames (p95 over 40 ms) bring it down and a step up is tried after a minute.
        /// </summary>
        public static readonly QualitySteering Steering = new QualitySteering
        {
            windowSeconds = 1f,
            settleSeconds = 1f,
            gpuDownAboveMs = 26f,
            gpuUpBelowMs = 18f,
            frameDownAboveMs = 40f,
            frameUpBelowMs = 36f,
            downHoldSeconds = 2f,
            upHoldSeconds = 15f,
            blindUpHoldSeconds = 60f,
            failSeconds = 30f,
            upHoldMaxSeconds = 240f,
        };

        public static void Wire(AdaptiveQuality quality, Renderer[] detailOutlines, Renderer[] detailShadows)
        {
            var serialized = new SerializedObject(quality);
            SerializedProperty tiers = serialized.FindProperty("tiers");
            tiers.arraySize = Tiers.Length;
            for (int i = 0; i < Tiers.Length; i++)
            {
                SerializedProperty tier = tiers.GetArrayElementAtIndex(i);
                tier.FindPropertyRelative("renderScale").floatValue = Tiers[i].renderScale;
                tier.FindPropertyRelative("simpleShadows").boolValue = Tiers[i].simpleShadows;
                tier.FindPropertyRelative("simpleOutlines").boolValue = Tiers[i].simpleOutlines;
                tier.FindPropertyRelative("sparseGround").boolValue = Tiers[i].sparseGround;
                tier.FindPropertyRelative("plainCard").boolValue = Tiers[i].plainCard;
                tier.FindPropertyRelative("smallPaintings").boolValue = Tiers[i].smallPaintings;
            }

            SerializedProperty steering = serialized.FindProperty("steering");
            steering.FindPropertyRelative("windowSeconds").floatValue = Steering.windowSeconds;
            steering.FindPropertyRelative("settleSeconds").floatValue = Steering.settleSeconds;
            steering.FindPropertyRelative("gpuDownAboveMs").floatValue = Steering.gpuDownAboveMs;
            steering.FindPropertyRelative("gpuUpBelowMs").floatValue = Steering.gpuUpBelowMs;
            steering.FindPropertyRelative("frameDownAboveMs").floatValue = Steering.frameDownAboveMs;
            steering.FindPropertyRelative("frameUpBelowMs").floatValue = Steering.frameUpBelowMs;
            steering.FindPropertyRelative("downHoldSeconds").floatValue = Steering.downHoldSeconds;
            steering.FindPropertyRelative("upHoldSeconds").floatValue = Steering.upHoldSeconds;
            steering.FindPropertyRelative("blindUpHoldSeconds").floatValue = Steering.blindUpHoldSeconds;
            steering.FindPropertyRelative("failSeconds").floatValue = Steering.failSeconds;
            steering.FindPropertyRelative("upHoldMaxSeconds").floatValue = Steering.upHoldMaxSeconds;
            SetRenderers(serialized.FindProperty("detailOutlines"), detailOutlines);
            SetRenderers(serialized.FindProperty("detailShadows"), detailShadows);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>The HUD's veils that the steps with a plain card leave out (the HUD is built after the quality is wired).</summary>
        public static void WireVeils(AdaptiveQuality quality, Behaviour[] veils)
        {
            var serialized = new SerializedObject(quality);
            SerializedProperty list = serialized.FindProperty("detailVeils");
            list.arraySize = veils.Length;
            for (int i = 0; i < veils.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = veils[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRenderers(SerializedProperty list, Renderer[] renderers)
        {
            list.arraySize = renderers.Length;
            for (int i = 0; i < renderers.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
            }
        }
    }
}
