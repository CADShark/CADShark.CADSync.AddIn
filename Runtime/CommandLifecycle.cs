using System;

namespace CADShark.CADSync.Runtime;

internal class CommandLifecycle : ICommandLifecycle
{
    private readonly ICommandRegistrar _registrar;
    private readonly ICommandGroupRemover _remover;

    internal CommandLifecycle(ICommandRegistrar registrar, ICommandGroupRemover remover)
    {
        _registrar = registrar ?? throw new ArgumentNullException(nameof(registrar));
        _remover = remover ?? throw new ArgumentNullException(nameof(remover));
    }

    public void Register()
    {
        _registrar.Register();
    }

    public void Dispose()
    {
        Exception first = null;

        foreach (var commandGroupId in CommandIds.CommandGroupIds)
        {
            try
            {
                _remover.Remove(commandGroupId);
            }
            catch (Exception ex)
            {
                first ??= ex;
            }
        }

        if (first != null)
            throw first;
    }
}
