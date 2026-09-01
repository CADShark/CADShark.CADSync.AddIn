using System;

namespace CADShark.CADSync.Runtime;

internal class CommandRegistrar : ICommandRegistrar
{
    private readonly CommandManagerBuilder _builder;

    internal CommandRegistrar(CommandManagerBuilder builder)
    {
        _builder = builder ?? throw new ArgumentNullException(nameof(builder));
    }

    public void Register()
    {
        _builder.Build(CommandUiDefinitionFactory.Create());
    }
}
