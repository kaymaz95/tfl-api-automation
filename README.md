# TfL API Automation Assessment

## Overview

An automated API acceptance testing framework covering
nine mandatory assessment scenarios against the DummyJSON API.

The framework separates API interactions, response models,
test data, configuration and behaviour-driven test scenarios
to support maintainability and extensibility.

## Technology Stack

- C# and .NET 10
- Playwright .NET for API testing
- Reqnroll and Gherkin for behaviour-driven testing
- NUnit for test execution and assertions
- GitHub Actions for continuous integration
- TRX for test execution reporting

## Prerequisites

- .NET SDK 10.0.404
- Git
- Internet access to https://dummyjson.com

Browser installation is not required because Playwright
is used exclusively for API testing.

The SDK version is specified in global.json.

## Getting Started

Clone the repository:

    git clone https://github.com/kaymaz95/tfl-api-automation.git
    cd tfl-api-automation

Restore dependencies:

    dotnet restore

Build the framework:

    dotnet build --no-restore

Execute the automated tests:

    dotnet test --no-build

Generate a test execution report:

    dotnet test --logger "trx;LogFileName=results.trx" --results-directory TestResults

The report is available in TestResults/results.trx.

## Configuration

The default API base URL is:

    https://dummyjson.com

This can be overridden using the API_BASE_URL
environment variable.

## Requirements Traceability

| ID | Acceptance scenario |
|---|---|
| AUTH-01 | Authenticate a user and capture the access token |
| AUTH-02 | Validate the authenticated user's identity |
| USER-01 | Verify the number of users with red hair |
| USER-02 | Create a user with the required nested attributes |
| PROD-01 | Validate the price of the iPhone 13 Pro |
| PROD-02 | Retrieve and validate only the fifteenth product |
| PROD-03 | Update and validate the title of product 121 |
| CART-01 | Add five products and validate discount calculations |
| CART-02 | Delete a cart and validate the deletion response |

## Framework Structure

    .github/workflows/  Continuous integration
    Clients/            API request implementation
    Configuration/      Environment configuration
    Context/            Scenario-specific response state
    Features/           Gherkin acceptance scenarios
    Hooks/              Scenario setup and teardown
    Models/             Request and response models
    StepDefinitions/    Test implementation and assertions
    TestData/           Centralised test data

## Engineering Decisions

### Separation of Responsibilities

API clients encapsulate endpoint interactions.
Step definitions describe test behaviour and assertions.
Models represent request and response contracts.
Test data is maintained separately from test logic.

This reduces duplication and limits the impact of
changes to individual endpoints or test data.

### Behaviour-Driven Testing

Gherkin scenarios provide readable acceptance criteria
and traceability between assessment requirements
and automated implementation.

### Scenario Isolation

Scenario-specific state and API request contexts
reduce the risk of state leaking between scenarios.

Tests are designed without dependencies on the
execution order of other scenarios.

### Reusable Assertions

Common HTTP status validation is centralised.

Failure messages include the affected endpoint,
expected status and actual status to support diagnosis.

### Test Data

Expected values and reusable request data are
centralised where appropriate.

Dynamic calculations are preferred where expected
results can be independently derived from source data.

## Test Design

### Authentication

Authentication validates the successful response and
the presence of a non-empty access token.

The authenticated identity scenario validates the
returned user ID, first name and last name.

### Users

Red-haired users are validated by comparing the
filtered API response against independently filtered
results from the complete users dataset.

Both the count and returned user identities are checked.

User creation validates the submitted attributes,
including nested hair and address information.

### Products

The iPhone 13 Pro price is validated against the
expected product data.

Pagination retrieves the fifteenth product using
skip and limit parameters. The response must contain
exactly one product with the expected ID, title and price.

Product updates validate the returned product identity
and updated title.

### Carts

Product prices and discount percentages are obtained
from the products endpoint before creating the cart.

