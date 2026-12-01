using Asm.Options;
using Vt.ModuleSdk;

namespace Asm.Commands;

public sealed class TestCommand : ModuleCommand<TestOptions>
{
    public override ModuleCommandInfo Info { get; } = new(
        "test",
        "Verify that the module is ready.",
        ModuleCommandState.Implemented);

    public override ValueTask<ModuleCommandOutcome> ExecuteAsync(
        ModuleContext context,
        TestOptions options)
        => ValueTask.FromResult<ModuleCommandOutcome>(
            ModuleCommandResult.Ok(options.Message));
}
