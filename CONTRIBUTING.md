| 🇺🇸 [en](CONTRIBUTING.md) | 🇪🇸 [es](CONTRIBUTING.es.md) | 🇮🇹 [it](CONTRIBUTING.it.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|---|---|

# Contributing

Contributions to Air Hockey Pro are welcome.

This is the second game of a didactic series, so the code is meant to be read as much as
played. Contributions may include bug fixes, gameplay ideas, balance adjustments,
translations, documentation improvements and clearer code.

## Issues

Use issues to report bugs, propose ideas or discuss significant changes.

For a bug, provide when possible:

* Game version (shown on the main menu) and operating system
* Control scheme (keyboard, mouse or gamepad)
* Steps to reproduce, what happened and what you expected

For an idea, explain the motivation and how it changes the way the game is played.

## Pull Requests

Keep pull requests focused and explain what was changed and why.

For significant changes (new modes, new stages, architecture changes), open an issue first
to discuss the proposal.

Before opening a pull request:

* Run `dotnet build` and `dotnet test`. Warnings are errors, so the build must be clean.
* Play the change at least once: tests do not show whether something is fun.

## Code Guidelines

Contributions should:

* Keep `Core/` free of MonoGame: game rules stay testable without a window.
* Communicate through events (`EventBus`) instead of direct calls between systems.
* Document every public member with `/// <summary>`; the build fails without it.
* Write every `using` explicitly (implicit usings are off).
* Add or update tests in `tests/` for changes in `Core/`.
* Write code comments in English and explain why, not only what: people learn from them.
* Keep physics changes inside `Core/Match.cs` and `Core/Mallet.cs`, and cover them with tests in `MatchTests`.
* Back balance changes with numbers, for example a simulation of many matches (see
  [How-to recipes](docs/03-how-to/README.md)).

## Translations

The game and its documentation are available in English, Spanish, Italian, Brazilian
Portuguese and German (game only).

* A new text needs its key in every file in `src/AirHockeyPro/Content/Lang/`.
* Texts must use Latin-1 characters only (the range included in the fonts) and stay short,
  because buttons and menu rows have fixed widths.
* A documentation change should reach every language. If you cannot translate it, change
  the English version and say so in the pull request.
* Story texts (chapters, rival lines, epilogues) are part of the game: a new one needs every language too.
* Native speakers are especially welcome to review existing translations.

## Assets

Art is primitive shapes, and all sound and music are synthesized by code. Do not add
images, sounds, music or fonts you do not have the right to share. New fonts must use a
license that allows redistribution, such as the SIL Open Font License.

## Discussions

Different perspectives are welcome. Critique ideas and code rather than individuals, and
keep discussions constructive.

## License

By contributing, you agree that your contributions may be distributed under the project's
[MIT License](LICENSE).
