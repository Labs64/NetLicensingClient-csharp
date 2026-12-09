---
name: prose-rules
description: Use when writing or reviewing prose of the NetLicensing C# client - README, XML doc comments, commit messages, PR descriptions and GitHub release notes.
---

# Prose rules: NetLicensing C# client

These add to the general writing standard (for example the humanizer skill); they win where they differ.

- Clear, plain and short: no fluff, no marketing, no emoji. Say what the code does and what the reader does next.
- Every claim matches the code and the live API. A doc comment that names an error id, a default or a status
  must have been checked against a response or the spec.
- README: one example per task, compiled before it is published (the C# blocks must build against the library).
  Link only wiki pages that answer 200; check them.
- Release notes go into the GitHub release of the version, not a CHANGELOG file. Sections: "New", "Fixed",
  "Behaviour change". Under "Behaviour change", say what callers must do.
- Commit subjects: imperative, under about 70 characters, no ticket prefix (the project has no ticket system).
  The body says what changes for a caller and why.
- XML doc comments: one sentence for the summary; say what is thrown and when. Async methods may say
  "Asynchronous version of <c>name</c>." and nothing more.
