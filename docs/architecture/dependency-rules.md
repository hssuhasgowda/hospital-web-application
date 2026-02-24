# Dependency Rules

To maintain the integrity of the Clean Architecture, the following rules must be strictly enforced:

## 🚫 Forbidden Patterns

1.  **Infrastructure in UI**: 
    *   **Rule**: NEVER use `Hospital.Infrastructure` classes directly inside Razor components (`.razor`).
    *   **Why**: The UI should only know about the Application layer (Commands/Queries/DTOs). Infrastructure is an implementation detail that can change.

2.  **Business Logic in Web**:
    *   **Rule**: NEVER place business logic (validations, calculations, rules) in the Web project.
    *   **Why**: Business logic belongs in the Domain or Application layers. The Web layer is purely for presentation and input handling.

3.  **Application Depending on UI**:
    *   **Rule**: The Application layer must NEVER depend on the Web layer.
    *   **Why**: The Application layer orchestrates the use cases and should be independent of how the user interacts with the system (Web, Mobile, CLI).

## ✅ Allowed Dependencies

*   **Web** -> **Application** (Commands, Queries, DTOs)
*   **Web** -> **Infrastructure** (Only for DI Registration in `Program.cs`)
*   **Infrastructure** -> **Application** (Interfaces)
*   **Application** -> **Domain**
*   **Domain** -> **(Zero Dependencies)**
