using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class CommandConfigurationTests
{
    private static IEnumerable<CommandTabDefinition> Tabs() =>
        CommandUiDefinitionFactory.Create();

    [TestMethod]
    // TEST-A1-001
    public void All_CommandGroupIds_Are_Unique()
    {
        var groupIds = Tabs().Select(t => t.UserId).ToList();

        Assert.AreEqual(groupIds.Distinct().Count(), groupIds.Count,
            "A command group ID must not be reused by another command tab.");
    }

    [TestMethod]
    // TEST-A1-002
    public void All_Commands_In_A_Tab_Have_Unique_CommandId()
    {
        foreach (var tab in Tabs())
        {
            var ids = tab.Commands.Select(c => c.CommandId).ToList();
            Assert.AreEqual(ids.Distinct().Count(), ids.Count,
                $"Tab '{tab.Title}' contains duplicate CommandId values.");
        }
    }

    [TestMethod]
    // TEST-A1-003
    public void All_Command_Callbacks_Are_Not_Empty()
    {
        var empty = Tabs()
            .SelectMany(t => t.Commands)
            .Where(c => string.IsNullOrWhiteSpace(c.CallbackFunction))
            .ToList();

        Assert.AreEqual(0, empty.Count, "Registered commands must declare a callback.");
    }

    [TestMethod]
    // TEST-A1-005
    public void Assembly_Command_Group_Contains_Expected_Commands()
    {
        var tab = Tabs().SingleOrDefault(t => t.UserId == CommandIds.AssemblyManager.Group);

        Assert.IsNotNull(tab);
        CollectionAssert.AreEquivalent(
            new[] { CommandIds.AssemblyManager.StructureTree, CommandIds.AssemblyManager.DocumentCard },
            tab.Commands.Select(c => c.CommandId).ToList());
        Assert.AreEqual(2, tab.Commands.Count);
        Assert.AreEqual(1, tab.DocumentTypes.Count);
    }

    [TestMethod]
    // TEST-A1-006
    public void Part_Command_Group_Contains_Expected_Commands()
    {
        var tab = Tabs().SingleOrDefault(t => t.UserId == CommandIds.PartManager.Group);

        Assert.IsNotNull(tab);
        CollectionAssert.AreEquivalent(
            new[] { CommandIds.PartManager.StructureTree, CommandIds.PartManager.DocumentCard },
            tab.Commands.Select(c => c.CommandId).ToList());
        Assert.AreEqual(2, tab.Commands.Count);
        Assert.AreEqual(1, tab.DocumentTypes.Count);
    }

    [TestMethod]
    // TEST-A1-007 (regression: the proven duplicate Drawing command ID collision)
    public void Drawing_Command_Group_Does_Not_Contain_Duplicate_CommandId()
    {
        var tab = Tabs().SingleOrDefault(t => t.UserId == CommandIds.DrawingManager.Group);

        Assert.IsNotNull(tab);
        var ids = tab.Commands.Select(c => c.CommandId).ToList();
        Assert.AreEqual(ids.Distinct().Count(), ids.Count,
            "Drawing group must not register two visible commands with the same CommandId.");

        // Regression guard for ADDIN-CMD-001: only one command may resolve to the
        // Roughness command ID, and it must be the "Шорсткість" command.
        var roughness = tab.Commands.Where(c => c.CommandId == CommandIds.DrawingManager.Roughness).ToList();
        Assert.AreEqual(1, roughness.Count);
        Assert.AreEqual("Шорсткість", roughness[0].Name);
    }

    [TestMethod]
    // TEST-A1-008
    public void Every_CommandTab_Definition_Has_At_Least_One_DocumentType()
    {
        foreach (var tab in Tabs())
            Assert.IsTrue(tab.DocumentTypes.Count > 0,
                $"Command tab '{tab.Title}' must declare at least one document type.");
    }

    [TestMethod]
    // TEST-A1-009
    public void Every_Registered_Command_Has_Valid_Name_And_ToolTip()
    {
        foreach (var tab in Tabs())
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(tab.Title));

            foreach (var cmd in tab.Commands)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(cmd.Name),
                    $"Command in tab '{tab.Title}' has an empty Name.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(cmd.ToolTip),
                    $"Command '{cmd.Name}' in tab '{tab.Title}' has an empty ToolTip.");
            }
        }
    }

    [TestMethod]
    // TEST-A1-010
    public void Command_Configuration_Does_Not_Require_SldWorks_Com_Instance()
    {
        // The factory must produce the full command configuration without any
        // active SOLIDWORKS COM session. If it required one, this would throw.
        var tabs = CommandUiDefinitionFactory.Create().ToList();

        Assert.IsTrue(tabs.Count >= 3);
    }
}
