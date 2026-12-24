// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Invoker.Test;

using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// A pump nested inside queued work, or a <see cref="Invoker.Shutdown"/> made from it, changes the queues
/// while the outer pump is part-way through them (#126).
/// </summary>
[TestClass]
public class NestedPumpTests
{
	private static readonly TimeSpan Bound = TimeSpan.FromSeconds(5);

	private static void FromAnotherThread(Action action)
	{
		Thread thread = new(() => action());
		thread.Start();
		thread.Join();
	}

	[TestMethod]
	public void ANestedPumpInATaskRunsEachActionOnceAndKeepsTheNextOne()
	{
		Invoker invoker = new();
		List<string> log = [];

		Task t1 = Task.Run(() => invoker.Invoke(() =>
		{
			log.Add("T1");
			invoker.DoInvokes();
			FromAnotherThread(() => invoker.TryBeginInvoke(() => log.Add("A3")));
		}));
		Assert.IsTrue(SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, Bound), "T1 should queue.");
		FromAnotherThread(() => invoker.TryBeginInvoke(() => log.Add("A2")));

		invoker.DoInvokes();
		invoker.DoInvokes();

		Assert.IsTrue(t1.Wait(Bound), "T1's caller should return.");
		Assert.AreEqual("T1, A2, A3", string.Join(", ", log));
	}

	[TestMethod]
	public void ANestedPumpInAnActionLeavesEveryInvokeCallerReturning()
	{
		Invoker invoker = new();
		List<string> log = [];
		Task? t3 = null;
		Task? t2 = null;

		FromAnotherThread(() => invoker.TryBeginInvoke(() =>
		{
			log.Add("A1");
			invoker.DoInvokes();
			t3 = Task.Run(() => invoker.Invoke(() => log.Add("T3")));
			Assert.IsTrue(SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, Bound), "T3 should queue.");
		}));
		t2 = Task.Run(() => invoker.Invoke(() => log.Add("T2")));
		Assert.IsTrue(SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, Bound), "T2 should queue.");

		invoker.DoInvokes();
		invoker.DoInvokes();

		Assert.IsTrue(t2.Wait(Bound), "T2's caller should return.");
		Assert.IsNotNull(t3);
		Assert.IsTrue(t3.Wait(Bound), "T3's caller should return, not have its item dropped.");
		Assert.AreEqual("A1, T2, T3", string.Join(", ", log));
	}

	[TestMethod]
	public void AnActionQueuedBehindAShutdownNeverRuns()
	{
		Invoker invoker = new();
		List<string> log = [];

		Task t1 = Task.Run(() => invoker.Invoke(() =>
		{
			log.Add("T1 calls Shutdown");
			invoker.Shutdown();
		}));
		Assert.IsTrue(SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, Bound), "T1 should queue.");
		FromAnotherThread(() => invoker.TryBeginInvoke(() => log.Add("A2 ran after Shutdown")));

		invoker.DoInvokes();

		Assert.IsTrue(t1.Wait(Bound), "T1's caller should return.");
		Assert.AreEqual("T1 calls Shutdown", string.Join(", ", log));
	}
}
