using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Stacks;
using Content.Shared.Tag;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.Machine;

public sealed partial class NewMachineFrameSystem : EntitySystem
{
    [Dependency] private SharedContainerSystem _container = default!;

    [SubscribeLocalEvent]
    private void OnFrameComponentInit(
        Entity<NewMachineFrameComponent> ent,
        ref ComponentInit args)
    {
        ent.Comp.ContainerBoard = _container.EnsureContainer<ContainerSlot>(
            ent, nameof(NewMachineFrameComponent)+"_Board");
        ent.Comp.ContainerParts = _container.EnsureContainer<Container>(
            ent, nameof(NewMachineFrameComponent)+"_Parts");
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
            args.Handled = TryInsertBoard(ent, args.Used);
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
        Entity<NewMachineBoardComponent?> board)
    {
        if (!Resolve(board, ref board.Comp))
            return false;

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
