# dendrite.daemon

The backend for Dendrite. It indexes a folder of markdown notes (a *vault*) and answers
JSON-RPC 2.0 requests over stdio. [dendrite.nvim](https://github.com/KristianJBorgwarth/dendrite.nvim)
is the reference client.

## Install

```sh
curl -fsSL https://raw.githubusercontent.com/KristianJBorgwarth/dendrite.daemon/master/install.sh | sh
```

| OS | Install location |
|---|---|
| Linux (x64, arm64) | `~/.local/bin/dendrite` |
| macOS (x64, arm64) | `/usr/local/bin/dendrite` |

The daemon's native SQLite library (`libe_sqlite3.so`, or `libe_sqlite3.dylib` on macOS) is
installed next to it and must stay in the same folder.

Re-run the command to update. Check the installed version with `dendrite --version`.

### Build from source

Requires the .NET 10 SDK.

```sh
dotnet publish src/Dendrite.Daemon -c Release -r linux-x64 -o out   # or linux-arm64, osx-x64, osx-arm64
./out/dendrite --version
```

Copy both `out/dendrite` and `out/libe_sqlite3.*` to the install folder.

Run the tests:

```sh
dotnet test tests/Dendrite.Test.Unit
dotnet test tests/Dendrite.Test.Integration
```

## Files

| Path | Contents |
|---|---|
| `<vault>/.dendrite/vault.json` | The vault's settings (the manifest). |
| `<vault>/.dendrite/index.db` | The SQLite index. Git-ignored by `<vault>/.dendrite/.gitignore`. |
| `$XDG_DATA_HOME/dendrite/vaults.json` | Known vaults and the active vault. Defaults to `~/.local/share/dendrite/vaults.json`. |
| `$TMPDIR/dendrite.log` | Log file (`/tmp/dendrite.log` on most systems). |

The daemon remembers vaults between runs. On startup it reopens every vault in `vaults.json`.

## Protocol

- The client starts `dendrite` as a child process and stops it on exit.
- One JSON-RPC 2.0 message per line, in both directions, on stdin and stdout.
- `params` is an object, or left out. Method params use camelCase (`templateName`); vault
  config fields use snake_case (`vault_name`).
- Requests without an `id` are notifications and get no response.

```text
--> {"jsonrpc":"2.0","id":1,"method":"completion/slug","params":{"query":"hello"}}
<-- {"jsonrpc":"2.0","id":1,"result":["ideas/hello-world"]}
```

| Error code | Meaning |
|---|---|
| `-32700` | The line is not valid JSON, or has no `method`. |
| `-32601` | Unknown method. |
| `-32602` | Params don't match the method. |
| `-32000` | The request failed. `message` says why. |

## Vault config

Sent as `config` to `vault/init` and `vault/create`, and stored in `.dendrite/vault.json`.

| Field | Default | Description |
|---|---|---|
| `vault_name` | required | Unique name. No `/`, `\` or `..`. |
| `vault_path` | required | Absolute path to the vault folder. |
| `templates_dir` | `/.templates` | Template folder, relative to the vault root. |
| `exclude_index_files` | `[]` | Extra directory names to skip when indexing. |
| `override_default_ignores` | `false` | If `true`, `exclude_index_files` replaces the default ignore list. |
| `daily_notes.dir` | `/daily` | Daily note folder, relative to the vault root. |
| `daily_notes.filename_format` | `%Y-%m-%d.md` | Daily note filename format. Stored for clients. |
| `daily_notes.template_name` | `daily` | Template for daily notes. |

Defaults are filled in by `vault/create` and when a manifest is read. `vault/init` uses the
config as sent.

Indexing reads every `.md` file in the vault. It skips symlinked directories and directories
named `index.md`, `index`, `.templates` or `.dendrite`, plus anything in `exclude_index_files`.

### Picking a vault

Note, completion and diagnostics requests accept an optional `vault` param. The daemon picks
the vault in this order:

1. The vault named by `vault`.
2. The vault that contains `path`, for requests that take a path.
3. The active vault (set by `vault/use`, `vault/create` or `vault/open`).
4. The only vault, if exactly one is known.

Otherwise the request fails.

## Methods

`vault` is optional wherever it appears. Methods marked *null* return `null` on success.

### Vaults

| Method | Params | Result | Description |
|---|---|---|---|
| `vault/init` | `config` | null | Registers a vault and builds its index if the index is empty. |
| `vault/create` | `config` | null | Creates the vault folder with a templates folder (`daily.md`, `scratch.md`), writes the manifest, registers it and makes it active. Refuses a non-empty folder that isn't a vault. |
| `vault/open` | `path` | null | Registers the folder at `path` from its `.dendrite/vault.json` and makes it active. Also repairs a vault that was moved. |
| `vault/list` | — | `VaultInfo[]` | All known vaults. |
| `vault/use` | `vault` | null | Sets the active vault. |
| `vault/remove` | `vault` | null | Forgets a vault. Files on disk are not touched. |
| `vault/rebuild` | `vault` | null | Re-indexes the whole vault. Run it after moving, renaming or deleting notes outside a client, or after syncing. |

### Notes

| Method | Params | Result | Description |
|---|---|---|---|
| `note/create` | `title`, `templateName`, `directory`, `vault` | `string` | Creates a note from a template and returns its absolute path. `directory` is relative to the vault root; `templateName: ""` uses the built-in template. If the note already exists, returns its path without overwriting it. |
| `note/save` | `path`, `vault` | null | Re-indexes the note at `path`. Call it after every save. |
| `note/delete` | `path`, `vault` | null | Removes the note from the index. The file is not deleted. |
| `note/goto` | `link`, `vault` | `{ target, type }` or `null` | Resolves a link. `type` is `note` (target is a file path) or `url`. Returns `null` if the note doesn't exist. |
| `note/backlinks` | `path`, `vault` | `Backlink[]` | Notes that link to the note at `path`. |
| `note/search_by_tag` | `tag`, `vault` | `Note[]` | Notes with a tag containing `tag`. |
| `note/search_by_cf` | `key`, `value`, `vault` | `Note[]` | Notes whose custom front matter `key` has a value containing `value`. |

### Completion and diagnostics

| Method | Params | Result | Description |
|---|---|---|---|
| `completion/slug` | `query`, `vault` | `string[]` | Slugs of notes whose title, path or slug contains `query`, newest first. |
| `completion/tag` | `query`, `vault` | `string[]` | Tags containing `query`. An empty query returns all tags. |
| `diagnostics/links` | `path`, `vault` | `LinkDiagnostic[]` | Links in the note at `path` that point to a missing note. |

### Result types

| Type | Fields |
|---|---|
| `VaultInfo` | `name`, `path`, `noteCount`, `active`, `missing` (the folder doesn't exist) |
| `Note` | `id`, `path`, `title`, `slug` |
| `Backlink` | `id`, `title`, `slug`, `path` (the linking note), `raw`, `line`, `col` |
| `LinkDiagnostic` | `noteId`, `notePath`, `line`, `col`, `raw`, `target`, `message` |

`line` and `col` are 1-based. `col` counts UTF-8 bytes.

## Note format

A note is a `.md` file in the vault.

- **Slug:** the note's path relative to the vault, without `.md`. `ideas/hello-world.md` has
  the slug `ideas/hello-world`. Links use the slug.
- **Filename:** `note/create` makes the filename from the title: lowercase `a-z` and `0-9` are
  kept and everything else becomes `-`. `Hello World` becomes `hello-world.md`.
- **Title:** `title` from the front matter, or the filename if there is none.

### Front matter

```yaml
---
title: Hello World
tags: [ideas, rust]
status: draft
authors: [ann, bob]
---
```

| Key | Use |
|---|---|
| `title` | Note title. |
| `tags` | A list, or a single string. Used by tag search and completion. |
| `created`, `updated`, `date` | Allowed, not indexed. |
| Any other key | Custom front matter, searchable with `note/search_by_cf`. Values are stored as strings; a list stores one value per item. |

### Links

| Syntax | Kind |
|---|---|
| `[[slug]]` | Link to a note. |
| `[[slug\|text]]` | Link to a note with display text. |
| `[text](https://…)` | URL. Only resolved by `note/goto`; not indexed. |

## Templates

Templates are `.md` files in the templates folder. The template name is the filename without
`.md`.

| Placeholder | Replaced with |
|---|---|
| `{{title}}` | The note title. |
| `{{date}}` | Today's date, `YYYY-MM-DD`. |
| `{{slug}}` | The note's slug. |
| `{{file}}` | The filename, e.g. `hello-world.md`. |

Example template, `.templates/log.md`:

```text
---
title: {{title}}
date: {{date}}
tags: [log]
---

# {{title}}
```

The built-in template (`templateName: ""`) contains only `title` and `date`.
