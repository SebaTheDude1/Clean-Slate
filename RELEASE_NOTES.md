Release notes
=============

Changes in this batch:

- Identity Vault: persona generation, SQLite-backed store, per-profile folders
- Playwright integration: launch per-profile persistent contexts, save/load cookies + localStorage
- Form-filler runner: configurable actions (fill/type/click) for testing
- UI: IdentityVaultPage UI polish, Save Session / Fill Form actions, delete confirmation
- Tests: added integration tests and Playwright scaffolding
- CI: Added GitHub Actions workflow to build and run tests

How to create a release branch (local):

```powershell
git checkout -b release/v1.0.0
git add .
git commit -m "chore(release): prepare v1.0.0"
git push -u origin release/v1.0.0
```

Notes:
- Playwright browser binaries may need installation: run `playwright install` in the solution folder before using Playwright features.
