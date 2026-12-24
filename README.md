# BookTracker API (.NET 11 + Clean Architecture + Gemini RAG)

Kitap kataloğu, kullanıcı incelemeleri, okuma listesi takibi (`WantToRead`, `Reading`, `Completed`) ve **Google Gemini** tabanlı yapay zeka özetleme / RAG benzer kitap önerisi sunan RESTful Web API projesi.

## Mimari Genel Bakış

- **BookTracker.API:** Controllers (`Books`, `Reviews`, `ReadingList`, `Ai`) ve `GlobalExceptionMiddleware`
- **BookTracker.Application:** `BookService`, `RecommendationService`, `VectorMath`, DTO'lar ve arayüzler
- **BookTracker.Domain:** `Book`, `Review`, `UserReadingList` varlıkları ve `ReadingStatus` enum'ı
- **BookTracker.Infrastructure:** `AppDbContext` (SQLite / EF Core) ve `GeminiAiService`

## Teknoloji Yığını

- **Platform:** .NET 11.0 (ASP.NET Core Web API, Swagger / OpenAPI)
- **Veritabanı:** SQLite + Entity Framework Core (Code-First Migrations)
- **Yapay Zeka & RAG:** Google Gemini API (`gemini-3.5-flash-lite` ile 3 maddelik özet, `gemini-embedding-2` + kosinüs benzerliği ile öneri)
- **Test & Kalite:** xUnit, Moq, Coverlet (%90.96 Application Line Coverage), SonarQube Community Build (`0` Issue, Quality Gate Passed)
- **Konteyner:** Multi-stage `Dockerfile` + `docker-compose.yml`

## Kurulum ve Çalıştırma

- **Yerel:** `dotnet user-secrets set "AI:ApiKey" "YOUR_KEY" --project src/BookTracker.API/BookTracker.API.csproj` ardından `dotnet ef database update --project src/BookTracker.Infrastructure --startup-project src/BookTracker.API` ve `dotnet run --project src/BookTracker.API/BookTracker.API.csproj` (`http://localhost:5052/swagger`)
- **Docker:** `$env:AI__ApiKey="YOUR_KEY"; docker compose up --build -d` (`http://localhost:8080/swagger`)

## Örnek Endpointler

- `POST /api/Books` — Yeni kitap ekler
- `GET /api/Books` — Tüm kitapları listeler
- `POST /api/Reviews/{bookId}` — Kitaba puan ve yorum ekler
- `PUT /api/ReadingList/{bookId}` — Okuma listesi durumunu günceller
- `POST /api/ai/summarize/{bookId}` — Gemini ile 3 maddelik spoiler-free özet üretir
- `POST /api/ai/embeddings/sync` — Eksik kitap vektörlerini SQLite üzerinde günceller
- `POST /api/ai/recommend` — Sorgu veya `bookId` ile benzer kitap önerir

## Test ve Kalite

- `dotnet test --collect:"XPlat Code Coverage"` (%90.96 Application Line Coverage, %75 Branch Coverage)
- SonarQube Quality Gate: **Passed** (`0` Bugs, `0` Vulnerabilities, `0` Open Issues) — `docs/CODE_REVIEW.md` & `docs/ADR.md`
