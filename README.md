# Onion Architecture — .NET 10 Library Loan API

Companion repository for Lesson 3 ("Domain-Centric (Onion) Architecture") of
[Software Architecture Fundamentals](https://adrianbailador.github.io/courses/01-software-architecture-fundamentals).

A small library-loan API, structured as the classic Onion rings:

```
OnionArchitecture.Domain            <- entities, value objects, repository interfaces (the center)
OnionArchitecture.DomainServices    <- BorrowingPolicy: cross-entity rules that don't belong to one entity
OnionArchitecture.Application       <- use cases (BorrowBookService, ReturnBookService), IClock
OnionArchitecture.Infrastructure    <- EF Core (InMemory provider), SystemClock
OnionArchitecture.Api               <- minimal API endpoints (the outermost ring)
```

Each ring only references the rings inside it. `OnionArchitecture.Domain` has
no project reference at all — not even to `DomainServices` — and a test
enforces that with reflection, not just a diagram.

## Running it

```bash
dotnet test   # 20 tests
dotnet run --project src/OnionArchitecture.Api
```

## Endpoints

- `POST /members` — `{ "name": "Alex Rivera" }`
- `POST /books` — `{ "title": "Domain-Driven Design", "isbn": "9780321125217" }`
- `POST /loans` — `{ "bookId": "...", "memberId": "..." }`
- `POST /loans/{loanId}/return`

## The two bugs the tests exist to catch

- **Overdue boundary:** a loan due *today* is not yet overdue — only strictly
  past `DueDate` counts. `LoanTests.Loan_due_today_is_not_overdue` pins this
  down.
- **Full history vs. active loans:** `BorrowingPolicy` must count a member's
  *active* loans against the borrowing limit, not every loan they've ever
  taken and returned.
  `BorrowingPolicyTests.Evaluate_counts_only_active_loans_not_the_members_full_history`
  guards it.
