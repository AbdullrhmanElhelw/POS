# GeneralPOS Project Rules

## Blazor UI Architecture & File Separation
When creating or refactoring any Blazor page or UI feature in `src/POS.Web`:

1. **Componentize Pages:**
   - Break pages into focused, single-purpose child components (e.g., stats bar, filter/tabs bar, item cards, add/edit forms) under a dedicated subfolder next to the page instead of cramming multiple forms and sections into one `.razor` file.
   - Keep forms focused (e.g., toggled/opened on demand or cleanly isolated) so the main workspace remains uncluttered.

2. **Strict File Separation (`.razor` / `.razor.cs` / `.razor.css`):**
   - `.razor`: Markup and component composition only. **Do not** place `@code { ... }` blocks in `.razor` files.
   - `.razor.cs`: All C# code-behind (`public partial class ...`), injected services, parameters, state, and event handlers.
   - `.razor.css`: Component-scoped CSS for custom layout/styling alongside Tailwind CSS utilities.

3. **CSS Build Verification:**
   - After modifying `.razor` or `.razor.css` files in `src/POS.Web`, run `npm.cmd --prefix src/POS.Web run css:build` before running `dotnet build` and `dotnet test`.

## Code Structure, Validation & Testing
When implementing any new feature, domain entity, command/query, or UI model:

1. **One Type Per File:**
   - Place each class, record, or enum in its own dedicated `.cs` file matching the type name. **Do not** group multiple classes, records, or DTOs into a single `.cs` file.

2. **Validation Per Command & Model:**
   - Add a dedicated FluentValidation validator (`AbstractValidator<T>`) in its own file for every new command/request, alongside domain invariants inside entity methods.

3. **Unit Testing Per Feature:**
   - Write dedicated unit tests in `tests/POS.UnitTests/` for every new feature (covering happy paths, validation errors, and edge cases) and verify all tests pass with `dotnet test`.
