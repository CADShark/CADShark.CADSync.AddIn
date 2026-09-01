using System;

namespace CADShark.CADSync.Runtime;

internal interface IDocumentSubscription : IDisposable
{
    object Document { get; }

    void Attach();
}