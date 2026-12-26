# Work notes for task 027

- Repository review state: `repo-review/state.md`

## Session

- Inventory unit: claude-opus-5-6 / ef577d8b-f2f1-4afd-acc0-5f723b81508b (2026-12-23)
- Boundary `library` unit: claude-opus-5-6 / dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae (2026-12-23)
- Boundary `icon-sync` unit: claude-opus-5-6 / 7c1eae79-b011-4aea-becf-a53183e3e7b9 (2026-12-23)
- Boundary `pipeline` unit: claude-opus-5-6 / ca720561-ada8-41a2-9c9d-37b4be71799d (2026-12-23)
- Boundary `generator` unit: claude-opus-5-6 / 7aa09d63-fb0a-4d3b-9d63-47c71a64421b (2026-12-23)
- Boundary `repo-config-docs` unit: claude-opus-5-6 / a3c1348c-4760-41d8-a23a-fb79033e31a1 (2026-12-23)
- Synthesis unit: claude-opus-5-6 / 41959661-1ec0-4b85-b34d-78caccf016ee (2026-12-23)
- Challenge round 1: grok-4.7 / r1-027 (2026-12-23)
- Challenge round 2 parked: grok-4.7 / park-r2-027 (2026-12-23); harness passed no session uuid; same model revised the four round-2 claims in round 1, so this session recorded independence unavailable and did not verdict them
- Disposition unit: claude-opus-5-6 / 3472dcb3-5a37-403d-9026-639e1379ef6b (2026-12-26)
- Recommendations unit: claude-opus-5-6 / e5386f8c-18fe-478b-8bfe-c9954814121e (2026-12-26)

## Owner questions

### Owner question

| Should the monthly sync fail every month while `HEROICONS_SYNC_TOKEN` is missing, instead of only warning? This reverses a choice in task 009, and it would also make an expired or deleted token visible before a heroicons release needs it. | T11 | Keep the warning. T1 goes ahead either way, and T11 is not done. |

Answer: The sync fails when its token is missing. This replaces the choice in task 009. (Steven, 2026-12-26)

### Owner question

| Do you want to release `2.2.0.1` as stable before the next heroicons release, or keep the beta line open? Today the newest stable package is 2.2.0 for .NET 10, and the next sync would produce the first stable package that supports only `net11.0`. | T4, T8, T9 | Keep the beta. T4 adds `--prerelease` to the install command, and T9 adds a warning to the sync pull request. If you choose stable, do T8 first, because it changes the public API. |

Answer: The beta line stays open. No stable release now. (Steven, 2026-12-26)

### Owner question

| May `releases.md` be deleted, with GitHub releases as the only record? It stops at beta.1, and three later versions were published without a section. | T4, T5, T10 | Delete it. If it stays, every version bump has to write a section, and the code that edits it needs tests. |

Answer: `releases.md` is deleted. GitHub releases are the record. (Steven, 2026-12-26)

### Owner question

| Is there a reason why `tools/transform` is a separate project? No record gives one. | T6 | No reason; move it into the dev CLI. If there is one, keep the project, write the reason in a Design region, and still remove Scriban, the template file, and the path search. |

Answer: The transform moves into the dev CLI. (Steven, 2026-12-26)

### Owner question

| Are hand edits to the 1288 generated icon files ever allowed? Every sync deletes them without a message. | T6 | No. T6 writes that rule down. |

Answer: The generated icon files are never edited by hand. (Steven, 2026-12-26)

### Owner question

| Is `assets/logo.svg` the only editable original of the logo? No file outside `kanban/` uses it. | T4 | Keep the file. |

Answer: `assets/logo.svg` stays. (Steven, 2026-12-26)

## Blocked

waiting on Steven: decisions recorded, ready to close
