using Content.Shared.Examine;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <inheritdoc/>
public sealed partial class MachineConstructionSystem
{
    [SubscribeLocalEvent]
    private void OnBoardExamined(
        Entity<NewMachineBoardComponent> board,
        ref ExaminedEvent args)
    {
        string types = "";

        foreach (var pair in board.Comp.FrameTypes)
        {
            string prefix = (types.Length > 0) ? ", " : "";
            types += prefix + Loc.GetString(
                "machine-board-ex-type",
                ("name", Loc.GetString("frame-type-"+$"{pair.Key}")));
        }

        args.PushMarkup(Loc.GetString(
            "machine-board-ex-types-list",
            ("types", types)),
            priority: 2);

        string parts = $"";

        foreach (var pair in board.Comp.PartsRequired)
        {
            string part = "";
            int amount = pair.Value.Amount;

            if (pair.Value.ExamineName != null)
                part = Loc.GetString(pair.Value.ExamineName);
            else
            { // is this performant? probably not.
                if (ProtoMan.Resolve<EntityPrototype>(
                    (string)pair.Value.DefaultEntity, // horrid typecast
                    out var def))
                    part = def.Name;
            }

            parts += $"\n" + Loc.GetString(
                "machine-frame-ex-part",
                ("name", part),
                ("amount", amount));
        }

        args.PushMarkup(Loc.GetString(
            "machine-board-ex-parts-list",
            ("parts", parts)),
            priority: 1);
    }
}
