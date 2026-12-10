# CV Site

Web API שמציג את תיק העבודות שלי מ-GitHub ומאפשר חיפוש ב-repositories ציבוריים.

## מה יש

- **Portfolio** – כל ה-repositories שלי: שפות, קומיט אחרון, כוכבים, pull requests וקישור לאתר.
- **Search** – חיפוש ב-repositories ציבוריים לפי שם, שפה ושם משתמש.
- **Cache** – ה-portfolio נשמר בזיכרון ומתרענן רק כשיש פעילות חדשה שלי ב-GitHub.

## מבנה

```
CvSite.API       Controllers, Cache (Decorator), Program.cs
CvSite.Service   GitHubService (Octokit), DTOs, Options
```

## הרצה

1. ליצור Personal Access Token ב-GitHub (קריאה בלבד).
2. לשמור אותו ב-User Secrets של `CvSite.API`:

```bash
dotnet user-secrets set "GitHub:UserName" "<username>" --project CvSite.API
```

```bash
dotnet user-secrets set "GitHub:Token" "<token>" --project CvSite.API
```

3. להריץ:

```bash
dotnet run --project CvSite.API
```

4. לפתוח את `http://localhost:5062/swagger`

## Endpoints

```
GET /api/GitHub/portfolio
GET /api/GitHub/search?name=&language=&userName=
```

---

## English

A .NET Web API that shows my GitHub portfolio and searches public repositories.

**Features:** portfolio (languages, last commit, stars, PRs, homepage), search by name / language / user, in-memory cache that refreshes only when there is new GitHub activity.

**Tech:** .NET 10, Octokit, Options Pattern, IMemoryCache, Scrutor (Decorator), Swagger UI.

**Run:** set `GitHub:UserName` and `GitHub:Token` in User Secrets, then `dotnet run --project CvSite.API` and open `/swagger`.
