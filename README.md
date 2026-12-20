# OrderPricing

## Project Overview

OrderPricing is a C# project developed for the Software Quality course. It simulates an online shopping system that calculates order prices, applies discounts, checks stock availability, and validates orders.

The main goal is to apply different software testing techniques and evaluate the quality of the tests.

## Features

- Product and shopping cart management.
- Order price calculation.
- Discounts based on order value.
- VIP customer discounts.
- Promo code discounts.
- Shipping cost calculation.
- Stock availability checks.
- Input validation and error handling.
- REST API for price calculation and checkout.

## Project Structure

| Project | Description |
|---|---|
| OrderPricing.Core | Business logic, models, and services. |
| OrderPricing.Api | REST API and Swagger documentation. |
| OrderPricing.Tests | Unit tests and integration tests. |

## Technologies

- C#
- .NET 8
- ASP.NET Core Web API
- xUnit
- Moq
- Coverlet
- ReportGenerator
- Stryker.NET
- Swagger
- cURL

## Testing Techniques

The following testing techniques were applied:

- **Unit Testing:** Testing individual classes and methods.
- **Black Box Testing:** Testing behavior based on inputs and expected outputs.
- **Equivalence Partitioning:** Dividing inputs into valid and invalid groups.
- **Boundary Value Analysis:** Testing values around important boundaries.
- **Decision Table Testing:** Testing different combinations of business rules.
- **White Box Testing:** Testing internal code structure and branches.
- **Mocking:** Using Moq to isolate dependencies.
- **API Testing:** Testing HTTP requests, responses, and status codes using Swagger and cURL.
- **Integration Testing:** Testing communication between the API and business logic.
- **Mutation Testing:** Evaluating how effectively tests detect changes in the source code.

Dependency injection is used to improve testability and reduce dependencies between components.

## Test Results

All 131 automated test cases passed.

| Metric | Result |
|---|---:|
| Total test cases | 131 |
| Passed | 131 |
| Failed | 0 |
| Skipped | 0 |

### Code Coverage

| Project | Line Coverage | Branch Coverage |
|---|---:|---:|
| OrderPricing.Core | 100% | 100% |
| OrderPricing.Api | 88.4% | 68.7% |
| Overall | 94.5% | 90.7% |

### Mutation Testing

Mutation testing was performed on OrderPricing.Core using Stryker.NET.

| Metric | Initial Result | Final Result |
|---|---:|---:|
| Mutation Score | 93.26% | 100% |
| Killed Mutants | 83 | 89 |
| Survived Mutants | 6 | 0 |

The initial mutation testing revealed weaknesses in the existing tests. After improving the assertions and adding missing test cases, all 89 tested mutants were killed.

Of the 116 generated mutants, 23 were ignored by Stryker.NET and 4 caused compilation errors.

## How to Run

### Requirements

- .NET 8 SDK

### Build the project

```bash
dotnet build
```

### Run all tests

```bash
dotnet test
```

### Run tests with code coverage

```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Run the REST API

```bash
dotnet run --project OrderPricing.Api --urls http://localhost:5000
```

Open Swagger in a browser:

http://localhost:5000/swagger/index.html

### API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | /api/orders/calculate | Calculates the final order price. |
| POST | /api/orders/checkout | Validates the cart, checks stock, and calculates the final price. |

### Run mutation testing

Install Stryker.NET:

```bash
dotnet tool install --global dotnet-stryker --version 5.2.0
```

Run mutation testing:

```bash
cd OrderPricing.Tests
dotnet-stryker --project OrderPricing.Core.csproj
```

## Limitations

This project is an educational application, not a production-ready shopping system. Stock information is stored in memory.

The API does not have full code coverage. Mutation testing was performed only on the Core project.

High code coverage and a high mutation score do not guarantee that the application is free of defects.

## Conclusion

This project demonstrates how different testing techniques can be combined to evaluate and improve software quality.

Mutation testing showed that full code coverage alone was not enough to detect all tested code changes. Improving the tests increased the mutation score from 93.26% to 100% for the Core project.