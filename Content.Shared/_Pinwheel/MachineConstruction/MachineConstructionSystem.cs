using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Stacks;
using Content.Shared.Tag;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.MachineConstruction;

///<summary>Handles transforming a board & frame into a target machine given the parts.</summary>
///<seealso cref="NewMachineBoardComponent"/>
///<seealso cref="NewMachineFrameComponent"/>
public sealed partial class NewMachineFrameSystem : EntitySystem
{
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private SharedPopupSystem _popup = default!;

    private const string _containerBoard = (nameof(NewMachineFrameComponent)+"_Board");
    private const string _containerParts = (nameof(NewMachineFrameComponent)+"_Parts");

    [SubscribeLocalEvent]
    private void OnFrameComponentInit(
        Entity<NewMachineFrameComponent> ent,
        ref ComponentInit args)
    {
        ent.Comp.ContainerBoard = _container.EnsureContainer<ContainerSlot>(
            ent, _containerBoard);
        ent.Comp.ContainerParts = _container.EnsureContainer<Container>(
            ent, _containerParts);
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

        if (TryInsertByComponent(ent, args.Used)
            || TryInsertByStack(ent, args.Used)
            || TryInsertByTag(ent, args.Used))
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
        { // can this be done better?
            frame.Comp.PartsComponents = board.Comp.PartsComponents;
            frame.Comp.PartsStacks     = board.Comp.PartsStacks;
            frame.Comp.PartsTags       = board.Comp.PartsTags;

            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsComponents));
            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsStacks));
            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsTags));
        }

        return inserted;
    }

    private bool TryInsertByComponent(
        Entity<NewMachineFrameComponent> frame,
        EntityUid part)
    {
        throw new Exception("Not implemented"); // TODO
    }

    private bool TryInsertByStack(
        Entity<NewMachineFrameComponent> frame,
        Entity<StackComponent?> part)
    {
        if (!Resolve(part, ref part.Comp))
            return false;

        throw new Exception("Not implemented"); // TODO
    }

    private bool TryInsertByTag(
        Entity<NewMachineFrameComponent> frame,
        Entity<TagComponent?> part)
    {
        if (!Resolve(part, ref part.Comp))
            return false;

        throw new Exception("Not implemented"); // TODO
    }

    private bool CheckProgress(Entity<NewMachineFrameComponent> ent)
    {
        throw new Exception("Not implemented"); // TODO
    }
}
