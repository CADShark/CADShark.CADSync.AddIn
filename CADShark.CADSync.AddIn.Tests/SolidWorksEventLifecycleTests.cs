using System;
using System.Linq;
using CADShark.CADSync.Runtime;
using CADShark.CADSync.Tests.TestDoubles;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class SolidWorksEventLifecycleTests
{
    private static SolidWorksEventLifecycle Build(
        FakeApplicationEventSubscriber subscriber,
        FakeDocumentSubscriptionProvider provider,
        RecordingEventSink signals = null)
    {
        return new SolidWorksEventLifecycle(subscriber, provider, signals);
    }

    [TestMethod]
    // TEST-A3-001
    public void Lifecycle_Attach_Is_Idempotent_And_Subscribes_Once()
    {
        var subscriber = new FakeApplicationEventSubscriber();
        var lifecycle = Build(subscriber, new FakeDocumentSubscriptionProvider());

        lifecycle.Attach();
        lifecycle.Attach();

        Assert.AreEqual(1, subscriber.SubscribeCount);

        lifecycle.Dispose();

        Assert.AreEqual(1, subscriber.UnsubscribeCount);
    }

    [TestMethod]
    // TEST-A3-002
    public void Lifecycle_Attach_Discovers_And_Subscribes_Active_Document()
    {
        var docA = new object();
        var subscriber = new FakeApplicationEventSubscriber { ActiveDocumentProvider = () => docA };
        var provider = new FakeDocumentSubscriptionProvider();
        var lifecycle = Build(subscriber, provider);

        lifecycle.Attach();

        Assert.AreEqual(1, provider.CreatedDocuments.Count);
        Assert.AreSame(docA, provider.CreatedDocuments[0]);
    }

    [TestMethod]
    // TEST-A3-003
    public void Lifecycle_ActiveDocument_Change_Attaches_New_Document()
    {
        var docA = new object();
        var docB = new object();
        var subscriber = new FakeApplicationEventSubscriber { ActiveDocumentProvider = () => docA };
        var provider = new FakeDocumentSubscriptionProvider();
        var lifecycle = Build(subscriber, provider);

        lifecycle.Attach();

        subscriber.ActiveDocumentProvider = () => docB;
        ((IApplicationEventSink)lifecycle).OnActiveDocumentChanged();

        Assert.AreEqual(2, provider.CreatedDocuments.Count);
        Assert.AreSame(docB, provider.CreatedDocuments[1]);
    }

    [TestMethod]
    // TEST-A3-004
    public void Lifecycle_Does_Not_Subscribe_Same_Document_Twice()
    {
        var docA = new object();
        var subscriber = new FakeApplicationEventSubscriber { ActiveDocumentProvider = () => docA };
        var provider = new FakeDocumentSubscriptionProvider();
        FakeDocumentSubscription created = null;
        provider.Factory = document => created = new FakeDocumentSubscription(document);
        var lifecycle = Build(subscriber, provider);

        lifecycle.Attach();

        ((IApplicationEventSink)lifecycle).OnDocumentCreated(docA);
        ((IApplicationEventSink)lifecycle).OnActiveDocumentChanged();

        Assert.IsNotNull(created);
        Assert.AreEqual(1, provider.CreatedDocuments.Count);
        Assert.AreEqual(1, created.AttachCount);
    }

    [TestMethod]
    // TEST-A3-005
    public void Lifecycle_Document_Created_Attaches_Subscription()
    {
        var docA = new object();
        var provider = new FakeDocumentSubscriptionProvider();
        var lifecycle = Build(new FakeApplicationEventSubscriber(), provider);

        lifecycle.Attach();

        ((IApplicationEventSink)lifecycle).OnDocumentCreated(docA);

        Assert.AreEqual(1, provider.CreatedDocuments.Count);
        Assert.AreSame(docA, provider.CreatedDocuments[0]);
    }

    [TestMethod]
    // TEST-A3-006
    public void Lifecycle_Document_Loaded_Resolves_And_Attaches_Subscription()
    {
        var docA = new object();
        var subscriber = new FakeApplicationEventSubscriber
        {
            OpenDocumentProvider = path => path == "part.sldprt" ? docA : null
        };
        var provider = new FakeDocumentSubscriptionProvider();
        var lifecycle = Build(subscriber, provider);

        lifecycle.Attach();

        ((IApplicationEventSink)lifecycle).OnDocumentLoaded("part.sldprt");

        Assert.AreEqual(1, provider.CreatedDocuments.Count);
        Assert.AreSame(docA, provider.CreatedDocuments[0]);
    }

    [TestMethod]
    // TEST-A3-007
    public void Lifecycle_Document_Destroy_Removes_And_Disposes_Subscription()
    {
        var docA = new object();
        var provider = new FakeDocumentSubscriptionProvider();
        FakeDocumentSubscription subscription = null;
        provider.Factory = document => subscription = new FakeDocumentSubscription(document);
        var lifecycle = Build(new FakeApplicationEventSubscriber(), provider);

        lifecycle.Attach();

        ((IApplicationEventSink)lifecycle).OnDocumentCreated(docA);
        Assert.AreEqual(1, subscription.AttachCount);

        ((IDocumentEventSink)lifecycle).OnDocumentDestroying(docA);
        Assert.AreEqual(1, subscription.DisposeCount);

        ((IDocumentEventSink)lifecycle).OnDocumentDestroying(docA);
        Assert.AreEqual(1, subscription.DisposeCount);
    }

    [TestMethod]
    // TEST-A3-008
    public void Lifecycle_Unsupported_Document_Is_Skipped_Without_Error()
    {
        var docA = new object();
        var provider = new FakeDocumentSubscriptionProvider { Factory = document => null };
        var subscriber = new FakeApplicationEventSubscriber { ActiveDocumentProvider = () => docA };
        var lifecycle = Build(subscriber, provider);

        lifecycle.Attach();
        ((IApplicationEventSink)lifecycle).OnDocumentCreated(docA);

        Assert.AreEqual(1, subscriber.SubscribeCount);
    }

    [TestMethod]
    // TEST-A3-009
    public void Lifecycle_Partial_Attach_Failure_Rolls_Back_And_Rethrows_Original()
    {
        var docA = new object();
        var subscriber = new FakeApplicationEventSubscriber { ActiveDocumentProvider = () => docA };
        var provider = new FakeDocumentSubscriptionProvider();
        FakeDocumentSubscription subscription = null;
        provider.Factory = document => subscription = new FakeDocumentSubscription(
            document,
            onAttach: () => throw new InvalidOperationException("attach failed"));
        var lifecycle = Build(subscriber, provider);

        var ex = Assert.ThrowsException<InvalidOperationException>(() => lifecycle.Attach());
        Assert.AreEqual("attach failed", ex.Message);

        Assert.AreEqual(1, subscription.AttachCount);
        Assert.AreEqual(1, subscription.DisposeCount);
        Assert.AreEqual(1, subscriber.UnsubscribeCount);

        provider.Factory = document => new FakeDocumentSubscription(document);
        lifecycle.Attach();

        Assert.AreEqual(2, subscriber.SubscribeCount);
    }

    [TestMethod]
    // TEST-A3-010
    public void Lifecycle_Dispose_Continues_On_Failure_And_Rethrows_First()
    {
        var docA = new object();
        var subscriber = new FakeApplicationEventSubscriber
        {
            OnUnsubscribe = () => throw new InvalidOperationException("unsubscribe failed")
        };
        var provider = new FakeDocumentSubscriptionProvider();
        FakeDocumentSubscription subscription = null;
        provider.Factory = document => subscription = new FakeDocumentSubscription(document);
        var lifecycle = Build(subscriber, provider);

        lifecycle.Attach();
        ((IApplicationEventSink)lifecycle).OnDocumentCreated(docA);

        var ex = Assert.ThrowsException<InvalidOperationException>(() => lifecycle.Dispose());
        Assert.AreEqual("unsubscribe failed", ex.Message);

        Assert.AreEqual(1, subscriber.UnsubscribeCount);
        Assert.AreEqual(1, subscription.DisposeCount);

        lifecycle.Dispose();
    }

    [TestMethod]
    // TEST-A3-011
    public void Lifecycle_Callback_Exceptions_Never_Escape_To_SOLIDWORKS()
    {
        var docA = new object();
        var subscriber = new FakeApplicationEventSubscriber
        {
            ActiveDocumentProvider = () => throw new InvalidOperationException("active doc read failed")
        };
        var provider = new FakeDocumentSubscriptionProvider
        {
            Factory = document => throw new InvalidOperationException("provider failed")
        };
        var lifecycle = Build(subscriber, provider);

        ((IApplicationEventSink)lifecycle).OnActiveDocumentChanged();
        ((IApplicationEventSink)lifecycle).OnDocumentCreated(docA);
        ((IApplicationEventSink)lifecycle).OnDocumentLoaded("part.sldprt");
        ((IApplicationEventSink)lifecycle).OnDocumentClosing("part.sldprt");
        ((IDocumentEventSink)lifecycle).OnDocumentDestroying(docA);
        ((IDocumentEventSink)lifecycle).OnDocumentSaved("part.sldprt");

        lifecycle.Dispose();
    }

    [TestMethod]
    // TEST-A3-012
    public void Lifecycle_Dispose_Is_Idempotent_And_Rejects_Attach()
    {
        var subscriber = new FakeApplicationEventSubscriber();
        var lifecycle = Build(subscriber, new FakeDocumentSubscriptionProvider());

        lifecycle.Attach();
        lifecycle.Dispose();
        lifecycle.Dispose();

        Assert.AreEqual(1, subscriber.SubscribeCount);
        Assert.AreEqual(1, subscriber.UnsubscribeCount);
        Assert.ThrowsException<ObjectDisposedException>(() => lifecycle.Attach());
    }

    [TestMethod]
    // TEST-A3-013
    public void Lifecycle_Raises_Normalized_Document_Signals()
    {
        var docA = new object();
        var signals = new RecordingEventSink();
        var subscriber = new FakeApplicationEventSubscriber { ActiveDocumentProvider = () => docA };
        var provider = new FakeDocumentSubscriptionProvider();
        var lifecycle = Build(subscriber, provider, signals);

        lifecycle.Attach();
        ((IApplicationEventSink)lifecycle).OnDocumentCreated(docA);
        ((IApplicationEventSink)lifecycle).OnActiveDocumentChanged();
        ((IDocumentEventSink)lifecycle).OnDocumentSaved("sheet.slddrw");
        ((IApplicationEventSink)lifecycle).OnDocumentClosing("sheet.slddrw");

        CollectionAssert.AreEqual(
            new[]
            {
                SolidWorksDocumentEventKind.Opened,
                SolidWorksDocumentEventKind.Activated,
                SolidWorksDocumentEventKind.Saved,
                SolidWorksDocumentEventKind.Closing
            },
            signals.Events.Select(e => e.Kind).ToList());

        Assert.AreEqual("sheet.slddrw", signals.Events.Single(e => e.Kind == SolidWorksDocumentEventKind.Saved).FilePath);
        Assert.AreEqual("sheet.slddrw", signals.Events.Single(e => e.Kind == SolidWorksDocumentEventKind.Closing).FilePath);
    }
}