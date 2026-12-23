# Git notes

## Task 15 — Basic git
### Commands
git init, git branch -M main, git checkout -b feature/git-basics, git merge feature/git-basics
### What I learned
Конфликт в README.md разрешается вручную, затем коммитится.

## Task 35 — Branches & PR
### PR link
https://github.com/tuptil/i-have-no-idea-what-im-doing/pull/1
### Rebase result
432f040 feat: part 1
9e97619 feat: implement task 35 (#1)
84df3a0 chore: add gitignore and editorconfig
# Git notes

## Task 46 — git stash
### git stash list
(stash list пуст, изменения применены через stash pop)

## Task 47 — git rebase -i
### git log --oneline (feature/squash-demo)
a634046 feat: squash part 4
94fe735 feat: squash part 3
d8914c6 feat: squash part 2
363c594 feat: squash part 1
b44e16b feat: level 3 tasks 36-50

## Task 48 — tags
### git tag
v1.0.0          Release v1.0.0
### git show v1.0.0
tag v1.0.0
Tagger: tuptil <matvey.fomin.00@list.ru>
Date:   Thu Dec 24 01:19:44 2026 +0300

Release v1.0.0

commit b44e16b22592410312b35fbb6c4e5443796a3c29
Author: tuptil <matvey.fomin.00@list.ru>
Date:   Thu Dec 24 01:14:06 2026 +0300

    feat: level 3 tasks 36-50

## Task 49 — reflog
### git reflog
483f913 HEAD@{0}: checkout: moving from feature/bisect-demo to main
dce3ecc HEAD@{1}: checkout: moving from 20bde738d9b6347701a4a5e075c54b12bb02c953 to feature/bisect-demo
20bde73 HEAD@{2}: checkout: moving from 9e3cb559613becf9ff2d81a4136652a20911be00 to 20bde738d9b6347701a4a5e075c54b12bb02c953
9e3cb55 HEAD@{3}: checkout: moving from f6f9e318bd184f84e478cd97c7e2a3fd7820e306 to 9e3cb559613becf9ff2d81a4136652a20911be00
f6f9e31 HEAD@{4}: checkout: moving from 2427c37050098625880471cb9b89853991202073 to f6f9e318bd184f84e478cd97c7e2a3fd7820e306
2427c37 HEAD@{5}: checkout: moving from feature/bisect-demo to 2427c37050098625880471cb9b89853991202073
dce3ecc HEAD@{6}: checkout: moving from feature/bisect-demo to feature/bisect-demo
dce3ecc HEAD@{7}: checkout: moving from 9e3cb559613becf9ff2d81a4136652a20911be00 to feature/bisect-demo
9e3cb55 HEAD@{8}: checkout: moving from 2427c37050098625880471cb9b89853991202073 to 9e3cb559613becf9ff2d81a4136652a20911be00
2427c37 HEAD@{9}: checkout: moving from 20bde738d9b6347701a4a5e075c54b12bb02c953 to 2427c37050098625880471cb9b89853991202073
### git log --oneline
483f913 test: commit for reflog
b44e16b feat: level 3 tasks 36-50
3cd7542 feat: level 2 tasks 16-35
ffb6d75 feat: level 1 tasks 01-15
7702319 docs: update README

## Task 50 — bisect
status: waiting for both 'good' and 'bad' commits
status: waiting for 'good' commit(s), 'bad' commit known
Bisecting: 7 revisions left to test after this (roughly 3 steps)
[2427c37050098625880471cb9b89853991202073] feat: bisect commit 3
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[f6f9e318bd184f84e478cd97c7e2a3fd7820e306] feat: bisect commit 7
Bisecting: 1 revision left to test after this (roughly 1 step)
[9e3cb559613becf9ff2d81a4136652a20911be00] feat: bisect commit 5
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[20bde738d9b6347701a4a5e075c54b12bb02c953] feat: bisect commit 6 (BUG introduced)
20bde738d9b6347701a4a5e075c54b12bb02c953 is the first 'bad' commit
commit 20bde738d9b6347701a4a5e075c54b12bb02c953
Author: tuptil <matvey.fomin.00@list.ru>
Date:   Thu Dec 24 01:19:47 2026 +0300

    feat: bisect commit 6 (BUG introduced)

 BisectDemo.cs | 3 ++-
 1 file changed, 2 insertions(+), 1 deletion(-)
20bde738d9b6347701a4a5e075c54b12bb02c953 is the first 'bad' commit
commit 20bde738d9b6347701a4a5e075c54b12bb02c953
Author: tuptil <matvey.fomin.00@list.ru>
Date:   Thu Dec 24 01:19:47 2026 +0300

    feat: bisect commit 6 (BUG introduced)

 BisectDemo.cs | 3 ++-
 1 file changed, 2 insertions(+), 1 deletion(-)
commit 20bde738d9b6347701a4a5e075c54b12bb02c953
Author: tuptil <matvey.fomin.00@list.ru>
Date:   Thu Dec 24 01:19:47 2026 +0300

    feat: bisect commit 6 (BUG introduced)

 BisectDemo.cs | 3 ++-
 1 file changed, 2 insertions(+), 1 deletion(-)
git : Previous HEAD position was 20bde73 feat: bisect commit 6 (BUG introduced)
At line:21 char:16
+ $bisectLog += (git bisect reset 2>&1 | Out-String).Trim()
+                ~~~~~~~~~~~~~~~~~~~~~
    + CategoryInfo          : NotSpecified: (Previous HEAD p...BUG introduced):String) [], RemoteException
    + FullyQualifiedErrorId : NativeCommandError
 
Switched to branch 'feature/bisect-demo'

