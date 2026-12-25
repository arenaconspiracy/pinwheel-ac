using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Stacks;
using Content.Shared.Tag;
using Content.Shared.Tools.Systems;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>
/// Handles transforming a board & frame into a target machine given the parts,
/// and conversion back into such on destruction.
/// </summary>
/// <seealso cref="NewMachineBoardComponent"/>
/// <seealso cref="NewMachineDestructionComponent"/>
/// <seealso cref="NewMachineFrameComponent"/>
public sealed partial class MachineConstructionSystem : EntitySystem
{
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private SharedContainerSystem  _container = default!;
    [Dependency] private SharedDoAfterSystem    _doAfter = default!;
    [Dependency] private SharedPopupSystem      _popup = default!;
    [Dependency] private SharedToolSystem       _tool = default!;

#region Frame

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

        if (TryCancel(ent, args.Used, args.User)
            | TryComplete(ent, args.Used, args.User))
        { /* w/ this order you'll always use a tool before ever inserting it
           * this is intentional. and tools should never ever be parts in construction anyway */
            args.Handled = true;
            return;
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
        {
            args.PushMarkup(Loc.GetString("machine-frame-no-board"));
            return;
        }

        var meta = MetaData(ent.Comp.ContainerBoard.ContainedEntities[0]);
        args.PushMarkup(Loc.GetString(
            "machine-frame-held-board",
            ("board", meta.EntityName)),
            priority: 2);

        args.PushMarkup(Loc.GetString(
            "machine-frame-missing-parts",
            ("parts", "Sample Text")),
            priority: 1);
    }

    [SubscribeLocalEvent]
    private void OnFrameCancelDoAfter(
        Entity<NewMachineFrameComponent> frame,
        ref MachineConstructionCancelDoAfterEvent args)
    {
        if (frame.Comp.ContainerParts.ContainedEntities.Count != 0)
        {
            _container.Remove(
                frame.Comp.ContainerParts.ContainedEntities[0],
                frame.Comp.ContainerParts);
            return;
        }

        _container.Remove(
            frame.Comp.ContainerBoard.ContainedEntities[0],
            frame.Comp.ContainerBoard);
        _appearance.SetData(frame, NewMachineFrameVisuals.Body, false);
    }

    [SubscribeLocalEvent]
    private void OnFrameCompleteDoAfter(
        Entity<NewMachineFrameComponent> frame,
        ref MachineConstructionCompleteDoAfterEvent args)
    {
        if (frame.Comp.TargetMachine == null
            || !ProtoMan.TryIndex(frame.Comp.TargetMachine, out _))
            return; // silent failure maybe isn't optimal but i don't want to risk throwing in prod

        var xform = Transform(frame);

        SpawnAtPosition(frame.Comp.TargetMachine, xform.Coordinates);
        QueueDel(frame);
        // TODO: transfer containers to target machine?
    }

    private bool TryCancel(
        Entity<NewMachineFrameComponent> frame,
        EntityUid used,
        EntityUid user)
    {
        if (!_tool.HasQuality(used, frame.Comp.CancelTool))
            return false;

        var doAfter = new DoAfterArgs(
            EntityManager,
            user,
            frame.Comp.CancelTime,
            new MachineConstructionCancelDoAfterEvent(),
            eventTarget: frame.Owner,
            target: frame.Owner)
            {
                BreakOnHandChange = true,
                BreakOnDropItem = true,
                BreakOnMove = true,
                BreakOnWeightlessMove = true,
                NeedHand = true,
                RequireCanInteract = true
            };

        _doAfter.TryStartDoAfter(doAfter);
        return true;
    }

    private bool TryComplete(
        Entity<NewMachineFrameComponent> frame,
        EntityUid used,
        EntityUid user)
    {
        if (!_tool.HasQuality(used, frame.Comp.CompleteTool))
            return false;

        // TODO: progress checks

        var doAfter = new DoAfterArgs(
            EntityManager,
            user,
            frame.Comp.CompleteTime,
            new MachineConstructionCompleteDoAfterEvent(),
            eventTarget: frame.Owner,
            target: frame.Owner)
            {
                BreakOnHandChange = true,
                BreakOnDropItem = true,
                BreakOnMove = true,
                BreakOnWeightlessMove = true,
                NeedHand = true,
                RequireCanInteract = true
            };

        _doAfter.TryStartDoAfter(doAfter);
        return true;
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

            frame.Comp.TargetMachine =
                board.Comp.FrameTypes[frame.Comp.FrameType];

            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsRequired));
            DirtyField(frame.AsNullable(), nameof(frame.Comp.TargetMachine));

            _appearance.SetData(frame, NewMachineFrameVisuals.Body, true);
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

#endregion Frame

#region Destruction
#endregion Destruction
}

[Serializable, NetSerializable]
public sealed partial class MachineConstructionCancelDoAfterEvent : SimpleDoAfterEvent;

[Serializable, NetSerializable]
public sealed partial class MachineConstructionCompleteDoAfterEvent : SimpleDoAfterEvent;
