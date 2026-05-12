# MegaTec Task - Part B

## AI Usage

AI tools were used during the development process in order to improve code quality, validate architectural decisions, and optimize implementation details.

Main usage areas:
- Entity Framework Core migration planning
- Database schema evolution without data loss
- Reverse keyboard search logic
- Query optimization with DTO projection
- Layered architecture improvements
- Validation and debugging assistance

---

## Code Improvement Example

The original implementation supported search by exact full name only.

The search mechanism was improved to support:
- Partial name matching
- Separate first and last name search
- Reverse keyboard search (English keyboard input mapped to Hebrew)
- Filtering active and inactive records

Example:
Input:
pbhbv

Possible Result:
פנינה

---

## Design Decision

A layered architecture approach was used:

- Controllers handle HTTP requests only
- Services contain business logic
- Data layer manages persistence with Entity Framework Core

DTO projection was used instead of returning entities directly from the database in order to:
- Reduce unnecessary data exposure
- Improve maintainability
- Keep API contracts stable
- Optimize generated SQL queries

---

## Additional Notes

Database migrations were implemented incrementally in order to preserve existing data and avoid breaking changes during schema evolution.

The FullName field was gradually migrated into:
- FirstName
- LastName

while maintaining backward compatibility during the transition phase.