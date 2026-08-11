// =====================================================================
// PROG6212 – ICE Task 2
// Student: Eduan Pretorius – ST10465060
// File: Claim.cs
// =====================================================================

namespace PROG6212_ICE2_ST10465060
{
    public class Claim
    {
        // Properties 
        public string LecturerName { get; set; }
        public double Hours { get; set; }
        public double HourlyRate { get; set; }
        public ClaimStatus Status { get; set; }

        // Read-only — calculated from Hours * HourlyRate
        public double TotalAmount
        {
            get { return Hours * HourlyRate; }
        }

        // Constructor 
        public Claim(string lecturerName, double hours, double hourlyRate, ClaimStatus status)
        {
            LecturerName = lecturerName;
            Hours = hours;
            HourlyRate = hourlyRate;
            Status = status;
        }

        // ---- ToString Override ----
        // Returns a formatted summary of this claim.
        public override string ToString()
        {
            return $"{LecturerName} | {Hours} hrs @ {HourlyRate:C}/hr | Total: {TotalAmount:C} | Status: {Status}";
        }
    }
}