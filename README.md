# TokenConsoleAppWithSdk

A small .NET 10 console app that gets an access token from an auth server using the OAuth 2.0 client credentials flow. It uses [Refit](https://github.com/reactiveui/refit) for the HTTP calls.

## How it works

1. Reads the discovery document at `{Authority}/.well-known/openid-configuration`.
2. Checks that the issuer matches `Authority` and that the token endpoint uses HTTPS.
3. Posts the client ID, secret and scope to the token endpoint, in the form body.
4. Prints the access token, expiry, token type and scope.

## Requirements

- .NET 10 SDK
- An auth server with an HTTPS discovery endpoint
- A client ID and secret that are allowed to use client credentials

## Settings

| Key | What it is |
| --- | --- |
| `Authentication:Authority` | HTTPS address of the auth server |
| `Authentication:ClientId` | Your client ID |
| `Authentication:ClientSecret` | Your client secret |
| `Authentication:AccessScope` | Scope to ask for |

Set them as environment variables, using `__` in place of `:`. This keeps your secret out of git.

```bash
export Authentication__Authority="https://auth.example.com"
export Authentication__ClientId="my-client"
export Authentication__ClientSecret="my-secret"
export Authentication__AccessScope="my-api"
```

You can also put them in `appsettings.json`, but don't commit a real secret. Environment variables win over the file.

## Run

```bash
cd TokenConsoleAppWithSdk
dotnet run
```

Run it from the project folder, because the app looks for `appsettings.json` in the current folder.

The app exits with code `0` when it gets a token and `1` when it fails. It prints the access token to the console, so be careful where that output ends up.

## Project layout

| File | What it does |
| --- | --- |
| `Program.cs` | Loads settings, sets up services, prints the result |
| `TokenService.cs` | Runs the discovery and token steps |
| `IAuthApi.cs` | Refit interfaces for the two calls |
| `TokenResponse.cs` | Response records and JSON context |
| `AuthServiceSettings.cs` | Settings record |
