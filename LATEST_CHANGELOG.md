## v1.6.3 (patch)

Changes since v1.6.2:

- Catch only what the demo throws in DemoTests [patch] (Claude)
- Keep the demo's owner-thread calls on the owner thread [patch] (Claude)
- Re-peek both queues before every item a pump runs [patch] RunPendingWork peeked both queue heads once, then re-peeked only the queue it had just taken from. An item that changed the other queue while it ran left the outer pump holding a stale head. A nested DoInvokes ran that head itself, and the outer pump then dequeued and dropped the next item and ran the stale one a second time. When the dropped item was an Invoke, its caller blocked until Shutdown. A Shutdown called from queued work emptied both queues, but the outer pump still ran the action it had peeked. (Claude)

