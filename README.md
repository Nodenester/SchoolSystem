# SchoolSystem

> **Built in December 2022** -- a school management system with NLP integration, created as a student project.

---

## What it does

A Blazor Server web application for managing student groups in schools. Key features:

- **Student group management** -- create groups, import students from CSV, organize by school location
- **Distance calculation** -- uses Google Maps Distance Matrix API to compute home-to-school distances (bicycling mode) and automatically determines bus card eligibility (threshold: 6 km)
- **Search with NLP awareness** -- live search across student records with Swedish-language keyword support ("varning" for borderline distances, "ja"/"nej" for bus card status)
- **Identity & auth** -- ASP.NET Core Identity with per-school data isolation
- **SharpNLP library** -- a custom NLP preprocessing library (tokenization, stop word removal, word numbering) built from scratch in C#

## Tech stack

- **Framework**: .NET 7 / Blazor Server
- **UI**: MudBlazor component library
- **Database**: SQL Server via Dapper (micro-ORM)
- **Auth**: ASP.NET Core Identity + Entity Framework Core
- **NLP**: SharpNLP -- custom library targeting .NET 5 (tokenizer, stop word filter, text operations)
- **APIs**: Google Maps Distance Matrix API

## Project structure

```
SchoolSystem/          -- Blazor Server app (.NET 7)
  Areas/DataBase/      -- DB access layer (Dapper)
  Areas/Identity/      -- Login/auth pages
  BzComps/             -- Blazor components (wizard steps, student list)
  Data/                -- Models (Student, Group, DistanceModel)
  Pages/               -- Main UI (Index.razor)

Sharpnlp/             -- Custom NLP library (.NET 5)
  Data/                -- Stop words list, text data, word numbers
  Pre_Proccesing/      -- Tokenizer, stop word removal, text operations
```

## Setup

1. Configure SQL Server connection string in `appsettings.json`
2. Add your Google Maps API key in `Pages/Index.razor`
3. Run EF Core migrations
4. `dotnet run`

## License

MIT

---

*This project is archived and not actively maintained.*
