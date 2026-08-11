// =====================================================================
// PROG6212 – ICE Task 2
// Student: Eduan Pretorius – ST10465060
// File: ClaimExtensions.cs
// =====================================================================

namespace PROG6212_ICE2_ST10465060
{
    /// <summary>
    /// Extension methods for validating Claim objects.
    /// </summary>
    public static class ClaimExtensions
    {
        /// <summary>
        /// Checks whether a claim is ready for verification.
        /// A claim is ready if its status is Submitted, its hours are
        /// between 1 and 160 (inclusive), and its hourly rate is positive.
        /// </summary>
        /// <param name="claim">The claim to validate.</param>
        /// <returns>True if the claim meets all verification criteria.</returns>
        public static bool IsReadyForVerification(this Claim claim)
        {
            return claim.Status == ClaimStatus.Submitted
                && claim.Hours >= 1
                && claim.Hours <= 160
                && claim.HourlyRate > 0;
        }
    }
}