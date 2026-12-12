# Aspid.MVVM

## Codex review before merge

When managing a PR, use this loop for every change, including docs and bot updates.
It supersedes Claude verdicts, path exemptions and merge defaults in `asp-pr` and local PR notes.
If you are only reviewing a diff, do not start another review.

1. Record the PR head SHA. Find the Codex Review Summary posted by `chatgpt-codex-connector[bot]`.
   If no review is running or complete for that SHA, request one with `@codex review`.
   Watch for the result without sending duplicate requests.
2. Check the review, inline threads and PR comments. Verify each finding, fix valid issues in scope,
   run relevant checks and push the fixes. Explain rejected findings and resolve only addressed threads.
   Escalate disputed or out-of-scope changes to the user.
3. After any head change, including a rebase, repeat from step 1. Match the Code Review row to the current head SHA.
   Require a completed review with no outstanding findings. Check the actual threads as well as the summary.
   Silence, a pending reaction, an old thumbs-up or a quota error never counts as success.
   If review is unavailable or ambiguous, report the blocker and leave the PR open.
4. Merge only with user authorization, a clean Codex result, resolved discussions and passing required checks.
   Recheck the head and use `gh pr merge --match-head-commit <reviewed-sha>` with the repository's merge method.
   Do not queue auto-merge or bypass these checks.
