# PROG6212 ICE Task 2 - Claim Batch Processor App

A C# console application that simulates the review and verification of monthly lecturer claims using in-memory data. Demonstrates Lazy initialisation, LINQ, async/await, multithreading, parallel processing, and CancellationTokenSource.

## Student Information
- **Name:** Eduan Pretorius
- **Student Number:** ST10465060
- **Module:** PROG6212 - Programming 2B
- **Assessment:** ICE Task 2

## Features
- **Enum (`ClaimStatus`)** — tracks claim stages (Draft, Submitted, Verified, Returned).
- **Claim Class** — stores lecturer name, hours, rate, status, and a read-only calculated total.
- **Lazy Initialisation** — claim list is only created when first accessed via `.Value`.
- **Extension Method (`IsReadyForVerification`)** — validates a claim before verification.
- **LINQ** — filters, sorts (highest to lowest), and projects claims into anonymous types.
- **Process Diagnostics** — displays process name, ID, thread count, and AppDomain name.
- **Async/Await** — uses `Task.Delay` and `Task.WhenAll` to verify claims asynchronously.
- **Secondary Thread** — creates a thread for an audit message, uses `Join()`.
- **Parallel.ForEach** — displays an audit line for each verified claim in parallel.
- **CancellationTokenSource** — demonstrates `using` declaration with disposal comments.

## Project Structure
PROG6212_ICE2_ST10465060/
├── ClaimStatus.cs ← Enum for claim stages
├── Claim.cs ← Claim class with properties and constructor
├── ClaimExtensions.cs ← Extension method for verification check
├── Program.cs ← Main program logic
├── PROG6212_ICE2_ST10465060.csproj
├── .gitignore
└── README.md


## How to Run
1. Clone the repository or extract the ZIP file.
2. Open `PROG6212_ICE2_ST10465060.csproj` in **Visual Studio 2022**.
3. Press `Ctrl + F5` to build and run.

## Prerequisites
- Visual Studio 2022
- .NET 8.0 SDK

## Technologies Used
- C# / .NET 8.0
- Console Application
