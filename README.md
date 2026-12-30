# Haversack

A small D&D toolbox that runs in the browser, installs as an app and works offline. Built with Blazor WebAssembly.

Currently it calculates:

- **High Jump** and **Long Jump** from Strength, in feet and meters
- **Suffocation**: how long a creature can hold its breath, from Constitution
- **Average Value** of a dice roll, with its minimum and maximum

## Development

Requires the .NET 11 SDK.

```
dotnet watch --project src
```

Offline support is only active in the published build.

Each tool lives in its own folder under `src/Tools`. Components used by more than one tool belong in `src/Shared`.

## Deployment

Every push to `main` is published to GitHub Pages by [deploy.yml](.github/workflows/deploy.yml). In the repository settings, **Pages → Source** must be set to **GitHub Actions**.

## Credits

Rule texts come from the System Reference Document 5.2.1 by Wizards of the Coast LLC, licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/legalcode). Headings use [Cinzel](https://github.com/NDISCOVER/Cinzel), licensed under the [SIL Open Font License 1.1](https://openfontlicense.org).
