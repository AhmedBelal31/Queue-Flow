---
description: Senior Angular Frontend Coding Rules & Design System for QueueFlow.Web
globs: ["QueueFlow.Web/**/*"]
---

# Angular Senior Coding Rules (QueueFlow.Web)

Follow these standards strictly for all Angular code in `QueueFlow.Web/`.

## 1. Modern Angular Architecture
- Use **Standalone Components** exclusively (never `NgModule`).
- Use **Feature-Based Folder Structure**:
  - `src/app/core/` — singleton services (`auth.service.ts`, `signalr.service.ts`, `api.service.ts`), functional HTTP interceptors (`auth.interceptor.ts`, `error.interceptor.ts`), functional route guards (`auth.guard.ts`, `role.guard.ts`), shared API models (`api-response.model.ts`).
  - `src/app/shared/` — reusable dumb/presentational UI components (buttons, badges, cards, modals, empty states, skeletons), pipes, and directives.
  - `src/app/features/<feature>/` — `pages/`, `components/`, `services/`, `models/`, and `<feature>.routes.ts` (lazy-loaded via `loadChildren` or `loadComponent`).
- Never import from one feature's internal components into another feature; share cross-feature code through `core/` or `shared/`.

## 2. State, Reactivity & Performance
- Prefer **Angular Signals** (`signal`, `computed`, `effect`, `input()`, `output()`) for synchronous UI and component state.
- Use **RxJS** for HTTP streams, SignalR events, and async pipelines (`takeUntilDestroyed()` — never leak subscriptions).
- Set `changeDetection: ChangeDetectionStrategy.OnPush` on every component.
- Use `inject()` function instead of constructor parameter injection.
- Use native control flow (`@if`, `@for` with `track`, `@switch`, `@defer`) instead of `*ngIf` / `*ngFor`.

## 3. Forms, Typing & Error Handling
- Strict TypeScript (`strict: true`, no `any`).
- Use **Typed Reactive Forms** (`NonNullableFormBuilder`) for all forms.
- Centralize API base URL in `environments/environment.ts` (`/api/v1`).
- Unwrap the backend `ApiResponse<T>` envelope cleanly in services/interceptors and surface RFC 9110 `ProblemDetails` messages cleanly to the user.

## 4. Component Cleanliness
- Separate **Smart (Container) Pages** from **Presentational (Dumb) Components**.
- Keep components focused and under ~200 lines; extract reusable sub-components and helper services.
- Never put HTTP calls directly inside components — always go through feature services.

## 5. Design System ("Warm Editorial / Modern Hospitality")
- **NEVER** use generic AI dark-mode blue/purple/neon themes.
- Palette:
  - Canvas background: `#FBF9F5` (Warm Ivory)
  - Card surface: `#FFFFFF` with subtle border `#EAE5DC`
  - Primary brand: `#1B4332` (Deep Forest Green), hover `#143326`
  - Secondary / Accent: `#D96B43` (Warm Terracotta) for primary CTAs (`Call Next`, alerts)
  - Text primary: `#1C1917` (Warm Charcoal), secondary: `#78716C` (Warm Stone)
  - Semantic statuses: Waiting `#B45309`, Called `#D96B43`, InProgress `#1B4332`, Completed `#15803D`, Cancelled/NoShow `#B91C1C`.
- Typography: `Plus Jakarta Sans` / `DM Sans` with `font-variant-numeric: tabular-nums` for ticket numbers, timers, and KPI counters.
- Fully responsive (desktop sidebar + mobile drawer) with smooth, subtle transitions and skeleton loading states.
