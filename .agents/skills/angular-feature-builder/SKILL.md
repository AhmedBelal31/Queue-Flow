---
name: angular-feature-builder
description: Step-by-step senior workflow for adding a new feature module in QueueFlow.Web (Angular standalone + Signals + OnPush + Tailwind Warm Editorial theme).
---

# Angular Feature Builder Skill (QueueFlow.Web)

When adding a new feature `<feature>` to `QueueFlow.Web/src/app/features/<feature>/`:

1. **Models (`models/<feature>.models.ts`)**: Define strict TypeScript interfaces matching the ASP.NET Core `/api/v1` DTOs (zero `any`).
2. **Service (`services/<feature>.service.ts`)**: `providedIn: 'root'`, using `inject(HttpClient)`, unwrapping `ApiResponse<T>`, returning typed `Observable<T>`.
3. **Presentational Components (`components/`)**: Standalone, `ChangeDetectionStrategy.OnPush`, signal `input()`/`output()`, Warm Editorial palette (`#FBF9F5`, `#1B4332`, `#D96B43`, `#1C1917`), `tabular-nums` for numbers/timers.
4. **Smart Page Component (`pages/`)**: Connects feature service + Signals (`signal`, `computed`), handles loading skeletons, empty states, and RFC 9110 `ProblemDetails` error alerts.
5. **Lazy Routes (`<feature>.routes.ts`)**: Export `Routes`, register in `app.routes.ts` with `loadChildren` + appropriate `authGuard` / `roleGuard`.
6. **Verify**: Run `npm run build` inside `QueueFlow.Web/` and confirm zero TypeScript or template errors.
