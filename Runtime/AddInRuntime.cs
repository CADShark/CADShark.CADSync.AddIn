using System;
using Microsoft.Extensions.DependencyInjection;

namespace CADShark.CADSync.Runtime;

internal class AddInRuntime : IAddInRuntime
{
    private const int StateCreated = 0;
    private const int StateStarted = 1;
    private const int StateDisposed = 2;

    private readonly ServiceProvider _provider;
    private readonly ICommandLifecycle _commandLifecycle;
    private readonly ISolidWorksEventLifecycle _eventLifecycle;
    private readonly IAddInCommandDispatcher _dispatcher;
    private int _state;

    internal AddInRuntime(
        ServiceProvider provider,
        ICommandLifecycle commandLifecycle,
        ISolidWorksEventLifecycle eventLifecycle,
        IAddInCommandDispatcher dispatcher)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        _commandLifecycle = commandLifecycle ?? throw new ArgumentNullException(nameof(commandLifecycle));
        _eventLifecycle = eventLifecycle ?? throw new ArgumentNullException(nameof(eventLifecycle));
        _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
    }

    public void Start()
    {
        ThrowIfDisposed();
        if (_state == StateStarted)
            return;

        _commandLifecycle.Register();
        _eventLifecycle.Attach();
        _state = StateStarted;
    }

    public void Execute(AddInCommand command)
    {
        ThrowIfDisposed();
        if (_state != StateStarted)
            throw new InvalidOperationException("Add-in runtime is not started.");

        switch (command)
        {
            case AddInCommand.StructureTree:
                _dispatcher.ShowStructureTree();
                break;
            case AddInCommand.DocumentCard:
                _dispatcher.ShowDocProp();
                break;
            case AddInCommand.Format:
                _dispatcher.ShowSheetParam();
                break;
            case AddInCommand.Roughness:
                _dispatcher.ShowRoughness();
                break;
            case AddInCommand.UnspecifiedRoughness:
                _dispatcher.ShowUnspecifiedRoughness();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(command));
        }
    }

    public void Dispose()
    {
        if (_state == StateDisposed)
            return;

        _state = StateDisposed;

        Exception first = null;

        try
        {
            _eventLifecycle.Dispose();
        }
        catch (Exception ex)
        {
            first = first ?? ex;
        }

        try
        {
            _commandLifecycle.Dispose();
        }
        catch (Exception ex)
        {
            first = first ?? ex;
        }

        try
        {
            _provider.Dispose();
        }
        catch (Exception ex)
        {
            first = first ?? ex;
        }

        if (first != null)
            throw first;
    }

    private void ThrowIfDisposed()
    {
        if (_state == StateDisposed)
            throw new ObjectDisposedException(nameof(AddInRuntime));
    }
}
