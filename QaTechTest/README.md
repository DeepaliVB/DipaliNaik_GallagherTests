# Image Gallery Automation Tests

This project contains automated tests for the Image Gallery application using Playwright (C#) and NUnit.

# It includes:

- UI Automation Tests
- API Tests
- Integration Tests (UI + API)


# Tech Stack
- C#
- .NET
- Playwright
- NUnit

# Project Structure
Tests
 ├── UITests
 ├── ApiTests
 └── IntegrationTests

# Test Coverage

UI Tests
	- Add Image
	- Cancel Button
	- Search functionality
	- Filter functionality
	- Date filter validation

API Tests
	- Get all images
	- Response validation

IntegrationTests
	- UI and API integration tests
	
# Setup Instructions

Prerequisites

	- .NET SDK installed
	- Node.js (if running frontend locally)
	- Playwright installed


Install Dependencies

	dotnet restore

Install Playwright Browsers
	pwsh bin/Debug/net8.0/playwright.ps1 install

# Run Test
	dotnet test

# Notes

	API endpoint used:
	http://localhost:3000/api/images

	UI endpoint:
	http://localhost:3000


	Current API supports only GET operations
	Image addition is handled via frontend (UI)


# Assumptions

Application is running locally on port 3000
API is available at /api/images
No authentication required


# Improvements (Future Work)

Add API POST and DELETE endpoints


# Author
Dipali Naik
QA Engineer
