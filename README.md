# TfL API Automation Assessment

## Overview

C# API acceptance tests for the nine mandatory DummyJSON assessment scenarios.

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

- API clients own endpoint requests; Gherkin step definitions own assertions. Request and response models and reusable test data are kept separate from both.
- Scenario hooks create and dispose API request contexts; scenario-specific response state avoids sharing responses between scenarios.
- A shared HTTP status assertion reports the endpoint, expected status and actual status.
- Expected values are centralised where appropriate; cart totals are calculated from product endpoint data rather than copied from the cart response.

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

| Limitation | Implication or proposed mitigation |
|---|---|
| Simulated writes | DummyJSON does not persist creates, updates or deletes. Validate returned attributes; use a persistent test environment for transactional checks. |
| External API dependency | Availability, connectivity, rate limiting and dataset changes can affect results. Classify infrastructure failures separately and use controlled test data where possible. |
| Shared test oracle | Comparing endpoints can miss defects common to both. Use independently maintained reference data where available. |
| Scenario isolation | Scenario-level isolation is implemented; parallel execution safety has not been independently verified. Verify concurrent execution before enabling it. |
| Financial rounding | Expectations reflect observed API behaviour; confirm rounding rules with the business in a production system. |
| Ambiguous requirements | "Card" is interpreted as cart; discount interpretations are documented above. Neither interpretation has been formally clarified with the requirement owner. |

Automatic test retries are not configured to avoid masking genuine failures.

## Additional Risk-Based Coverage

The automated suite covers the nine mandatory acceptance scenarios. Further coverage would be prioritised according to business impact, likelihood of failure and environment suitability.

| Priority | Risk area | Proposed coverage |
|---|---|---|
| High | Authentication and authorisation | Invalid credentials, missing, invalid and expired tokens, unauthorised resource access |
| High | Financial integrity | Invalid quantities, discount combinations and rounding boundaries |
| High | Data integrity | Missing attributes, invalid types, null values and boundary values |
| High | API contracts | Required response properties, data types and nested structures |
| Medium | Functional error handling | Invalid identifiers, pagination boundaries, empty results and repeated deletion |
| Medium | Service resilience | Rate limiting, timeouts and transient failures |
| Medium | Performance | Response times and load testing in a suitable, authorised environment |

An invalid authentication token was manually verified to return HTTP 401. This scenario has not been automated.

The proposed scenarios remain outside the current automated scope. Expected behaviour would need to be confirmed against the API contract before implementation.

## Continuous Integration

GitHub Actions runs on pushes, pull requests and manual triggers. An Ubuntu runner checks out the repository, installs the SDK specified in global.json, restores dependencies, builds and executes the tests. TRX artifact publication is attempted even when tests fail.

See the [Actions dashboard](https://github.com/kaymaz95/tfl-api-automation/actions).

## Execution Evidence

| Execution | Result |
|---|---|
| Final local regression | 9 passed, 0 failed, 0 skipped |
| Clean-clone regression | 9 passed, 0 failed, 0 skipped |
| GitHub Actions regression | [Successful run](https://github.com/kaymaz95/tfl-api-automation/actions/runs/48534947430) |

Assertion effectiveness was verified by changing an expected HTTP status, observing the failure, restoring the expectation and rerunning the test successfully.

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
