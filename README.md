

# Silent Voice — Backend

Professional ASP.NET Core Web API backend that provides audio transcription and sign-language translation services (English ↔ Arabic), user authentication, and persistent user history.

Key facts

- Solution: `Silent_Voice.sln`
- API project: `Silent_Voice`
- Target framework: .NET 9
- Remote repository: `https://github.com/Diab63/Silent-Voice-Backend` (branch `main`)

What this project does

- Accepts audio uploads, performs speech-to-text using Azure Cognitive Services, and translates text between English and Arabic.
- Accepts sign-language text input and returns translations.
- Manages users with JWT-based authentication, email confirmation (OTP), password reset, and Google sign-in.
- Persists transcripts and sign messages in SQL Server via EF Core and exposes endpoints to list, retrieve and delete history.

Repository layout

- `Silent_Voice/` — main Web API project
- `Controllers/`, `Services/`, `Models/`, `DTOs/` — application code
- `Data/` and `Migrations/` — EF Core DbContext and migrations
- `Storage/Audio/` — local audio storage (gitignored)

Clone and setup (recommended)

1. Clone the repository (from a terminal):

   git clone https://github.com/Diab63/Silent-Voice-Backend.git
   cd Silent_Voice

2. Restore and build:

   dotnet restore
   dotnet build

3. Configure secrets (do not commit):

   - Copy `appsettings.example.json` to `appsettings.Development.json` or set environment variables.
   - Required secrets: `ConnectionStrings:DefaultConnection`, `Jwt:SecretKey`, `Azure:SpeechKey`, `Azure:TranslatorKey`, `Email:SmtpUsername`, `Email:SmtpPassword`, `Google:ClientId`.

4. Apply EF Core migrations:

   dotnet ef database update --project Silent_Voice

5. Run the API locally:

   dotnet run --project Silent_Voice

   Or open `Silent_Voice.sln` in Visual Studio and run the API project.

Configuration and secrets

- Keep secrets out of source control. Use `appsettings.Development.json`, user-secrets (`dotnet user-secrets`), environment variables, or a secret manager such as Azure Key Vault.
- Example configuration keys:
  - `ConnectionStrings:DefaultConnection`
  - `Jwt:SecretKey`, `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes`
  - `Azure:SpeechKey`, `Azure:TranslatorKey`, `Azure:TranslatorEndpoint`
  - `Email:SmtpHost`, `Email:SmtpPort`, `Email:SmtpUsername`, `Email:SmtpPassword`

API summary (most-used endpoints)

- POST `/api/auth/register` — register a new user (sends OTP email)
- POST `/api/auth/confirm-email` — confirm email using OTP and return JWT
- POST `/api/auth/login` — login with email/password and receive JWT
- POST `/api/voice/transcribe` — authenticated: upload audio (form-data) and language to transcribe & translate
- GET `/api/voice/history` — list user's voice transcripts
- GET `/api/voice/{id}` — get a specific transcript
- DELETE `/api/voice/{id}` — delete a voice record
- GET `/api/voice/audio/{filename}` — download/serve stored audio file
- POST `/api/sign/save` — save and translate sign-language phrase
- GET `/api/sign/history` — list sign records

Recommendations before publishing to GitHub

- Remove or rotate any hard-coded secrets and fixed OTP values.
- Ensure `.gitignore` excludes `appsettings.*.json`, `secrets.json`, build output, IDE files and `Storage/Audio/`.
- Add a GitHub Actions workflow at `.github/workflows/ci.yml` to run `dotnet build` and tests on push/PR.
- Add a `LICENSE` (MIT recommended) and a `CONTRIBUTING.md` if you want community contributions.

Contributing

1. Fork the repository and create feature branches.
2. Run and test locally.
3. Open a pull request with a clear description and tests if applicable.

License

This project is distributed under the MIT License. See the `LICENSE` file for details.

Contact / support

Open an issue in the upstream repository for questions, bugs or feature requests.

