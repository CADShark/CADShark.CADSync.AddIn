using System;

namespace CADShark.CADSync.Runtime;

internal interface IAddInRuntime : IDisposable
{
    void Start();

    void Execute(AddInCommand command);
}
