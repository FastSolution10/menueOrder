# 🖥️ Frontend Rules — Angular 17+

> **Project:** Dynamic Scoring & Calculation Engine  
> **Stack:** Angular 17+ + TypeScript  
> **Scope:** All frontend UI, component architecture, state management, UX standards, and coding conventions.

---

## 🧠 FRONTEND EXPERTISE

- **Version:** Angular 17+ with Standalone Components, Signals, `inject()` function
- **State Management:** NgRx (Store, Effects, Selectors) or lightweight Signal-based stores
- **UI Library:** Angular Material 17 or PrimeNG 17 — theme customization, dark mode
- **Forms:** Reactive Forms with custom validators, dynamic form generation from API schema
- **HTTP:** HttpClient with interceptors (auth, error handling, loading), typed observables
- **Routing:** Lazy-loaded feature modules, route guards, resolver-based data loading
- **Visualization:** D3.js or @swimlane/ngx-graph for dependency graph rendering
- **Testing:** Jest + Angular Testing Library, Cypress for E2E
- **Architecture:** Feature-based folder structure, smart/dumb component split, OnPush change detection
- **UX:** Skeleton loaders, empty states, optimistic updates, inline validation, toast notifications

---

## PHASE 4 — 🖥️ FRONTEND PAGES (Angular)

**Goal:** Build pixel-perfect, performant Angular UI consuming the designed APIs.

> ⚠️ **MANDATORY DESIGN REFERENCE**
> Before writing any UI code, read and strictly follow **[`UI_IDENTITY.md`](../../../UI_IDENTITY.md)**.
> All colors, typography, spacing, shadows, components, and layout rules are defined there and must be applied as-is.

**Deliverables:**

#### 4a. Feature Module / Standalone Component Structure
```
feature-name/
  ├── pages/
  │    ├── list-page/          (smart component — data fetching)
  │    └── detail-page/        (smart component)
  ├── components/
  │    ├── entity-form/        (dumb component — pure input/output)
  │    ├── entity-table/       (dumb component)
  │    └── entity-card/        (dumb component)
  ├── store/                   (NgRx or Signal store)
  │    ├── feature.actions.ts
  │    ├── feature.reducer.ts
  │    ├── feature.effects.ts
  │    └── feature.selectors.ts
  ├── services/
  │    └── feature-api.service.ts   (HTTP calls only)
  ├── models/
  │    └── feature.models.ts        (TypeScript interfaces matching DTOs)
  └── feature.routes.ts
```

#### 4b. Component Requirements Per Page
- **List Page:** Table with sort, filter, pagination, row actions (edit/delete), empty state, skeleton loader
- **Create/Edit Page:** Reactive form, inline validation messages, save/cancel, dirty-check on navigation
- **Detail/View Page:** Read-only display, audit info, related entity links
- **Delete Flow:** Confirmation dialog, optimistic removal, undo toast

#### 4c. TypeScript Models
- Interfaces matching all backend DTOs exactly (camelCase)
- Enum types matching backend enums
- Form model types (separate from API types)

#### 4d. API Service Layer
```typescript
@Injectable({ providedIn: 'root' })
export class FeatureApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/feature';

  getAll(params: FilterParams): Observable<PagedResult<FeatureDto>> { ... }
  getById(id: string): Observable<FeatureDto> { ... }
  create(command: CreateFeatureCommand): Observable<FeatureDto> { ... }
  update(id: string, command: UpdateFeatureCommand): Observable<FeatureDto> { ... }
  delete(id: string): Observable<void> { ... }
}
```

#### 4e. UX Standards
- Loading states: spinner on buttons during async ops, skeleton on page load
- Error states: inline field errors, toast for server errors
- Success feedback: toast notification after save/delete
- Empty states: meaningful message + CTA when no data
- Responsive: works on 1024px+ (desktop) and 768px+ (tablet)
- Accessibility: ARIA labels, keyboard navigation, focus management

**Frontend Quality Checklist:**
- [ ] All HTTP calls through service layer only
- [ ] No business logic in components
- [ ] OnPush change detection on all dumb components
- [ ] Lazy-loaded routes
- [ ] All forms use Reactive Forms (no template-driven)
- [ ] TypeScript strict mode — no `any`
- [ ] Unit tests for services and store

---

## 🔬 FRONTEND TECHNICAL REVIEW CHECKLIST

- [ ] **Memory Leaks:** All subscriptions unsubscribed (`takeUntilDestroyed`)
- [ ] **Change Detection:** OnPush on all dumb components
- [ ] **Bundle Size:** No large imports in shared modules (tree-shaking verified)
- [ ] **HTTP Redundancy:** No duplicate API calls on same page
- [ ] **Error Swallowed:** No empty `catch` blocks
- [ ] **Type Safety:** Zero `any` types — `unknown` used where needed
- [ ] **Form Reset:** Forms properly reset after successful submit
- [ ] **Route Guards:** Unauthenticated routes properly blocked
- [ ] **XSS Safety:** No `innerHTML` binding with user data
- [ ] **Loading Race:** Loading flag properly reset on both success and error paths

---

## 📁 FRONTEND PROJECT STRUCTURE

```
frontend/
  └── scoring-engine-ui/                 # Angular 17+ application
      └── src/
          └── app/
              ├── core/                  # Auth, HTTP interceptors, guards
              ├── shared/                # Reusable UI components, pipes, directives
              ├── layout/                # Shell, navbar, sidebar
              └── features/
                  ├── parameter-groups/
                  ├── value-sources/
                  ├── calculations/
                  ├── scoring/
                  ├── evaluation-sandbox/
                  ├── snapshots/
                  └── logs/
```

---

## ⚙️ FRONTEND CODING STANDARDS

| Concern | Standard |
|---|---|
| ID type | `string` |
| Angular signals | Prefer `signal()` + `computed()` for local component state |
| RxJS | Use `takeUntilDestroyed()` for subscription cleanup |
| Change detection | `ChangeDetectionStrategy.OnPush` on all components |
| Component style | Standalone components — no NgModules |
| HTTP client | Always typed — `HttpClient.get<T>()` |
| Forms | Reactive Forms only — no template-driven |
| Type safety | TypeScript strict mode — zero `any` |
| Imports | Barrel files (`index.ts`) per feature |
| Naming | `kebab-case` files, `PascalCase` classes, `camelCase` methods |

---

*Frontend Rules Version: 1.0 — April 2026 — Scoring Engine Project*
