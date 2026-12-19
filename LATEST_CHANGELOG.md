## v1.6.2 (patch)

Changes since v1.6.1:

- Allow the producer's one in-flight submission in the pump-bound test [patch] (Claude)
- Defer a failure raised inside a BeginInvokeFailed report to the next pump [patch] (Claude)
- Add Invoke(Func\<Task\>, CancellationToken) and Invoke\<T\>(Func\<Task\<T\>\>, CancellationToken) [patch] (Claude)
- [patch] Bound each DoInvokes pump by one submission number, not two queue counts (Claude)

