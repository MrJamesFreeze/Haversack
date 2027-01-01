# Haversack

[![GitHub Pages: Haversack](https://img.shields.io/badge/Github_Pages-Haversack-forestgreen?logo=github)](https://mrjamesfreeze.github.io/Haversack/)
[![Deploy to GitHub Pages](https://github.com/MrJamesFreeze/Haversack/actions/workflows/deploy.yml/badge.svg)](https://github.com/MrJamesFreeze/Haversack/actions/workflows/deploy.yml)

A small D&D toolbox that runs in the browser, installs as an app and works offline. Built with Blazor WebAssembly.

Current tools:

- **Calculator**: High Jump (with reach), Long Jump, Carrying Capacity, Falling and Suffocation
- **Average Value** of a dice roll, with its minimum and maximum
- **Travel**: distance per day and travel time by pace and terrain
- **Concentration**: the save DC after taking damage, and the chance to succeed
- **Food & Water**: supplies for a group, and how long a creature lasts without them
- **Encounters**: XP budget and difficulty of a combat encounter (5.5e only)

Most tools can switch between the 5.5e and 5e rules.

## Development

Requires the .NET 11 SDK.

```
dotnet watch --project src
```

Offline support is only active in the published build.

Each tool lives in its own folder under `src/Tools` and is listed in `src/Tools/Tool.cs`, which feeds the tool switcher. Components used by more than one tool belong in `src/Shared`.

## Deployment

Every push to `main` is published to GitHub Pages by [deploy.yml](.github/workflows/deploy.yml). In the repository settings, **Pages → Source** must be set to **GitHub Actions**.

## License

The code is available under the [MIT License](LICENSE). It doesn't cover the rule texts and tables from the System Reference Documents or the bundled fonts, which keep their own licenses listed below.

## Credits

This work includes material from the System Reference Document 5.2.1 (“SRD 5.2.1”) by Wizards of the Coast LLC, available at https://www.dndbeyond.com/srd. The SRD 5.2.1 is licensed under the Creative Commons Attribution 4.0 International License, available at https://creativecommons.org/licenses/by/4.0/legalcode.

This work includes material taken from the System Reference Document 5.1 (“SRD 5.1”) by Wizards of the Coast LLC and available at https://dnd.wizards.com/resources/systems-reference-document. The SRD 5.1 is licensed under the Creative Commons Attribution 4.0 International License available at https://creativecommons.org/licenses/by/4.0/legalcode.

Headings use [Cinzel Decorative](https://fonts.google.com/specimen/Cinzel+Decorative) and other text [Alegreya Sans](https://github.com/huertatipografica/Alegreya-Sans), both licensed under the [SIL Open Font License 1.1](https://openfontlicense.org).
