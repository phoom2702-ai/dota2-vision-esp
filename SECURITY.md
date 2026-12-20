# Security Policy

dota2-vision-esp is a hobbyist memory-reading overlay. It reads process
memory of `dota2.exe` but does **not** write memory, does **not** inject
DLLs, and does **not** bypass VAC. That said, using it in matchmaking can
get your account banned — that's your responsibility, not ours.

## Reporting a vulnerability

If you find something that could let a *remote* attacker compromise a user
running the tool (e.g. a malicious plugin manifest that escapes the loader),
open a private security advisory on GitHub. Please don't file a public issue
for exploitable bugs.

## Out of scope

- "Will this get me VAC banned?" — yes, probably. Not a security issue.
- Requests to add memory-write / DLL-injection / VAC-bypass features.
- Reports about the offsets file being wrong after a patch — use the normal
  issue tracker for that.

## Supported versions

Only the latest `main` build is supported. There are no backports.