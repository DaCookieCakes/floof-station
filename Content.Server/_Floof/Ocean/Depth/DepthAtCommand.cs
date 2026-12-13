using Content.Server.Administration;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server._Floof.Ocean.Depth;

[AdminCommand(AdminFlags.Debug)]
public sealed partial class DepthAtCommand : LocalizedEntityCommands
{
    [Dependency] private DepthSystem _depth = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    public override string Command => "depthat";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (shell.Player?.AttachedEntity is not { } uid)
        {
            shell.WriteError(Loc.GetString("shell-must-be-attached-to-entity"));
            return;
        }

        var coords = _transform.GetMapCoordinates(uid);
        var position = $"{coords.Position.X:0.0}, {coords.Position.Y:0.0}";

        if (_depth.GetDepth(coords) is not { } depth)
        {
            shell.WriteLine(Loc.GetString("cmd-depthat-none", ("position", position)));
            return;
        }

        shell.WriteLine(Loc.GetString("cmd-depthat-depth", ("position", position), ("depth", $"{depth:0.0}")));
    }
}
