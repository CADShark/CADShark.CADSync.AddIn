using System;

namespace CADShark.CADSync.Runtime;

internal interface ICommandLifecycle : IDisposable
{
    void Register();
}
