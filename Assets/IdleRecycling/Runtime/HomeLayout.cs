namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The home panel's measures that the code that builds it and the code that frames the factory behind it share (IR.26),
    /// in canvas units (1080 wide): the title takes the top, the stack of buttons the bottom, and the camera leaves both free.
    /// </summary>
    public static class HomeLayout
    {
        /// <summary>The top bar (chip and gear) and the title at full size, from the safe area's top, in canvas units.</summary>
        private const float BarZone = 185f;
        private const float TitleHeight = 520f;

        /// <summary>The widest screen (width / height) that keeps the title at full size: 19.5:9 and taller have the room.</summary>
        private const float FullSizeAspect = 0.47f;

        /// <summary>How small the title gets on 16:9, the shortest screen.</summary>
        private const float LeastScale = 0.5f;

        private const float ShortestAspect = 0.5625f;

        /// <summary>The title's scale on a screen of <paramref name="aspect"/> (width / height): 1, shrinking on the short ones.</summary>
        public static float TitleScale(float aspect) =>
            UnityEngine.Mathf.Lerp(1f, LeastScale, UnityEngine.Mathf.InverseLerp(FullSizeAspect, ShortestAspect, aspect));

        /// <summary>Where the title block's top sits under the safe area's top: the title is scaled about it, so it stays clear of the bar.</summary>
        public static float TitleTop(float aspect) => -BarZone * (1f - TitleScale(aspect));

        /// <summary>From the safe area's top to the bottom of "TO PARK" (the villain's top stays under it).</summary>
        public static float TitleZone(float aspect) => BarZone + TitleHeight * TitleScale(aspect);

        /// <summary>From the safe area's bottom to the top of the layer card (the line's bottom stays over it).</summary>
        public const float StackZone = 800f;
    }
}
