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
    [Dependency] private SharedStackSystem      _stack = default!;
    [Dependency] private TagSystem              _tag = default!;
    [Dependency] private SharedToolSystem       _tool = default!;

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
            return;
        }

        /* w/ this order you'll always use a tool before ever inserting it,
         * ergo tools should never be parts in construction. this is intentional */
        if (TryCancel(ent, args.Used, args.User)
            | TryComplete(ent, args.Used, args.User))
        {
            args.Handled = true;
            return;
        }

        args.Handled = TryInsertPart(ent, args.Used, args.User);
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
            ("parts", "Sample Text")), // TODO
            priority: 1);
    }

    [SubscribeLocalEvent]
    private void OnFrameCancelDoAfter(
        Entity<NewMachineFrameComponent> frame,
        ref MachineFrameCancelDoAfterEvent args)
    {
        if (frame.Comp.ContainerParts.ContainedEntities.Count != 0)
        {
            // TODO: somehow subtract the progress
            _container.Remove(
                frame.Comp.ContainerParts.ContainedEntities[0], // TODO: this mispredicts
                frame.Comp.ContainerParts);
            return;
        }

        frame.Comp.PartsProgress = new();
        frame.Comp.PartsRequired = new();
        frame.Comp.TargetMachine = null;

        DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsProgress));
        DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsRequired));
        DirtyField(frame.AsNullable(), nameof(frame.Comp.TargetMachine));
        
        _container.Remove(
            frame.Comp.ContainerBoard.ContainedEntities[0],
            frame.Comp.ContainerBoard);
        _appearance.SetData(frame, NewMachineFrameVisuals.Body, false);
    }

    [SubscribeLocalEvent]
    private void OnFrameCompleteDoAfter(
        Entity<NewMachineFrameComponent> frame,
        ref MachineFrameCompleteDoAfterEvent args)
    {
        if (frame.Comp.TargetMachine == null
            || !ProtoMan.Resolve(frame.Comp.TargetMachine, out _))
            return;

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
        return _tool.UseTool(
            used,
            user,
            frame,
            frame.Comp.CancelTime.Seconds,
            [frame.Comp.CancelTool],
            new MachineFrameCancelDoAfterEvent()
            );
    }

    private bool TryComplete(
        Entity<NewMachineFrameComponent> frame,
        EntityUid used,
        EntityUid user)
    {
        // TODO: progress checks

        return _tool.UseTool(
            used,
            user,
            frame,
            frame.Comp.CompleteTime.Seconds,
            [frame.Comp.CompleteTool],
            new MachineFrameCancelDoAfterEvent()
            );
    }

    private bool TryInsertBoard(
        Entity<NewMachineFrameComponent> frame,
        Entity<NewMachineBoardComponent?> board,
        EntityUid user)
    {
        if (!Resolve(board, ref board.Comp, false))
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
            frame.Comp.PartsRequired = board.Comp.PartsRequired;
            frame.Comp.TargetMachine =
                board.Comp.FrameTypes[frame.Comp.FrameType];

            foreach (var pair in frame.Comp.PartsRequired)
                frame.Comp.PartsProgress.Add(pair.Key, 0);

            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsProgress));
            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsRequired));
            DirtyField(frame.AsNullable(), nameof(frame.Comp.TargetMachine));

            _appearance.SetData(frame, NewMachineFrameVisuals.Body, true);
        }

        return inserted;
    }

    private bool TryInsertPart(
        Entity<NewMachineFrameComponent> frame,
        EntityUid part,
        EntityUid user)
    {
        foreach (var pair in frame.Comp.PartsRequired)
        {
            bool fit = false;

            // stack handling
            // TODO

            // tag handling
            if (HasComp<TagComponent>(part)
                && pair.Value.TagFilter is not null)
                fit = _tag.HasTag(part, pair.Value.TagFilter.Value);


            if (!fit)
                continue;

            if (pair.Value.Amount <= frame.Comp.PartsProgress[pair.Key])
            {
                _popup.PopupCursor(
                    Loc.GetString("machine-frame-part-enough"),
                    user);
                continue;
            }

            _container.Insert(part, frame.Comp.ContainerParts);

            frame.Comp.PartsProgress[pair.Key]++;
            DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsProgress));
            // TODO: interaction audio

            return true;
        }

        return false;
    }

    private bool CheckProgress(Entity<NewMachineFrameComponent> ent)
    {
        throw new Exception("Not implemented"); // TODO
    }
}

[Serializable, NetSerializable]
public sealed partial class MachineFrameCancelDoAfterEvent : SimpleDoAfterEvent;

[Serializable, NetSerializable]
public sealed partial class MachineFrameCompleteDoAfterEvent : SimpleDoAfterEvent;
