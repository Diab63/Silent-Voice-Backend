# Silent Voice — One Slide Per Section (Technical Project Report)

This README presents a one-slide-per-section technical report suitable for converting into PowerPoint slides. Each "Slide" maps to a presentation slide and contains concise, structured bullets drawn from the repository codebase.

Slide 1 — Project Overview

- Project name: Silent Voice (backend)
- Purpose: Provide REST APIs that convert audio and sign-language input into transcribed text and translations (English ↔ Arabic), manage user accounts, and persist user history.
- Problem solved: Enables voice and sign inputs to be understood, translated and archived for users (improves accessibility for hearing-impaired and multilingual users).
- Primary users: Mobile/web clients (end users), admins/maintainers, and external services (Azure Cognitive Services, Azure Translator, SMTP, Google sign-in).

Slide 2 — System Architecture (style & layers)

- Architectural style: Layered ASP.NET Core Web API (Controllers → Services → Data) with Dependency Injection.
- Layers: API controllers, Service layer (business logic), Data layer (EF Core DbContext + entities), External integrations (Azure, SMTP, Google).
- Not a strict Clean Architecture but follows separation of concerns and DTO-driven boundaries.

Slide 3 — Modules & Components

- Controllers: `AuthController`, `VoiceController`, `SignController` (handle HTTP, auth, validation).
- Services: `AuthService`, `VoiceService`, `SignService`, `TranslationService`, `EmailService` (interface-driven implementations).
- Data: `ApplicationDbContext`, Entities: `AppUser`, `VoiceTxt`, `SignTxt` and EF Core migrations snapshot.
- Helpers: `JwtHelper` (token generation) and DTOs under `DTOs/*`.

Slide 4 — Request Flow (high level)

- Client → Controller (auth/validation) → Service (business logic) → External calls (Azure, SMTP) & DbContext → Response DTO.
- Long-running work (audio transcription) is performed synchronously inside the request (no queueing or background worker).

Slide 5 — Technologies Used

- Platform: .NET 9, ASP.NET Core Web API.
- Persistence: Microsoft SQL Server via Entity Framework Core 9.0.
- Speech: Azure Cognitive Services Speech SDK (`Microsoft.CognitiveServices.Speech`).
- Translation: Azure Translator REST API (HttpClient + `Newtonsoft.Json`).
- Auth: JWT (HMAC-SHA256); Password hashing via BCrypt.
- Other: MailKit/MimeKit for SMTP, Google.Apis.Auth for Google IdToken validation, Scalar.AspNetCore and OpenAPI support.

Slide 6 — Authentication & Security

- Authentication: JWT bearer tokens issued after email confirmation / Google login. Token includes claims: UserID, Email, GivenName, Surname, jti.
- Passwords: hashed with BCrypt (`BCrypt.Net`), verified on login.
- OTP flows: Email confirmation and password reset use OTP stored in DB with expiry and attempt counters.
- Authorization: `[Authorize]` attribute on voice and sign controllers; user identity read from ClaimTypes.NameIdentifier.
- Security concerns: secrets (DB, JWT, Azure keys, SMTP) currently in `appsettings.json`; registration uses a fixed OTP string during dev; no rate-limiting or structured logging.

Slide 7 — Core Features (by module)

- Auth: register, confirm email (OTP), login, forgot/reset password, Google login, resend OTPs.
- Voice: upload audio, validate type/size, save file, transcribe via Azure Speech SDK, translate via Azure Translator, persist transcripts, list/get/delete history, serve audio file.
- Sign: save English sentence, translate to Arabic, persist sign records, list/get/delete.
- Email: send HTML OTP messages for confirmation and password reset via SMTP.

Slide 8 — API Structure (main endpoints)

- `POST /api/auth/register` — register user (sends OTP email).
- `POST /api/auth/confirm-email` — confirm OTP and receive JWT.
- `POST /api/auth/login` — email + password login (returns JWT).
- `POST /api/voice/transcribe` — authenticated; upload audio (form-data) + language (`en`/`ar`) → transcribe & translate.
- `GET /api/voice/history`, `GET /api/voice/{id}`, `DELETE /api/voice/{id}`, `GET /api/voice/audio/{filename}`.
- `POST /api/sign/save`, `GET /api/sign/history`, `GET /api/sign/{id}`, `DELETE /api/sign/{id}`.

