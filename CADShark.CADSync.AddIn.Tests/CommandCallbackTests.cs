using System;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CADShark.CADSync.Tests;

[TestClass]
public class CommandCallbackTests
{
    [TestMethod]
    // TEST-A1-004
    public void All_Callback_Method_Names_Exist_On_CadSyncAddIn()
    {
        var callbackNames = CommandUiDefinitionFactory.Create()
            .SelectMany(t => t.Commands)
            .Select(c => c.CallbackFunction)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct()
            .ToList();

        var addInType = typeof(CadSyncAddIn);

        foreach (var callback in callbackNames)
        {
            var method = addInType.GetMethod(
                callback,
                BindingFlags.Public | BindingFlags.Instance,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null);

            Assert.IsNotNull(
                method,
                $"Callback '{callback}' does not resolve to a public parameterless method on CadSyncAddIn.");
        }
    }
}
