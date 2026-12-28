using Content.Shared.Examine;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <inheritdoc/>
public sealed partial class MachineConstructionSystem
{
    [SubscribeLocalEvent]
    private void OnBoardExamined(
        Entity<NewMachineBoardComponent> board,
        ref ExaminedEvent args)
    {
        string partList = $"";

        foreach (var pair in board.Comp.PartsRequired)
        {
            continue; // TODO
        }

        args.PushMarkup(Loc.GetString(
            "machine-board-ex-requires",
            ("parts", partList)),
            priority: 1);
    }
}
