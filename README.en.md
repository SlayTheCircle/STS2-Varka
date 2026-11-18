# STS2-Varka · Varka

[简体中文](README.md)

A Varka mod for Slay the Spire 2. See [STATUS.md](STATUS.md) for implemented state and limits.

Support follows only the latest version of each official game branch (stable and beta); older versions receive no LTS or ongoing compatibility maintenance. See the [versioning policy](docs/dev/versioning.md).

## Current delivery state

A complete local playtest candidate is available for the maintainer, with the latest beta version as the primary test target (see STATUS for the version actually validated). No public release or Workshop item has been published. See the [playtest instructions](docs/playtest.md) and [STATUS.md](STATUS.md) for installation and validation limits. The candidate includes the DLL, PCK, and matching manifest; compiling the DLL alone is a development check.

## Development

Requirements: Bash, Python 3.11+, and the .NET SDK selected by `global.json`. Full asset builds also require the Godot 4.5.1 standard editor and local artwork. Obtain game reference assemblies from your own matching game installation. RitsuLib must include `compat/`, `shared/`, and `RitsuLib.References.props`.

```bash
cp .local-dev.env.example .local-dev.env   # Configure local dependency and tool locations
./scripts/check.sh                 # Source checks; no game DLLs or artwork required
./scripts/restore-refs.sh          # Copy references from GAME_DIR
./scripts/build.sh --dll-only      # Compile the DLL only
./scripts/check.sh --full          # Full assets, compilation, and PCK checks
```

See the [contributor guide](CONTRIBUTING.md) and [build pipeline](docs/dev/pipeline.md). Read the private entry `local_dev/README.md` first when a local workspace exists.

## Documentation

- [Documentation index](docs/README.md) · [Developer docs](docs/dev/README.md) · [Design docs](docs/design/README.md) · [Technical history](docs/history/README.md) · [Changelog](CHANGELOG.md) · [Roadmap](docs/roadmap.md)
- Community: [Code of conduct](CODE_OF_CONDUCT.md), [Security policy](SECURITY.md), [Support](SUPPORT.md), [Credits](CREDITS.md).

## License and artwork

Original software is licensed under [MIT](LICENSE). See the [licensing scope](LICENSING.md) and [third-party notices](THIRD_PARTY_NOTICES.md). Art masters are supplied by this mod's contributors in their own local directory or private repository; asset permissions must be recorded separately. The public source repository stays media-free; Git LFS is not used.

Derived from [STS2-Template](https://github.com/SlayTheCircle/STS2-Template).
