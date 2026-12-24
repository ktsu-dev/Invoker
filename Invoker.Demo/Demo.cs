// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Invoker.Demo;

internal sealed class Demo
{
	// Main is synchronous on purpose. After an await, a console app's code resumes on a thread-pool
	// thread, and an Invoke from there blocks until the owner thread pumps DoInvokes() again. Every
	// call below that has to run on the owner thread stays on the thread that created the invoker (#69).
	internal static void Main()
	{
		ContextDependent contextDependent = new();

		// Invoking from the owning thread will execute the delegate immediately, bypassing the queue
		contextDependent.Invoker.Invoke(ContextDependent.DoWork);

		// Invoking from a different thread will queue the delegate to be executed by the owning thread
		Task queuedTask = Task.Run(() => contextDependent.Invoker.Invoke(ContextDependent.DoWork));

		// Call DoInvokes() on the owning thread to consume and execute queued tasks. The other thread may
		// not have queued its delegate yet, so keep pumping until its Invoke has returned.
		while (!queuedTask.IsCompleted)
		{
			contextDependent.Invoker.DoInvokes();
			Thread.Yield();
		}

		queuedTask.GetAwaiter().GetResult();

		try
		{
			// Attempting to consume queued tasks from a different thread will throw an InvalidOperationException.
			// Wait for it without awaiting, so the rest of Main stays on the owning thread.
			Task.Run(contextDependent.Invoker.DoInvokes).GetAwaiter().GetResult();
		}
		catch (InvalidOperationException) { }

		// Invoking a delegate with a return value
		int result = contextDependent.Invoker.Invoke(ContextDependent.DoWorkAndReturn);
		Console.WriteLine($"Invoke returned {result}");

		// Async overloads are also available. Called from the owning thread, they run the delegate at once
		// and return a completed task.
		Task asyncTask = contextDependent.Invoker.InvokeAsync(ContextDependent.DoWork);
		asyncTask.GetAwaiter().GetResult();
		result = contextDependent.Invoker.InvokeAsync(ContextDependent.DoWorkAndReturn).GetAwaiter().GetResult();
		Console.WriteLine($"InvokeAsync returned {result}");
	}
}

internal sealed class ContextDependent
{
	internal Invoker Invoker { get; } = new();

	internal static void DoWork() => Console.WriteLine("Hello, world!");

	internal static int DoWorkAndReturn() => 42;
}
