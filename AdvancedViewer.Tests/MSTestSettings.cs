// Assembly-wide MSTest settings. The tests share no state, so they run in parallel.

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
