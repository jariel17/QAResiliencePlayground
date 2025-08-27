# QA Resilience Playground

## Overview
This project is a learning playground for practicing strategies to make automated tests more resilient when dealing with flaky or slow external services.
It consists of two parts:
- ExternalServiceSimulator – a fake ASP.NET Core Web API that simulates an unreliable external dependency (e.g., payment processor, email provider, etc.).
- ExternalServiceTests – an MSTest project that calls the fake service endpoints.


## Project Structure

### 1. ExternalServiceSimulator
This is the core service simulator that mimics the behavior of an external service. It allows developers to:
- Simulate various service responses.
- Test resilience strategies in client applications.

**Key Files:**
- `Program.cs`: Entry point of the simulator.
- `ServiceController.cs`: Contains the logic for handling service requests.
- `appsettings.json` & `appsettings.Development.json`: Configuration files for the simulator.

**Build Output:**
- Compiled binaries and runtime files are located in `bin/Debug/net9.0/`.

### 2. ExternalServiceTests
This is the test suite for validating the behavior of the `ExternalServiceSimulator` and ensuring it meets the expected requirements.

**Key Files:**
- `ServiceTests.cs`: Contains test cases for the service.
- `MSTestSettings.cs`: Configuration for the MSTest framework.

**Test Results:**
- Test results are stored in the `TestResults/` directory.

## Prerequisites
- .NET 9.0 SDK
- MSTest framework for running tests
- Visual Studio 2022 or VS Code (optional, but helpful)

## Getting Started

### Clone the repo
git clone https://github.com/jariel17/QAResiliencePlayground.git
cd QAResiliencePlayground

### Build the solution
dotnet build

### Run the fake service
dotnet run --project ExternalServiceSimulator

Available endpoints:

- GET /service/ping → quick health check ({ message: "pong" })
- GET /service/process → simulates payment processing (random delays, 20% failure chance)
- GET /service/heavy-load → always slow (5 seconds delay)

### Run the test
dotnet test
