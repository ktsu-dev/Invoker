// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Invoker.Test;

using System;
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

		// A dedicated thread with no SynchronizationContext, as a console app's Main has, so the demo
		// runs the way `dotnet run` runs it. Background, so a deadlocked demo can't keep the test host alive.
		Thread thread = new(() =>
		{
			try
			{
				object? returned = main.Invoke(null, null);
				if (returned is Task task)
				{
					task.GetAwaiter().GetResult();
				}
			}
			catch (TargetInvocationException ex)
			{
				failure = ex.InnerException ?? ex;
			}
#pragma warning disable CA1031 // Report whatever the demo throws as the test's failure
			catch (Exception ex)
#pragma warning restore CA1031
			{
				failure = ex;
			}
		})
		{
			IsBackground = true,
			Name = "Demo owner thread",
		};

		thread.Start();
		bool finished = thread.Join(DemoTimeout);

		Assert.IsTrue(finished, $"The demo did not finish within {DemoTimeout.TotalSeconds} s: it deadlocked.");
		Assert.IsNull(failure, $"The demo threw: {failure}");
	}
}