Slide 9 — Database Design (entities & relationships)

- `Users` (`AppUser`): `UserID` (PK, GUID string), `FName`, `LName`, `Email` (unique), `Password` (hashed), `IsEmailConfirmed`, OTP & reset fields, `CreatedAt`, `LastLoginAt`.
- `VoiceTexts` (`VoiceTxt`): `VoiceID` (PK), `VoiceEn` (filename), `TranscriptedtextEn`, `TranscriptedtextAr`, `Date`, `UserID` (FK) — cascade delete.
- `SignTexts` (`SignTxt`): `SignID` (PK), `TranscriptedtextEn`, `TranscriptedtextAr`, `Date`, `UserID` (FK) — cascade delete.

Slide 10 — External Integrations

- Azure Speech SDK: continuous recognition using `SpeechRecognizer` and `AudioConfig.FromWavFileInput` (speech key in config).
- Azure Translator REST API: HttpClient calls with subscription key and region header to translate between `en` and `ar`.
- Google Sign-In: validate IdToken using `GoogleJsonWebSignature.ValidateAsync` (requires `Google:ClientId`).
- SMTP: MailKit for sending OTP emails (credentials read from configuration).

Slide 11 — Data Flow Examples (step-by-step)

- Register → save user with hashed password + OTP → send OTP email → return registration DTO.
- Confirm Email → validate OTP & expiry → set `IsEmailConfirmed` → generate JWT via `JwtHelper` → return token.
- Transcribe Audio → save file to `Storage/Audio` → create `SpeechRecognizer` → continuous recognition collects text → translate to other language → persist `VoiceTxt` → return `VoiceResponseDto`.

Slide 12 — Deployment, Configuration & Ops

- Config sources: `appsettings.json` (current), environment variables supported by ASP.NET Core configuration system.
- Important keys/variables: `ConnectionStrings:DefaultConnection`, `Jwt:SecretKey|Issuer|Audience|ExpiryMinutes`, `Azure:SpeechKey`, `Azure:TranslatorKey|TranslatorEndpoint`, `Email:SmtpUsername|SmtpPassword`, `Google:ClientId`.
- Project built for `net9.0` and configured with `RuntimeIdentifier=win-x64` (adjust RID for other hosts).
- Recommended production changes: move secrets to environment/KeyVault, enable structured logging, add background queue for heavy transcription, add CI/CD pipeline and monitoring.

Slide 13 — Diagram Description (textual)

- Boxes and arrows (text diagram):
  - Client (Mobile/Web)
    -> HTTP → Web API (Controllers)
      -> Service Layer (Auth / Voice / Sign)
         -> EF Core → SQL Server (Users, VoiceTexts, SignTexts)
         -> Azure Speech SDK (audio transcription)
         -> Azure Translator (text translation)
         -> SMTP (send OTP emails)
         -> Google IdToken validation

Slide 14 — Key Technical Highlights & Recommendations

- Design patterns: DI, Repository-like EF usage, Service layer, DTO pattern, JWT stateless auth.
- Strengths: simple clear layering, direct Azure integration, complete auth flows with OTP, persistent history features.
- Improvements: remove secrets from repo, replace fixed OTP in register, add background processing for long transcriptions, add structured logging & observability, implement rate-limiting and input sanitization.

Slide 15 — File Map & Important Files (quick reference)

- `Program.cs` — DI, middleware, auth setup, OpenAPI.
- `Silent_Voice.csproj` — target framework and NuGet packages.
- `appsettings.json` — connection string and keys (sensitive values present currently).
- `Data/ApplicationDbContext.cs`, `Migrations/*` — EF Core mappings and snapshot.
- `Models/*` — `AppUser`, `VoiceTxt`, `SignTxt`.
- `Controllers/*` and `Services/*` — main API surface and business logic.

Appendix — Next steps I can do for you

- Populate README TODOs with concrete values extracted from the repository (project names, connection strings, keys masked).
- Generate slide speaker notes or markdown slide files (one file per slide) to speed PowerPoint creation.
- Create a minimal GitHub Actions workflow for build + test + publish.

If you want me to update the README further (for example: add masked `appsettings` example, speaker notes per slide, or generate slide-ready markdown files), reply with the chosen option.
