# 06 Testing — Level 6

## Goal

Demonstrate how to validate code at multiple levels with practical test examples.

## Topics Covered

- Unit tests vs integration tests
- Test doubles and mocking
- WebApplicationFactory for integration tests
- EF Core InMemory limitations
- Testing async code
- Arrange-Act-Assert pattern
- Code coverage philosophy

## Code Examples

- `UnitTests/ProductServiceTests.cs` — service layer tests
- `IntegrationTests/ApiTests.cs` — Minimal API integration tests

## Interview Readiness

I should be able to explain:

- Unit vs integration test boundaries
- Why EF Core InMemory can hide bugs
- When mocking adds value vs when it adds fragility
- How WebApplicationFactory works
- How to test Minimal APIs end-to-end
