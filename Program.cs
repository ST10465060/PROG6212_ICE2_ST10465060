// =====================================================================
// PROG6212 – ICE Task 2
// Student: Eduan Pretorius – ST10465060
// File: Program.cs
// =====================================================================

using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PROG6212_ICE2_ST10465060;

//  1. LAZY INITIALISATION OF CLAIM DATA
// The list is only created in memory when we first access .Value
Lazy<List<Claim>> claimBatch = new Lazy<List<Claim>>(() => new List<Claim>
{
    new Claim("Nomsa Mthembu",    45,  520,  ClaimStatus.Submitted),
    new Claim("Sibusiso Khumalo", 200, 400,  ClaimStatus.Submitted),   // Hours exceed 160 — will NOT pass verification
    new Claim("Lerato Mokoena",   80,  610,  ClaimStatus.Draft),       // Draft — will NOT pass verification
    new Claim("Ayanda Dlamini",   120, 475,  ClaimStatus.Submitted),
    new Claim("Thabo Jacobs",     60,  550,  ClaimStatus.Submitted)
});

Console.WriteLine("=============================================");
Console.WriteLine("   CLAIM BATCH PROCESSOR — ICE TASK 2");
Console.WriteLine("=============================================");
Console.WriteLine();

//  2. DISPLAY PROCESS & THREAD INFORMATION
Process currentProcess = Process.GetCurrentProcess();

Console.WriteLine("--- Process Information ---");
Console.WriteLine($"Process Name : {currentProcess.ProcessName}");
Console.WriteLine($"Process ID   : {currentProcess.Id}");
Console.WriteLine($"Thread Count : {currentProcess.Threads.Count}");
Console.WriteLine($"App Domain   : {AppDomain.CurrentDomain.FriendlyName}");
Console.WriteLine();

//  3. DISPLAY ALL CLAIMS
Console.WriteLine("--- All Claims ---");
foreach (Claim c in claimBatch.Value)
{
    Console.WriteLine(c);
}
Console.WriteLine();

//  4. FILTER & SORT USING LINQ
// Select only claims that are ready for verification, ordered highest to lowest total
var readyClaims = claimBatch.Value
    .Where(c => c.IsReadyForVerification())
    .OrderByDescending(c => c.TotalAmount)
    .Select(c => new
    {
        c.LecturerName,
        c.Hours,
        c.HourlyRate,
        c.TotalAmount,
        c.Status
    })
    .ToList();

Console.WriteLine("--- Claims Ready for Verification (Highest → Lowest) ---");
foreach (var claim in readyClaims)
{
    Console.WriteLine($"{claim.LecturerName} | {claim.Hours} hrs | Total: {claim.TotalAmount:C}");
}

// Calculate and display the combined total of all ready claims
double grandTotal = readyClaims.Sum(c => c.TotalAmount);
Console.WriteLine($"\nCombined Total: {grandTotal:C}");
Console.WriteLine();

//  5. ASYNC VERIFICATION (await / Task.WhenAll)
// Get the actual Claim objects (not anonymous types) that are ready
List<Claim> claimsToVerify = claimBatch.Value
    .Where(c => c.IsReadyForVerification())
    .ToList();

Console.WriteLine("--- Verifying Claims Asynchronously ---");

// Create a verification task for each ready claim and run them all at once
await Task.WhenAll(claimsToVerify.Select(c => VerifyClaimAsync(c)));

Console.WriteLine("All ready claims have been verified.");
Console.WriteLine();

//  6. SECONDARY THREAD (Thread + Join)
Console.WriteLine("--- Audit Thread ---");

Thread auditThread = new Thread(() =>
{
    Console.WriteLine($"[Audit Thread {Thread.CurrentThread.ManagedThreadId}] " +
                      $"Audit check completed at {DateTime.Now:HH:mm:ss}");
});

auditThread.Start();
auditThread.Join();   // Wait for the audit thread to finish before continuing
Console.WriteLine();

//  7. PARALLEL PROCESSING (Parallel.ForEach)
Console.WriteLine("--- Parallel Audit Log ---");

// Get all verified claims for the parallel audit
List<Claim> verifiedClaims = claimBatch.Value
    .Where(c => c.Status == ClaimStatus.Verified)
    .ToList();

Parallel.ForEach(verifiedClaims, claim =>
{
    Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] " +
                      $"Audit: {claim.LecturerName} — {claim.TotalAmount:C} verified.");
});
Console.WriteLine();


// 8. CANCELLATION TOKEN SOURCE (using declaration
using CancellationTokenSource cts = new CancellationTokenSource();

Console.WriteLine("--- Cancellation Token Demo ---");
Console.WriteLine($"Token cancelled? {cts.Token.IsCancellationRequested}");
cts.Cancel();
Console.WriteLine($"Token cancelled? {cts.Token.IsCancellationRequested}");
Console.WriteLine();

//  9. FINAL SUMMARY
Console.WriteLine("=============================================");
Console.WriteLine("   BATCH PROCESSING COMPLETE");
Console.WriteLine("=============================================");
Console.ReadLine();

//  ASYNC HELPER METHOD
/// Simulates verifying a single claim asynchronously.
/// Uses Task.Delay to mimic a real-world delay (e.g. network call).
async Task VerifyClaimAsync(Claim claim)
{
    Console.WriteLine($"  Verifying {claim.LecturerName}...");
    await Task.Delay(1000);   // Simulate a 1-second processing delay
    claim.Status = ClaimStatus.Verified;
    Console.WriteLine($"  ✔ {claim.LecturerName} verified.");
}

