using System;
using CADShark.CADSync.Runtime;
using CADShark.CADSync.Tests.TestDoubles;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class ApplicationEventSubscriberRollbackTests
{
    private static SolidWorksApplicationEventSubscriber Build(
        FakeApplicationEventBindings bindings,
        FakeApplicationDocumentAccess documentAccess = null)
    {
        return new SolidWorksApplicationEventSubscriber(
            documentAccess ?? new FakeApplicationDocumentAccess(),
            bindings);
    }

    private sealed class Sink : IApplicationEventSink
    {
        public void OnActiveDocumentChanged() { }
        public void OnDocumentCreated(object newDocument) { }
        public void OnDocumentLoaded(string documentPath) { }
        public void OnDocumentClosing(string fileName) { }
    }

    [TestMethod]
    // TEST-A3-R001
    public void Partial_Subscribe_Rolls_Back_Prior_Handler_And_Propagates_Original_Exception()
    {
        // ActiveDocChange PASS, FileNew THROW.
        var bindings = new FakeApplicationEventBindings(name => name == "FileNew");
        var subscriber = Build(bindings);

        var ex = Assert.ThrowsException<InvalidOperationException>(
            () => subscriber.Subscribe(new Sink()));
        Assert.AreEqual("FileNew attach failed", ex.Message);

        // No handler remains wired after the rollback.
        Assert.AreEqual(0, bindings.CurrentlyAttached.Count);

        // Prior handler was attached then rolled back.
        Assert.AreEqual(1, bindings.ActiveDocAttachCount);
        Assert.AreEqual(1, bindings.ActiveDocDetachCount);

        // FileNew was attempted once (it threw); DocumentLoad/FileClose never reached.
        Assert.AreEqual(1, bindings.FileNewAttachCount);
        Assert.AreEqual(0, bindings.FileNewDetachCount);
        Assert.AreEqual(0, bindings.DocumentLoadAttachCount);
        Assert.AreEqual(0, bindings.FileCloseAttachCount);
    }

    [TestMethod]
    // TEST-A3-R001 (retry)
    public void Subscriber_Is_Reusable_After_Failed_Partial_Subscribe()
    {
        var bindings = new FakeApplicationEventBindings(name => name == "FileNew");
        var subscriber = Build(bindings);
        Assert.ThrowsException<InvalidOperationException>(() => subscriber.Subscribe(new Sink()));

        // Remove the failure; a clean retry attaches every event.
        bindings.ShouldThrowOnAttach = name => false;
        subscriber.Subscribe(new Sink());

        // ActiveDoc/FileNew were attempted during both the failed run and the retry.
        Assert.AreEqual(2, bindings.ActiveDocAttachCount);
        Assert.AreEqual(2, bindings.FileNewAttachCount);
        Assert.AreEqual(1, bindings.DocumentLoadAttachCount);
        Assert.AreEqual(1, bindings.FileCloseAttachCount);
        Assert.AreEqual(4, bindings.CurrentlyAttached.Count);

        bindings.ShouldThrowOnDetach = name => false;
        subscriber.Unsubscribe();
        Assert.AreEqual(0, bindings.CurrentlyAttached.Count);
        // ActiveDoc was wired in both runs and detached in both rollback and
        // final cleanup; FileNew was never wired in the failed run, so it was
        // attached and detached exactly once overall.
        Assert.AreEqual(2, bindings.ActiveDocDetachCount);
        Assert.AreEqual(1, bindings.FileNewDetachCount);
        Assert.AreEqual(1, bindings.DocumentLoadDetachCount);
        Assert.AreEqual(1, bindings.FileCloseDetachCount);
    }

    [TestMethod]
    // TEST-A3-R002
    public void Unsubscribe_Attempts_Every_Attached_Handler_And_Continues_On_Single_Failure()
    {
        // All four attach; one detach (DocumentLoad) throws.
        var bindings = new FakeApplicationEventBindings(
            shouldThrowOnDetach: name => name == "DocumentLoad");
        var subscriber = Build(bindings);
        subscriber.Subscribe(new Sink());
        Assert.AreEqual(4, bindings.CurrentlyAttached.Count);

        var ex = Assert.ThrowsException<InvalidOperationException>(() => subscriber.Unsubscribe());
        Assert.AreEqual("DocumentLoad detach failed", ex.Message);

        // Every attached handler was attempted for detach.
        Assert.AreEqual(1, bindings.ActiveDocDetachCount);
        Assert.AreEqual(1, bindings.FileNewDetachCount);
        Assert.AreEqual(1, bindings.DocumentLoadDetachCount);
        Assert.AreEqual(1, bindings.FileCloseDetachCount);

        // Only the failing DocumentLoad remains wired.
        Assert.AreEqual(1, bindings.CurrentlyAttached.Count);
        Assert.IsTrue(bindings.CurrentlyAttached.Contains("DocumentLoad"));
        Assert.IsFalse(bindings.CurrentlyAttached.Contains("ActiveDocChange"));
        Assert.IsFalse(bindings.CurrentlyAttached.Contains("FileNew"));
        Assert.IsFalse(bindings.CurrentlyAttached.Contains("FileClose"));
    }

    [TestMethod]
    // TEST-A3-R002 (retry failed event)
    public void Unsubscribe_Retries_Only_The_Event_That_Failed_To_Detach()
    {
        var bindings = new FakeApplicationEventBindings(
            shouldThrowOnDetach: name => name == "DocumentLoad");
        var subscriber = Build(bindings);
        subscriber.Subscribe(new Sink());

        Assert.ThrowsException<InvalidOperationException>(() => subscriber.Unsubscribe());

        // Clear the failure and unsubscribe again; the failed DocumentLoad event
        // gets a retry, already-cleared events are not touched again.
        bindings.ShouldThrowOnDetach = name => false;
        subscriber.Unsubscribe();

        Assert.AreEqual(0, bindings.CurrentlyAttached.Count);
        Assert.AreEqual(1, bindings.ActiveDocDetachCount);
        Assert.AreEqual(1, bindings.FileNewDetachCount);
        Assert.AreEqual(1, bindings.FileCloseDetachCount);
        Assert.AreEqual(2, bindings.DocumentLoadDetachCount); // retried once
    }

    [TestMethod]
    // TEST-A3-R003
    public void Failed_Partial_Subscribe_Then_Successful_Retry_Has_No_Duplicate_Subscription()
    {
        var bindings = new FakeApplicationEventBindings(name => name == "FileNew");
        var subscriber = Build(bindings);

        Assert.ThrowsException<InvalidOperationException>(() => subscriber.Subscribe(new Sink()));

        // Remove the failure and retry. Final state is each handler attached exactly once.
        bindings.ShouldThrowOnAttach = name => false;
        subscriber.Subscribe(new Sink());

        Assert.AreEqual(4, bindings.CurrentlyAttached.Count);
        Assert.AreEqual(2, bindings.ActiveDocAttachCount);
        Assert.AreEqual(2, bindings.FileNewAttachCount);
        Assert.AreEqual(1, bindings.DocumentLoadAttachCount);
        Assert.AreEqual(1, bindings.FileCloseAttachCount);

        bindings.ShouldThrowOnDetach = name => false;
        subscriber.Unsubscribe();
        Assert.AreEqual(0, bindings.CurrentlyAttached.Count);
        Assert.AreEqual(2, bindings.ActiveDocDetachCount);
        Assert.AreEqual(1, bindings.FileNewDetachCount);
        Assert.AreEqual(1, bindings.DocumentLoadDetachCount);
        Assert.AreEqual(1, bindings.FileCloseDetachCount);
    }

    [TestMethod]
    // TEST-A3-R004
    public void Lifecycle_Remains_Reusable_After_Application_Subscribe_Failure()
    {
        var bindings = new FakeApplicationEventBindings(name => name == "DocumentLoad");
        var subscriber = new SolidWorksApplicationEventSubscriber(
            new FakeApplicationDocumentAccess(),
            bindings);
        var lifecycle = new SolidWorksEventLifecycle(
            subscriber,
            new FakeDocumentSubscriptionProvider(),
            signalSink: null);

        var ex = Assert.ThrowsException<InvalidOperationException>(() => lifecycle.Attach());
        Assert.AreEqual("DocumentLoad attach failed", ex.Message);

        // Partial application subscribe rolled back; nothing leaks.
        Assert.AreEqual(0, bindings.CurrentlyAttached.Count);
        Assert.AreEqual(1, bindings.ActiveDocAttachCount);
        Assert.AreEqual(1, bindings.ActiveDocDetachCount);
        Assert.AreEqual(1, bindings.FileNewAttachCount);
        Assert.AreEqual(1, bindings.FileNewDetachCount);

        // Remove the failure; a later Attach succeeds with the same lifecycle.
        bindings.ShouldThrowOnAttach = name => false;
        lifecycle.Attach();
        Assert.AreEqual(4, bindings.CurrentlyAttached.Count);

        lifecycle.Dispose();
        Assert.AreEqual(0, bindings.CurrentlyAttached.Count);
        // ActiveDoc/FileNew were detached twice: once for the initial rollback,
        // once during normal Dispose. DocumentLoad/FileClose only during Dispose.
        Assert.AreEqual(2, bindings.ActiveDocDetachCount);
        Assert.AreEqual(2, bindings.FileNewDetachCount);
        Assert.AreEqual(1, bindings.DocumentLoadDetachCount);
        Assert.AreEqual(1, bindings.FileCloseDetachCount);
    }
}