---
paths:
  - "Build/**"
  - "tools/**/*.fs"
---

# Build pipeline

Add repository commands to `Build/Program.fs` using the Ranvier.Build command and stage builders.
Use the recipes for shared restore and build steps. Keep compiler and source analysis in the
corresponding project under `tools/`, and invoke that project from a typed stage.

Bind arguments with `Arg` and options with `Opt`. Use `when'` to skip a planned stage at run time.
Keep argument boundaries when forwarding values to external commands.

Inspect a command with `./build.sh <command> --explain` and run the full gate with
`./build.sh ci`. Preserve the generated-bindings formatting exclusions and traced package checks.
