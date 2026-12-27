namespace UnbreakableLockpicks
{
    /// <summary>
    /// Postfix for LockpickingInteraction.ConsumePickHP().
    ///
    /// The original runs every frame while the player pushes against a lock
    /// that will not turn any further: it lowers _pickHp and plays the shake.
    /// Its caller then breaks the pick if _pickHp has reached zero.
    ///
    /// This postfix restores the durability before that check, so the pick can
    /// never break. The original still runs: the shake, sound and vibration are
    /// what tells the player that the angle is wrong.
    /// </summary>
    public static class PickPatch
    {
        /// <summary>Durability of a new pick.</summary>
        public const float FullHp = 1f;

        public static bool Enabled = true;

        // ____pickHp is the private field _pickHp
        // (Harmony: three underscores + field name).
        public static void Postfix(ref float ____pickHp)
        {
            if (Enabled) ____pickHp = FullHp;
        }
    }
}
