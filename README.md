# Doelloos

Doelloos is a darts score app. It keeps the score for several game variants, such as
501/301, Cut-throat and Around the World, so players don't have to calculate themselves. It is not
limited to these games, as this is a learning project in the first place.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.0.4xx (pinned in `global.json`)
- [Node.js](https://nodejs.org/) 24 LTS (for the web app)
- A trusted local HTTPS certificate:

  ```bash
  dotnet dev-certs https --trust
  ```

## Repository layout

| Path                          | Contents                                         |
  |-------------------------------|--------------------------------------------------|
| `src/Doelloos.Domain`         | Game rules, with no web or database dependencies |
| `src/Doelloos.Api`            | ASP.NET Core Minimal API, uses the domain        |
| `tests/Doelloos.Domain.Tests` | xUnit tests for the domain                       |
| `web/`                        | React + TypeScript app (not created yet)         |
| `specs/`                      | Feature specifications and plans                 |

## Build and test

Run from the repository root:

```bash
  dotnet build                                                                                                   
  dotnet test                                                                                                    
```                

## Run the API

```bash
  dotnet run --project src/Doelloos.Api --launch-profile https
```

The API listens on https://localhost:7252. HTTP requests to http://localhost:5043 are redirected to HTTPS.   