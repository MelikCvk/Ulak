# Contributing to Ulak

Thank you for considering a contribution. Ulak is an independently maintained open-source project. Constructive feedback and practical improvements are welcome.

## Ways to contribute

- Report reproducible bugs.
- Suggest focused improvements.
- Improve documentation or translations.
- Add or improve tests.
- Submit code changes that fit the project's architecture and goals.

For significant changes, open an issue first so the scope can be discussed before substantial work begins.

## Before you start

1. Check existing issues and pull requests to avoid duplicate work.
2. For a bug report, include reproduction steps, expected behavior, actual behavior, and relevant logs. Remove passwords, tokens, personal data, and secrets.
3. For a feature proposal, explain the user problem and the smallest useful solution.

## Development workflow

1. Fork the repository.
2. Create a focused branch from the default branch.
3. Make a small, clearly scoped change.
4. Restore dependencies and build the solution:

   dotnet restore

   dotnet build

5. If automated test projects are present, run the applicable tests:

   dotnet test

6. Update documentation when behavior, setup, or configuration changes.
7. Open a pull request describing the problem, solution, and verification performed.

## Pull request expectations

- Keep pull requests focused and reasonably small.
- Explain user-visible behavior changes.
- Include screenshots for meaningful UI changes where useful.
- Do not include secrets, production data, personal information, or unrelated formatting changes.
- Do not claim tests passed unless you ran them.

## Code and security

- Follow existing C# and ASP.NET Core conventions.
- Validate untrusted input and enforce authorization on the server.
- Treat uploaded files and rich-text content as untrusted.
- Never commit connection strings containing credentials, API keys, passwords, or private certificates.
- Report suspected vulnerabilities privately as described in [SECURITY.md](SECURITY.md).

## Communication

Be respectful and constructive. Please allow time for maintainer review. A pull request is not guaranteed to be merged.
