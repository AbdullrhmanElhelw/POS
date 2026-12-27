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
