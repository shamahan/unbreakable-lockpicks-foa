namespace UnbreakableLockpicks
{
    /// <summary>
    /// Prefix for LockpickingInteraction.UpdateLockCurrentMaxAngle().
    ///
    /// The original runs every time the pick is rotated and works out how far
    /// the lock is allowed to turn: the further the pick is from the "right"
    /// angle, the lower _lockCurrentMaxAngle gets (15 to 90 degrees). The lock
    /// opens only when it reaches 90, and pushing against a lower limit is what
    /// damages and eventually breaks the pick.
    ///
    /// This prefix removes the angle check: the limit is always 90 and the
    /// original calculation is skipped. Nothing else about the lock is touched.
    /// </summary>
    public static class LockPatch
    {
        /// <summary>Full lock rotation, the point where the game counts a success.</summary>
        public const float FullyOpenAngle = 90f;

        public static bool Enabled = true;

        // ____lockCurrentMaxAngle is the private field _lockCurrentMaxAngle
        // (Harmony: three underscores + field name).
        public static bool Prefix(ref float ____lockCurrentMaxAngle)
        {
            if (!Enabled) return true;      // disabled in config: the angle matters

            ____lockCurrentMaxAngle = FullyOpenAngle;
            return false;                   // skip the original calculation
        }
    }
}
