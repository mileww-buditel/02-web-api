# Web API (ASP.NET Core)

This solution covers **Web Services**, **RESTful APIs**, **HTTP methods**, and building **ASP.NET Core Web API controllers** with proper return types, status codes, and OpenAPI documentation.

It has two parts:

- `demo/` — a fully working Store API that demonstrates all five HTTP methods (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`), correct status codes, `ActionResult<T>`, `CreatedAtAction`, binding source inference, and XML doc comments visible in Scalar UI. We'll use it as a live reference during the lecture.
- `exercise/` — a student lab. The service layer is already wired up — your task is to implement the `GamesController` from scratch.

---

## Prerequisites

- .NET 10
- Docker

---

## Running the Projects

For the demo:

```powershell
cd demo
docker compose up --build -d
```

For the exercise:

```powershell
cd exercise
docker compose up --build -d
```

This starts:

- A SQL Server container on port `1433`
- An ASP.NET Web API container on port `8080`

Both run in the Development environment, so OpenAPI and the Scalar UI are enabled. Open `http://localhost:8080/scalar/v1`.

> You can also run locally with `dotnet run`, but you'll need a SQL Server instance matching the connection string in `appsettings*.json`. Always prefer Docker.

---

## Part 1: `demo`

### What's registered in `Program.cs`

```csharp
builder
    .Services
    .AddOpenApi()
    .AddDbContext<StoreDbContext>(...)
    .AddScoped<IProductService, ProductService>()
    .AddControllers();
```

On startup, it applies migrations and seeds some demo data.

### Endpoints

| Method   | Route                              | Description                                      |
| -------- | ---------------------------------- | ------------------------------------------------ |
| `GET`    | `/api/products`                    | Get all products                                 |
| `GET`    | `/api/products/{id}`               | Get a single product, or `404` if not found      |
| `POST`   | `/api/products`                    | Create a product (`201 Created` + `Location`)    |
| `PUT`    | `/api/products/{id}`               | Full update (`204 No Content`)                   |
| `PATCH`  | `/api/products/{id}/available`     | Mark a product as available (`204 No Content`)   |
| `PATCH`  | `/api/products/{id}/not-available` | Mark a product as unavailable (`204 No Content`) |
| `DELETE` | `/api/products/{id}`               | Delete a product (`204 No Content`)              |

### Seeded data

Categories: Electronics, Books, Home & Garden

Products: Laptop Pro 15, Wireless Headphones, Clean Code, The Pragmatic Programmer, Smart LED Bulb

---

## Part 2: `exercise`

Note — unlike the previous lab, the app **starts fine** as-is. The service layer (`IGameService`, `GameService`) and all DI registrations are already in place. Your task is to implement the controller.

### What's missing

1. `GamesController` does not inherit the correct base class and is missing the `[ApiController]` and `[Route]` attributes
2. None of the actions have HTTP method attributes (`[HttpGet]`, `[HttpPost]`, etc.)
3. All action return types are `IActionResult` instead of `ActionResult<T>` where appropriate
4. All action bodies throw `NotImplementedException`

### Your tasks

1. Make `GamesController` inherit `ControllerBase`
2. Add `[ApiController]` and `[Route("api/[controller]")]` to the class
3. Add the correct HTTP method attribute to each action:
   - `GetAll` → `[HttpGet]` (`/api/games`)
   - `GetById` → `[HttpGet("{id:int}")]` (`/api/games/{id}`)
   - `Create` → `[HttpPost]` (`/api/games`)
   - `Update` → `[HttpPut("{id:int}")]` (`/api/games/{id}`)
   - `SetGameAsAvailable` → `[HttpPatch("{id:int}/available")]`
   - `SetGameAsNotAvailable` → `[HttpPatch("{id:int}/not-available")]`
   - `Delete` → `[HttpDelete("{id:int}")]` (`/api/games/{id}`)
4. Inject `IGameService` via primary constructor
5. Implement each action body by calling the correct service method
6. Return the correct HTTP status codes (see below)
7. Change `GetAll`, `GetById`, and `Create` to return `ActionResult<T>` instead of `IActionResult`
8. Add a `/// <summary>` XML doc comment above each action

### You are done when:

- All endpoints return the correct status codes:
  - `GetAll` → `200 OK` with the list
  - `GetById` → `200 OK` with the game, or `404 Not Found`
  - `Create` → `201 Created` with a `Location` header pointing at the new resource
  - `Update`, `SetGameAsAvailable`, `SetGameAsNotAvailable`, `Delete` → `204 No Content`, or `404 Not Found`
- `POST /api/games` returns a `Location` header (use `CreatedAtAction(nameof(GetById), ...)`)
- `GetAll`, `GetById`, and `Create` return `ActionResult<T>`, not `IActionResult`
- All actions have a `/// <summary>` XML doc comment
- All actions are decorated with the correct HTTP method attribute

### Seeded data

Games: The Witcher 3 (RPG, 2015), Hollow Knight (Metroidvania, 2017), Celeste (Platformer, 2018), Hades (Roguelike, 2020)

---

## Grading

| Points | Requirement                                                                  |
| ------ | ---------------------------------------------------------------------------- |
| 2 pts  | All endpoints return the correct HTTP status codes                           |
| 2 pts  | `POST /api/games` returns a `Location` header pointing at the new resource   |
| 2 pts  | `GetAll`, `GetById`, and `Create` use `ActionResult<T>`, not `IActionResult` |
| 2 pts  | All actions have `/// <summary>` XML doc comments                            |
| 2 pts  | All actions are decorated with the correct HTTP method attributes            |
| **10** | **Total**                                                                    |

| Points   | Grade |
| -------- | ----- |
| 0–2 pts  | 2     |
| 3–4 pts  | 3     |
| 5–6 pts  | 4     |
| 7–8 pts  | 5     |
| 9–10 pts | 6     |

### Running the grading tests

The exercise comes with an automated grader. You'll need Docker for it.

From the `exercise/` folder:

```bash
docker compose run --rm --build grader
```

Each criterion shows as `[PASS]` or `[FAIL]` with a message explaining what's wrong.
