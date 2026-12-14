namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The game's identity (decision D2): the store's name and application ID, and the development build's, which installs
    /// beside the store's. The project always carries the development one; only the store bundle is built with the other.
    /// </summary>
    public static class GameIdentity
    {
        public const string CompanyName = "Jungle Degree";
        public const string StoreProductName = "Junk to Park";
        public const string StoreApplicationId = "com.jungledegree.junktopark";
        public const string ProductName = StoreProductName + " Dev";
        public const string ApplicationId = StoreApplicationId + ".dev";

        /// <summary>The privacy policy's address (made by Tools/store/privacy.py; the user publishes it on the studio's site).</summary>
        public const string PrivacyPolicyUrl = "https://jungledegree.com/junk-to-park/privacy/";
    }
}
