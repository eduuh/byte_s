# Eduuh's Byte Safari

This repository is designed to store my public notes and related source code together.

> Goals

- Solve problems in single files with reusable cross-language test cases.
- Practice in multiple languages to learn new skills.
- Continuously add new solutions and refine old ones.
- Use [Neovim DAP](https://github.com/mfussenegger/nvim-dap) for quick debugging.

## Competitive Programming Tests

> Goals

- Regularly practice DSA problems to build skills.
- Review and optimize solutions for better performance.
- Participate in coding contests on platforms like [LeetCode]
  (<https://leetcode.com>) and [AtCoder](https://atcoder.jp/).

## Growth & Challenges

- Maintain versioned solutions to track progress and improvements.
- Organize solutions by topic (e.g., sorting, graphs, dynamic programming).
- Add documentation to make the repository a comprehensive reference.
- Introduce regular coding challenges to stay consistent.

> Future Enhancements to NVIM

- Automate question downloads and solution submissions
  for platforms like [LeetCode](https://leetcode.com) and [Codeforces](https://codeforces.com).
- Set up templates for competitive programming.
- Add code runners and visualization tools to enhance learning and blogging.

- Automate workflows for downloading, solving, and submitting problems via CLI.
- Develop proficiency in multiple languages for flexibility in problem-solving.

## Flashcards

A post can carry a deck of flashcards in a sidecar file beside it,
`<note>.cards.yaml` (for example `datastructures/array/array.cards.yaml`). The cards show only on the homelab copy of the site
(`NEXT_PUBLIC_CARDS=1`); the public build ignores them. Progress lives in the
reader's browser, so there is no sign-in. The build fails on a malformed card,
a repeated `id`, or a fix-the-bug card in a language this site cannot run.

```yaml
cards:
  - id: front-insert          # unique in the deck; the full id is <site>/<post slug>/<id>
    type: basic
    front: Why does inserting at index 0 cost O(n)?
    back: Every element after it moves one slot along.
```

| `type` | Fields |
|---|---|
| `basic` | `front`, `back` |
| `reversed` | `front`, `back`; reviewed both ways |
| `cloze` | `text` with each gap in `{{double braces}}` |
| `type-answer` | `prompt`, `answer`, `accept` (other right answers), `explain` |
| `predict-output` | `prompt`, `language`, `code`, `output`, `explain` |
| `find-bug` | `prompt`, `language`, `code`, `line` (1-based), `fix`, `explain` |
| `fix-bug` | `prompt`, `language`, `code` (with the bug), `fix`, `functionName`, `params`, `returns`, `tests`; `output`, `anyOrder` |

Every card may also take `tags`. A `fix-bug` card runs the reader's code
against `tests` (`- { args: [...], expected: ... }`); `params` are
`{ name, type }` with `type` one of `int`, `int[]`, `bool`, `string`, and
`returns` may also be `void`. Its `language` must be one of `javascript`, `typescript` (run in the browser), `cpp` or `cSharp` (run on the homelab runner). Plain C works in `find-bug` and `predict-output` cards, not in `fix-bug`.
See `datastructures/array/array.cards.yaml`.

The full schema is `libs/frontend/content-kit/cards.schema.json` in the
monorepo; point the YAML language server at it for completion.

### Related Repositories

1. [nvim Configuration](https://github.com/eduuh/nvim)
2. [dotfiles - Base Configuration](https://github.com/eduuh/dotfiles)
