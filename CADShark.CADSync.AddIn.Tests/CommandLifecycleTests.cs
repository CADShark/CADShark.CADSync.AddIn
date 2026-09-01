using System;
using CADShark.CADSync.Runtime;
using CADShark.CADSync.Tests.TestDoubles;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class CommandLifecycleTests
{
    [TestMethod]
    // TEST-A2-004
    public void Dispose_Removes_All_Command_Groups()
    {
        var remover = new FakeCommandGroupRemover();
        var lifecycle = new CommandLifecycle(new FakeCommandRegistrar(), remover);

        lifecycle.Dispose();

        CollectionAssert.AreEquivalent(
            new[] { 1101, 1201, 1301 },
            remover.Removed);
    }

    [TestMethod]
    // TEST-A2-005
    public void One_Command_Group_Cleanup_Failure_Does_Not_Stop_Remaining_Cleanup()
    {
        var remover = new FakeCommandGroupRemover(id => id == 1101);
        var lifecycle = new CommandLifecycle(new FakeCommandRegistrar(), remover);

        Assert.ThrowsException<InvalidOperationException>(() => lifecycle.Dispose());

        CollectionAssert.AreEquivalent(
            new[] { 1201, 1301 },
            remover.Removed);
    }
}