Expected cart values are calculated independently
of the cart creation response.

Validation covers product identities, quantities,
prices, discount percentages and calculated totals.

Cart deletion validates the returned cart identity,
deletion indicator and deletion timestamp.

## Cart Discount Interpretation

The requirement to validate the total discounted
percentage is potentially ambiguous.

Two interpretations are covered:

1. The sum of individual product discount percentages.
2. The effective cart discount percentage, calculated
   from the original and discounted cart totals.

The sum of individual percentages is not equivalent
to the effective percentage discount across the cart.

Decimal arithmetic is used for financial calculations.

A small numerical tolerance is applied where necessary
to accommodate floating-point representation differences
in API responses.

Discounted line calculations reflect the rounding
behaviour observed during manual API exploration.

## Assumptions and Limitations

### Simulated Write Operations

DummyJSON simulates create, update and delete operations
without permanently modifying the underlying dataset.

Write scenarios therefore validate HTTP responses
and returned attributes rather than persistent
database changes.

The assessment's reference to deleting a "Card"
is interpreted as deleting a cart, based on the
surrounding cart requirements.

### External API Dependency

DummyJSON is an external service.

Availability, network connectivity, rate limiting
and changes to the underlying dataset may affect
test execution.

Automatic test retries have not been introduced
to avoid masking genuine failures.

Some expected results depend on the current
DummyJSON dataset.

Comparisons between endpoints may not detect defects
that affect both the reference and target responses.

## Additional Risk-Based Coverage

The current automated scope prioritises the nine
mandatory assessment scenarios.

Further coverage could include:

- Invalid credentials and missing authentication tokens.
- Invalid and expired access tokens.
- Missing mandatory user attributes.
- Invalid user attribute types and boundary values.
- Invalid product identifiers.
- Pagination boundaries and empty results.
- Invalid cart quantities and product identifiers.
- Repeated deletion and nonexistent cart identifiers.
- Rate limiting and transient service failures.
- Response schema and contract validation.
- Performance and response time testing.

An invalid authentication token was investigated
manually and returned HTTP 401.

These additional scenarios are not represented as
completed automated coverage.

## Continuous Integration

The GitHub Actions workflow is configured to run on:

- Push
- Pull request
- Manual workflow execution

The workflow uses an Ubuntu runner and performs:

1. Repository checkout.
2. .NET SDK setup using global.json.
3. Dependency restoration.
4. Framework compilation.
5. Automated regression execution.
6. TRX test report publication.

Test report publication is attempted even when
test execution fails.

The workflow is available under the Actions tab
of the GitHub repository.

## Execution Evidence

Final local regression:

- Total scenarios: 9
- Passed: 9
- Failed: 0
- Skipped: 0

Clean-clone regression:

- Total scenarios: 9
- Passed: 9
- Failed: 0
- Skipped: 0

Assertion effectiveness was also verified by deliberately
introducing an incorrect expected HTTP status,
observing the resulting failure and restoring
the correct expectation.

## AI Usage Disclosure

I used ChatGPT to generate initial C# implementations,
discuss framework design options, troubleshoot failures
and draft documentation.

My approach was to require execution evidence before
marking scenarios as complete, challenge implementation
decisions and identify additional testing risks beyond
the mandatory acceptance criteria.

During cart discount validation, an AI-generated response
model expected a different JSON property name from the
one returned by the API. This resulted in a null value
and a failed assertion. I reproduced the request manually,
inspected the actual response and corrected the model
with AI assistance rather than weakening the assertion.

I also deliberately changed an expected HTTP status
from 200 to 201 to confirm that the framework detected
the mismatch and reported the endpoint, expected status
and actual status. I then restored the correct expectation
and successfully reran the test.

All nine mandatory scenarios passed repeated local
regression runs and a clean-clone execution.

Additional automated negative, boundary and performance
testing remains outside the current scope. Further testing
risks and potential improvements are documented in this README.
