// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Invoker.Test;

using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TryBeginInvokeTests
{
	public TestContext TestContext { get; set; } = null!;

	[TestMethod]
	public void TryBeginInvokeNullShouldThrowArgumentNullException()
	{
		Invoker invoker = new();
		Assert.ThrowsExactly<ArgumentNullException>(() => invoker.TryBeginInvoke(null!));
	}

	[TestMethod]
	public void TryBeginInvokeSameThreadShouldInvokeImmediately()
	{
		Invoker invoker = new();
		bool invoked = false;
		bool result = invoker.TryBeginInvoke(() => invoked = true);
		Assert.IsTrue(result, "Should report success when invoked on the owner thread.");
		Assert.IsTrue(invoked, "Action should be invoked immediately on the owner thread.");
	}

	[TestMethod]
	[DataRow((1 << 30) + 1)]
	[DataRow(int.MaxValue)]
	public void CapacityAboveTheMaximumShouldThrowArgumentOutOfRangeException(int capacity)
	{
		// Rounding these up to a power of two overflows an int, which surfaced as an
		// OverflowException from the array allocation instead of the documented argument exception.
		ArgumentOutOfRangeException exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Invoker(capacity));
		Assert.AreEqual(capacity, exception.ActualValue);
	}

	[TestMethod]
	public void TryBeginInvokeOtherThreadShouldQueueUntilDoInvokes()
	{
		Invoker invoker = new();
		bool invoked = false;

		Thread thread = new(() => invoker.TryBeginInvoke(() => invoked = true));
		thread.Start();
		thread.Join();

		Assert.IsFalse(invoked, "Action should not run before DoInvokes is pumped.");
		invoker.DoInvokes();
		Assert.IsTrue(invoked, "Action should run when DoInvokes is pumped on the owner thread.");
	}

	[TestMethod]
	public void TryBeginInvokePreservesFifoOrder()
	{
		Invoker invoker = new();
		List<int> order = [];

		Thread thread = new(() =>
		{
			for (int i = 0; i < 50; i++)
			{
				int captured = i;
				invoker.TryBeginInvoke(() => order.Add(captured));
			}
		});
		thread.Start();
		thread.Join();

		invoker.DoInvokes();

		Assert.HasCount(50, order);
		for (int i = 0; i < 50; i++)
		{
			Assert.AreEqual(i, order[i], "Actions should execute in the order they were queued.");
		}
	}

	[TestMethod]
	public void TryBeginInvokeReturnsFalseWhenQueueFull()
	{
		// Small capacity (rounded up to a power of two) so we can fill it from a non-owner thread.
		Invoker invoker = new(2);
		bool sawFull = false;
		int accepted = 0;

		Thread thread = new(() =>
		{
			for (int i = 0; i < 100; i++)
			{
				if (invoker.TryBeginInvoke(() => { }))
				{
					accepted++;
				}
				else
				{
					sawFull = true;
				}
			}
		});
		thread.Start();
		thread.Join();

		Assert.IsTrue(sawFull, "Queue should report full once capacity is exceeded without pumping.");
		Assert.IsTrue(accepted > 0, "Some actions should have been accepted before the queue filled.");
	}

	[TestMethod]
	public void TryBeginInvokeConcurrentProducersDeliverAllActions()
	{
		const int producers = 4;
		const int perProducer = 10_000;
		const int total = producers * perProducer;

		Invoker invoker = new(total);
		int executed = 0;

		Thread[] threads = new Thread[producers];
		for (int p = 0; p < producers; p++)
		{
			threads[p] = new Thread(() =>
			{
				for (int i = 0; i < perProducer; i++)
				{
					while (!invoker.TryBeginInvoke(() => Interlocked.Increment(ref executed)))
					{
						Thread.SpinWait(1);
					}
				}
			});
		}

		foreach (Thread thread in threads)
		{
			thread.Start();
		}

		foreach (Thread thread in threads)
		{
			thread.Join();
		}

		invoker.DoInvokes();

		Assert.AreEqual(total, executed, "Every queued action from every producer must run exactly once.");
	}

	[TestMethod]
	public void ThrowingActionDoesNotStarveQueuedInvoke()
	{
		Invoker invoker = new();
		List<Exception> failures = [];
		invoker.BeginInvokeFailed += (_, e) => failures.Add(e.Exception);

		Thread producer = new(() => invoker.TryBeginInvoke(() => throw new InvalidOperationException("fire-and-forget failed")));
		producer.Start();
		producer.Join();

		bool invokeRan = false;
		Task worker = Task.Run(() => invoker.Invoke(() => invokeRan = true));
		SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, TimeSpan.FromSeconds(5));

		invoker.DoInvokes();

		Assert.IsTrue(invokeRan, "The queued Invoke should run in the same pump as the throwing action.");
		Assert.IsTrue(worker.Wait(TimeSpan.FromSeconds(5), TestContext.CancellationToken), "The thread blocked in Invoke should be released.");
		Assert.HasCount(1, failures);
		Assert.AreEqual("fire-and-forget failed", failures[0].Message);
	}

	[TestMethod]
	public void ThrowingActionDoesNotSkipLaterQueuedActions()
	{
		Invoker invoker = new();
		invoker.BeginInvokeFailed += (_, _) => { };
		bool laterRan = false;

		Thread producer = new(() =>
		{
			invoker.TryBeginInvoke(() => throw new InvalidOperationException("first"));
			invoker.TryBeginInvoke(() => laterRan = true);
		});
		producer.Start();
		producer.Join();

		invoker.DoInvokes();

		Assert.IsTrue(laterRan, "Actions queued after a throwing one should still run in the same pump.");
	}

	[TestMethod]
	public void ThrowingActionWithoutHandlerThrowsAggregateAfterDraining()
	{
		Invoker invoker = new();

		Thread producer = new(() =>
		{
			invoker.TryBeginInvoke(() => throw new InvalidOperationException("first"));
			invoker.TryBeginInvoke(() => throw new ArgumentException("second"));
		});
		producer.Start();
		producer.Join();

		bool invokeRan = false;
		Task worker = Task.Run(() => invoker.Invoke(() => invokeRan = true));
		SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, TimeSpan.FromSeconds(5));

		AggregateException aggregate = Assert.ThrowsExactly<AggregateException>(invoker.DoInvokes);

		Assert.HasCount(2, aggregate.InnerExceptions);
		Assert.IsInstanceOfType<InvalidOperationException>(aggregate.InnerExceptions[0]);
		Assert.IsInstanceOfType<ArgumentException>(aggregate.InnerExceptions[1]);
		Assert.IsTrue(invokeRan, "Both queues should be drained before the aggregate is thrown.");
		Assert.IsTrue(worker.Wait(TimeSpan.FromSeconds(5), TestContext.CancellationToken), "The thread blocked in Invoke should be released.");
	}

	[TestMethod]
	public void ThrowingHandlerStillReceivesEveryLaterFailure()
	{
		Invoker invoker = new();
		List<string> seen = [];
		invoker.BeginInvokeFailed += (_, e) =>
		{
			seen.Add(e.Exception.Message);
			if (seen.Count == 1)
			{
				throw new InvalidOperationException("handler threw");
			}
		};

		Thread producer = new(() =>
		{
			for (int i = 0; i < 3; i++)
			{
				string message = $"fail {i}";
				invoker.TryBeginInvoke(() => throw new ArgumentException(message));
			}
		});
		producer.Start();
		producer.Join();

		AggregateException aggregate = Assert.ThrowsExactly<AggregateException>(invoker.DoInvokes);

		Assert.AreEqual("fail 0, fail 1, fail 2", string.Join(", ", seen), "Every failure should reach the handler, even after it threw.");
		Assert.HasCount(2, aggregate.InnerExceptions);
		Assert.AreEqual("handler threw", aggregate.InnerExceptions[0].Message);
		Assert.AreEqual("fail 0", aggregate.InnerExceptions[1].Message, "The failure the handler threw on should be surfaced with it.");

		invoker.DoInvokes();
		Assert.HasCount(3, seen, "A later pump has nothing left over to report.");
	}

	[TestMethod]
	public void LaterSubscribersStillReceiveTheFailureAnEarlierSubscriberThrewOn()
	{
		Invoker invoker = new();
		List<string> seenByLogger = [];
		invoker.BeginInvokeFailed += (_, e) =>
		{
			if (e.Exception.Message == "first")
			{
				throw new InvalidOperationException("strict handler rejects " + e.Exception.Message);
			}
		};
		invoker.BeginInvokeFailed += (_, e) => seenByLogger.Add(e.Exception.Message);

		Thread producer = new(() =>
		{
			invoker.TryBeginInvoke(() => throw new ArgumentException("first"));
			invoker.TryBeginInvoke(() => throw new ArgumentException("second"));
		});
		producer.Start();
		producer.Join();

		AggregateException aggregate = Assert.ThrowsExactly<AggregateException>(invoker.DoInvokes);

		Assert.AreEqual("first, second", string.Join(", ", seenByLogger), "A subscriber after one that threw should still receive that failure.");
		Assert.HasCount(2, aggregate.InnerExceptions);
		Assert.AreEqual("strict handler rejects first", aggregate.InnerExceptions[0].Message);
		Assert.AreEqual("first", aggregate.InnerExceptions[1].Message, "The failure the handler threw on should be surfaced with it.");
	}

	[TestMethod]
	public void EverySubscriberThatThrowsIsSurfacedWithTheFailureItWasHandling()
	{
		Invoker invoker = new();
		int lastRan = 0;
		invoker.BeginInvokeFailed += (_, _) => throw new InvalidOperationException("a");
		invoker.BeginInvokeFailed += (_, _) => throw new InvalidOperationException("b");
		invoker.BeginInvokeFailed += (_, _) => lastRan++;

		Thread producer = new(() => invoker.TryBeginInvoke(() => throw new ArgumentException("only")));
		producer.Start();
		producer.Join();

		AggregateException aggregate = Assert.ThrowsExactly<AggregateException>(invoker.DoInvokes);

		Assert.AreEqual(1, lastRan, "The last subscriber should receive the failure once.");
		Assert.AreEqual("a, only, b, only", string.Join(", ", aggregate.InnerExceptions.Select(e => e.Message)));
	}

	[TestMethod]
	public void InvokeAsyncThenTryBeginInvokeFromOneThreadRunInSubmissionOrder()
	{
		Invoker invoker = new();
		List<string> order = [];
		Task? first = null;

		Thread producer = new(() =>
		{
			first = invoker.InvokeAsync(() => order.Add("A"));
			invoker.TryBeginInvoke(() => order.Add("B"));
		});
		producer.Start();
		producer.Join();

		invoker.DoInvokes();

		Assert.IsTrue(first!.Wait(TimeSpan.FromSeconds(5), TestContext.CancellationToken), "The InvokeAsync task should complete.");
		Assert.AreEqual("A B", string.Join(' ', order), "Work from one thread should run in the order it was submitted, across both APIs.");
	}

	[TestMethod]
	public void InterleavedSubmissionsFromOneThreadRunInSubmissionOrder()
	{
		Invoker invoker = new();
		List<string> order = [];
		List<Task> tasks = [];

		Thread producer = new(() =>
		{
			invoker.TryBeginInvoke(() => order.Add("B1"));
			tasks.Add(invoker.InvokeAsync(() => order.Add("A1")));
			tasks.Add(invoker.InvokeAsync(() => order.Add("A2")));
			invoker.TryBeginInvoke(() => order.Add("B2"));
			invoker.TryBeginInvoke(() => order.Add("B3"));
			tasks.Add(invoker.InvokeAsync(() => order.Add("A3")));
		});
		producer.Start();
		producer.Join();

		invoker.DoInvokes();

		Assert.IsTrue(Task.WaitAll([.. tasks], TimeSpan.FromSeconds(5)), "Every InvokeAsync task should complete.");
		Assert.AreEqual("B1 A1 A2 B2 B3 A3", string.Join(' ', order));
	}

	[TestMethod]
	public void TryBeginInvokeThenInvokeAsyncFromOneThreadRunInSubmissionOrderWhileOwnerPumps()
	{
		// Each pair is submitted B first, A second, while the owner pumps concurrently. A pump that
		// bounded each queue by its own count, read one after the other, could miss B in the first
		// count and take A in the second, running A a whole pump before B (#83).
		const int pairs = 50_000;
		Invoker invoker = new(pairs * 2);
		int[] actionRanAt = new int[pairs];
		int[] taskRanAt = new int[pairs];
		int ran = 0;
		Task[] tasks = new Task[pairs];
		bool producerDone = false;

		Thread producer = new(() =>
		{
			for (int i = 0; i < pairs; i++)
			{
				int captured = i;
				Assert.IsTrue(invoker.TryBeginInvoke(() => actionRanAt[captured] = ++ran), "The queue is sized to hold every action.");
				tasks[i] = invoker.InvokeAsync(() => taskRanAt[captured] = ++ran);
			}

			Volatile.Write(ref producerDone, true);
		});
		producer.Start();

		while (!Volatile.Read(ref producerDone))
		{
			invoker.DoInvokes();
		}

		producer.Join();
		invoker.DoInvokes();

		Assert.IsTrue(Task.WaitAll(tasks, TimeSpan.FromSeconds(10)), "Every InvokeAsync task should complete.");
		int violations = Enumerable.Range(0, pairs).Count(i => taskRanAt[i] < actionRanAt[i]);
		int firstViolation = Enumerable.Range(0, pairs).FirstOrDefault(i => taskRanAt[i] < actionRanAt[i], -1);
		Assert.AreEqual(0, violations, $"Work from one thread should run in the order it was submitted; first out of order: pair {firstViolation}.");
	}

	[TestMethod]
	public void DoInvokesReturnsWhileProducerKeepsPosting()
	{
		const int capacity = 64;
		Invoker invoker = new(capacity);
		using ProducerFlood flood = new(invoker);

		bool invokeRan = false;
		Task worker = Task.Run(() => invoker.Invoke(() => invokeRan = true));
		SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, TimeSpan.FromSeconds(5));

		invoker.DoInvokes();
		bool producerStillRunning = !flood.WatchdogFired;

		Assert.IsTrue(producerStillRunning, "DoInvokes should return while the producer is still posting, not only once it stops.");
		// The pump runs work submitted before it started, and a submission takes its number before it
		// is enqueued. So besides the full queue, the producer can hold one numbered action that it
		// enqueues once the pump frees a slot, and that action belongs to this pump too.
		Assert.IsLessThanOrEqualTo(capacity + 1, flood.Ran, "One pump should run no more actions than were submitted when it started.");
		Assert.IsTrue(invokeRan, "An Invoke pending when the pump started should run in that same pump.");
		Assert.IsTrue(worker.Wait(TimeSpan.FromSeconds(5), TestContext.CancellationToken), "The thread blocked in Invoke should be released.");
	}

	[TestMethod]
	public void ActionQueuedDuringDoInvokesRunsOnNextPump()
	{
		Invoker invoker = new();
		using ManualResetEventSlim queuedDuringPump = new();
		bool laterRan = false;

		Thread producer = new(() => invoker.TryBeginInvoke(() =>
		{
			Thread poster = new(() => invoker.TryBeginInvoke(() => laterRan = true));
			poster.Start();
			poster.Join();
			queuedDuringPump.Set();
		}));
		producer.Start();
		producer.Join();

		invoker.DoInvokes();
		Assert.IsTrue(queuedDuringPump.IsSet, "The first action should have run.");
		Assert.IsFalse(laterRan, "An action queued while the pump is running should wait for the next pump.");

		invoker.DoInvokes();
		Assert.IsTrue(laterRan, "The action queued during the previous pump should run on this one.");
	}

	/// <summary>
	/// A producer thread that posts slow actions with <see cref="Invoker.TryBeginInvoke"/> as fast as it
	/// can, so the queue refills as quickly as the owner thread drains it. A watchdog stops it after a few
	/// seconds, so a pump that never returns on its own fails the test instead of hanging it.
	/// </summary>
	private sealed class ProducerFlood : IDisposable
	{
		private readonly Thread producer;
		private readonly Timer watchdog;
		private readonly ManualResetEventSlim filled = new();
		private int ran;
		private volatile bool stop;
		private volatile bool watchdogFired;

		public ProducerFlood(Invoker invoker)
		{
			producer = new Thread(() =>
			{
				while (!stop)
				{
					bool queued = invoker.TryBeginInvoke(() =>
					{
						Interlocked.Increment(ref ran);
						Thread.SpinWait(5000);
					});

					if (!queued)
					{
						filled.Set();
					}
				}
			})
			{ IsBackground = true };
			producer.Start();
			filled.Wait(TimeSpan.FromSeconds(5));
			watchdog = new Timer(_ =>
			{
				watchdogFired = true;
				stop = true;
			}, null, TimeSpan.FromSeconds(3), Timeout.InfiniteTimeSpan);
		}

		public int Ran => Volatile.Read(ref ran);

		public bool WatchdogFired => watchdogFired;

		public void Dispose()
		{
			stop = true;
			watchdog.Dispose();
			producer.Join();
			filled.Dispose();
		}
	}

	[TestMethod]
	public void OwnerThreadThrowingActionIsReportedNotThrown()
	{
		Invoker invoker = new();
		List<Exception> failures = [];
		invoker.BeginInvokeFailed += (_, e) => failures.Add(e.Exception);

		bool result = invoker.TryBeginInvoke(() => throw new InvalidOperationException("owner boom"));

		Assert.IsTrue(result, "The action ran, so TryBeginInvoke should still report success.");
		Assert.HasCount(1, failures);
		Assert.AreEqual("owner boom", failures[0].Message);
	}

	[TestMethod]
	public void OwnerThreadThrowingActionWithoutHandlerThrowsAggregate()
	{
		Invoker invoker = new();

		AggregateException aggregate = Assert.ThrowsExactly<AggregateException>(
			() => invoker.TryBeginInvoke(() => throw new InvalidOperationException("owner boom")));

		Assert.HasCount(1, aggregate.InnerExceptions);
		Assert.AreEqual("owner boom", aggregate.InnerExceptions[0].Message);
	}

	[TestMethod]
	public void ThrowingActionPostedFromInvokeAsyncDoesNotFaultTheCaller()
	{
		Invoker invoker = new();
		List<Exception> failures = [];
		invoker.BeginInvokeFailed += (_, e) => failures.Add(e.Exception);

		Task caller = Task.Run(() => invoker.InvokeAsync(
			() => invoker.TryBeginInvoke(() => throw new InvalidOperationException("nested boom"))),
			TestContext.CancellationToken);
		SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, TimeSpan.FromSeconds(5));

		invoker.DoInvokes();

		Assert.IsTrue(caller.Wait(TimeSpan.FromSeconds(5), TestContext.CancellationToken), "The InvokeAsync caller should be released.");
		Assert.IsFalse(caller.IsFaulted, "The InvokeAsync caller's own work succeeded, so its task must not carry another action's failure.");
		Assert.IsEmpty(failures, "An action posted from the owner thread during a pump waits for the next pump.");

		invoker.DoInvokes();

		Assert.HasCount(1, failures);
		Assert.AreEqual("nested boom", failures[0].Message);
	}

	[TestMethod]
	public void ThrowingActionPostedFromInvokeAsyncWithoutHandlerIsThrownByDoInvokes()
	{
		Invoker invoker = new();

		Task caller = Task.Run(() => invoker.InvokeAsync(
			() => invoker.TryBeginInvoke(() => throw new InvalidOperationException("nested boom"))),
			TestContext.CancellationToken);
		SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, TimeSpan.FromSeconds(5));

		invoker.DoInvokes();
		Assert.IsTrue(caller.Wait(TimeSpan.FromSeconds(5), TestContext.CancellationToken), "The InvokeAsync caller should complete successfully.");

		AggregateException aggregate = Assert.ThrowsExactly<AggregateException>(invoker.DoInvokes);

		Assert.HasCount(1, aggregate.InnerExceptions);
		Assert.AreEqual("nested boom", aggregate.InnerExceptions[0].Message);
	}

	[TestMethod]
	public void ThrowingActionPostedFromAQueuedActionIsReportedOnItsOwn()
	{
		Invoker invoker = new();
		List<string> failures = [];
		invoker.BeginInvokeFailed += (_, e) => failures.Add(e.Exception.Message);
		bool outerFinished = false;

		Thread producer = new(() => invoker.TryBeginInvoke(() =>
		{
			invoker.TryBeginInvoke(() => throw new InvalidOperationException("inner boom"));
			outerFinished = true;
		}));
		producer.Start();
		producer.Join();

		invoker.DoInvokes();

		Assert.IsTrue(outerFinished, "The inner failure must not abort the outer action.");
		Assert.IsEmpty(failures, "The inner action was posted during the pump, so it waits for the next one.");

		invoker.DoInvokes();

		Assert.AreEqual("inner boom", string.Join(", ", failures), "Only the inner action failed, and it should be reported once.");
	}

	[TestMethod]
	public void ThrowingActionPostedFromAQueuedActionWithoutHandlerIsThrownByDoInvokes()
	{
		Invoker invoker = new();
		bool outerFinished = false;

		Thread producer = new(() => invoker.TryBeginInvoke(() =>
		{
			invoker.TryBeginInvoke(() => throw new InvalidOperationException("inner boom"));
			outerFinished = true;
		}));
		producer.Start();
		producer.Join();

		invoker.DoInvokes();
		Assert.IsTrue(outerFinished, "The inner failure must not abort the outer action.");

		AggregateException aggregate = Assert.ThrowsExactly<AggregateException>(invoker.DoInvokes);

		Assert.HasCount(1, aggregate.InnerExceptions);
		Assert.AreEqual("inner boom", aggregate.InnerExceptions[0].Message);
	}

	[TestMethod]
	public void FailuresOfANestedPumpAreReportedByThatPump()
	{
		Invoker invoker = new();
		List<string> failures = [];
		invoker.BeginInvokeFailed += (_, e) => failures.Add(e.Exception.Message);
		int reportedWhenNestedPumpReturned = -1;

		Thread producer = new(() =>
		{
			invoker.TryBeginInvoke(() => throw new InvalidOperationException("outer pump"));
			invoker.TryBeginInvoke(() =>
			{
				invoker.DoInvokes();
				reportedWhenNestedPumpReturned = failures.Count;
			});
		});
		producer.Start();
		producer.Join();

		invoker.DoInvokes();

		Assert.AreEqual(0, reportedWhenNestedPumpReturned, "A failure collected by the outer pump should wait for the outer pump.");
		Assert.AreEqual("outer pump", string.Join(", ", failures));
	}

	[TestMethod]
	public void SelfRepostingActionRunsOncePerPump()
	{
		Invoker invoker = new();
		int runs = 0;
		int depth = 0;
		int maxDepth = 0;

		void Tick()
		{
			depth++;
			maxDepth = Math.Max(maxDepth, depth);
			runs++;

			// Capped so that, if re-posting recursed, the test fails rather than overflowing the stack.
			if (runs < 100)
			{
				invoker.TryBeginInvoke(Tick);
			}

			depth--;
		}

		Thread producer = new(() => invoker.TryBeginInvoke(Tick));
		producer.Start();
		producer.Join();

		invoker.DoInvokes();

		Assert.AreEqual(1, runs, "One pump should run the self-re-posting action once.");
		Assert.AreEqual(1, maxDepth, "The re-post must not run nested inside the action that posted it.");

		invoker.DoInvokes();

		Assert.AreEqual(2, runs, "The next pump should run the re-posted action exactly once more.");
		Assert.AreEqual(1, maxDepth);
	}

	[TestMethod]
	public void OwnerThreadPostDuringPumpRunsOnTheNextPump()
	{
		Invoker invoker = new();
		bool ran = false;

		Task caller = Task.Run(() => invoker.InvokeAsync(() => invoker.TryBeginInvoke(() => ran = true)), TestContext.CancellationToken);
		SpinWait.SpinUntil(() => !invoker.TaskQueue.IsEmpty, TimeSpan.FromSeconds(5));

		invoker.DoInvokes();

		Assert.IsTrue(caller.Wait(TimeSpan.FromSeconds(5), TestContext.CancellationToken));
		Assert.IsFalse(ran, "An action posted from the owner thread during a pump waits for the next pump.");

		invoker.DoInvokes();

		Assert.IsTrue(ran);
	}
	[TestMethod]
	public void HandlerThatPostsAThrowingActionIsCalledOncePerPump()
	{
		Invoker invoker = new();
		int handlerCalls = 0;
		int depth = 0;
		int maxDepth = 0;

		invoker.BeginInvokeFailed += (_, _) =>
		{
			depth++;
			maxDepth = Math.Max(maxDepth, depth);
			handlerCalls++;

			// Capped so that, if reporting recursed, the test fails rather than overflowing the stack.
			if (handlerCalls < 100)
			{
				invoker.TryBeginInvoke(() => throw new InvalidOperationException("handler's own action"));
			}

			depth--;
		};

		Thread producer = new(() => invoker.TryBeginInvoke(() => throw new InvalidOperationException("queued")));
		producer.Start();
		producer.Join();

		invoker.DoInvokes();

		Assert.AreEqual(1, handlerCalls, "One pump should report the queued failure once, not the failures of the handler's own action too.");
		Assert.AreEqual(1, maxDepth, "A failure raised while a report runs must not be reported nested inside it.");

		invoker.DoInvokes();

		Assert.AreEqual(2, handlerCalls, "The next pump should report the handler action's failure exactly once.");

		invoker.DoInvokes();

		Assert.AreEqual(3, handlerCalls);
		Assert.AreEqual(1, maxDepth);
	}

	[TestMethod]
	public void HandlerThatPostsAThrowingActionOutsideAPumpIsReportedByTheNextPump()
	{
		Invoker invoker = new();
		List<string> failures = [];
		invoker.BeginInvokeFailed += (_, e) =>
		{
			failures.Add(e.Exception.Message);
			if (failures.Count < 100)
			{
				invoker.TryBeginInvoke(() => throw new InvalidOperationException($"retry {failures.Count}"));
			}
		};

		invoker.TryBeginInvoke(() => throw new InvalidOperationException("inline"));

		Assert.AreEqual("inline", string.Join(", ", failures), "The inline failure is reported at once, the handler action's failure is not.");

		invoker.DoInvokes();

		Assert.AreEqual("inline, retry 1", string.Join(", ", failures), "The deferred failure should be reported by the next pump.");
	}

	[TestMethod]
	public void HandlerOnTheOwnerThreadStillRunsItsActionInline()
	{
		Invoker invoker = new();
		bool ran = false;
		invoker.BeginInvokeFailed += (_, _) => invoker.TryBeginInvoke(() => ran = true);

		invoker.TryBeginInvoke(() => throw new InvalidOperationException("inline"));

		Assert.IsTrue(ran, "Only the report of a failure is deferred; the handler's action itself still runs at once.");
	}
}
