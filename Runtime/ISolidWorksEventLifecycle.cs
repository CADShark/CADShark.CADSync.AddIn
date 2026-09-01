using System;

namespace CADShark.CADSync.Runtime;

internal interface ISolidWorksEventLifecycle : IDisposable
{
    void Attach();
}