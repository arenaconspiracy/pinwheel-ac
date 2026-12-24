using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Stacks;
using Content.Shared.Tag;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>
/// Handles transforming a board & frame into a target machine given the parts,
/// and conversion back into such on destruction.
/// </summary>
/// <seealso cref="NewMachineBoardComponent"/>
/// <seealso cref="NewMachineDestructionComponent"/>
/// <seealso cref="NewMachineFrameComponent"/>
public sealed partial class NewMachineFrameSystem : EntitySystem
{
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private SharedPopupSystem _popup = default!;

    const string ContainerBoard = (nameof(NewMachineFrameComponent)+"_Board");
    const string ContainerParts = (nameof(NewMachineFrameComponent)+"_Parts");

    [SubscribeLocalEvent]
    private void OnFrameComponentInit(
        Entity<NewMachineFrameComponent> ent,
        ref ComponentInit args)
    {
        ent.Comp.ContainerBoard = _container.EnsureContainer<ContainerSlot>(
            ent, ContainerBoard);
        ent.Comp.ContainerParts = _container.EnsureContainer<Container>(
            ent, ContainerParts);
    }

    [SubscribeLocalEvent]
    private void OnFrameInteractUsing(
        Entity<NewMachineFrameComponent> ent,
        ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        if (!ent.Comp.HasBoard)
        {
            args.Handled = TryInsertBoard(ent, args.Used, args.User);
            return; // we don't want to check parts w/o a board
        }

        if (TryInsertPart(ent, args.Used))
        {
            args.Handled = true;
            CheckProgress(ent);
            return;
        }
    }

    [SubscribeLocalEvent]
    private void OnFrameExamined(
        Entity<NewMachineFrameComponent> ent,
        ref ExaminedEvent args)
    {
        if (!ent.Comp.HasBoard)
            return;

        var meta = MetaData(ent.Comp.ContainerBoard.ContainedEntities[0]);
        args.PushMarkup(Loc.GetString(
            "machine-frame-component-on-examine-label", // TODO: Pinwheel bespoke locale
            ("board", meta.EntityName)));
    }

    private bool TryInsertBoard(
        Entity<NewMachineFrameComponent> frame,
        Entity<NewMachineBoardComponent?> board,
        EntityUid user)
    {
        if (!Resolve(board, ref board.Comp))
            return false;

        if (!board.Comp.FrameTypes.ContainsKey(
            frame.Comp.FrameType))
        {
            _popup.PopupCursor(
                Loc.GetString("machine-board-doesnt-fit"),
                user);
            return false;
        }

        bool inserted = _container.Insert(board.Owner, frame.Comp.ContainerBoard);

        if (inserted)
        {
            frame.Comp.PartsRequired = board.Comp.PartsRequired; // can this be done better?
            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsRequired));
        }

        return inserted;
    }

    private bool TryInsertPart(
        Entity<NewMachineFrameComponent> frame,
        EntityUid part)
    {
        throw new Exception("Not implemented"); // TODO
    }

    private bool CheckProgress(Entity<NewMachineFrameComponent> ent)
    {
        throw new Exception("Not implemented"); // TODO
    }
}
