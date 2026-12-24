// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Invoker.Test;

using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Runs the shipped demo, which is the runnable example of how to use the library, so a demo that
/// deadlocks fails the build instead of hanging whoever runs it (#69).
/// </summary>
[TestClass]
public class DemoTests
{
	private static readonly TimeSpan DemoTimeout = TimeSpan.FromSeconds(30);

	[TestMethod]
	public void DemoRunsToCompletion()
	{
		Type demo = Type.GetType("ktsu.Invoker.Demo.Demo, ktsu.Invoker.Demo", throwOnError: true)!;
		MethodInfo main = demo.GetMethod("Main", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)!;
		Assert.IsNotNull(main, "The demo has no Main method.");

		Exception? failure = null;
		object? returned = null;

		// A dedicated thread with no SynchronizationContext, as a console app's Main has, so the demo
		// runs the way `dotnet run` runs it. Background, so a deadlocked demo can't keep the test host alive.
		Thread thread = new(() =>
		{
			try
			{
				returned = main.Invoke(null, null);
			}
			catch (TargetInvocationException ex)
			{
				// What the demo itself throws arrives wrapped; report it as the test's failure.
				failure = ex.InnerException ?? ex;
			}
		})
		{
			IsBackground = true,
			Name = "Demo owner thread",
		};

		Stopwatch elapsed = Stopwatch.StartNew();
		thread.Start();
		bool finished = thread.Join(DemoTimeout);

		Assert.IsTrue(finished, $"The demo did not finish within {DemoTimeout.TotalSeconds} s: it deadlocked.");
		Assert.IsNull(failure, $"The demo threw: {failure}");

		// An async Main returns its task once it first yields, so wait for the rest of it within the same budget.
		if (returned is Task task)
		{
			TimeSpan remaining = DemoTimeout - elapsed.Elapsed;
			Assert.IsTrue(task.Wait(remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero), $"The demo did not finish within {DemoTimeout.TotalSeconds} s: it deadlocked.");
		}
	}
}
