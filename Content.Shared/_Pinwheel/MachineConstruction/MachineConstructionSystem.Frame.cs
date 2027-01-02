using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Stacks;
using Content.Shared.Tag;
using Content.Shared.Tools.Systems;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Containers;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>
/// Handles transforming a board & frame into a target machine given the parts,
/// and conversion back into such on destruction.
/// As well as examine text for machine boards.
/// </summary>
/// <seealso cref="NewMachineBoardComponent"/>
/// <seealso cref="NewMachineDestructionComponent"/>
/// <seealso cref="NewMachineFrameComponent"/>
public sealed partial class MachineConstructionSystem : EntitySystem
{
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private SharedAudioSystem      _audio = default!;
    [Dependency] private SharedContainerSystem  _container = default!;
    [Dependency] private SharedDoAfterSystem    _doAfter = default!;
    [Dependency] private INetManager            _net = default!; // band-aid
    [Dependency] private SharedPopupSystem      _popup = default!;
    [Dependency] private SharedStackSystem      _stack = default!;
    [Dependency] private TagSystem              _tag = default!;
    [Dependency] private SharedToolSystem       _tool = default!;

    const string ContainerBoard = (nameof(NewMachineFrameComponent)+"_Board");
    const string ContainerParts = (nameof(NewMachineFrameComponent)+"_Parts");

    [SubscribeLocalEvent]
    private void OnFrameComponentInit(
        Entity<NewMachineFrameComponent> frame,
        ref ComponentInit args)
    {
        frame.Comp.ContainerBoard = _container.EnsureContainer<ContainerSlot>(
            frame, ContainerBoard);
        frame.Comp.ContainerParts = _container.EnsureContainer<Container>(
            frame, ContainerParts);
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

        /* w/ this order you always use the relevant tool before ever inserting it,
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
        Entity<NewMachineFrameComponent> frame,
        ref ExaminedEvent args)
    {
        if (!frame.Comp.HasBoard)
        {
            args.PushMarkup(Loc.GetString("machine-frame-ex-no-board"));
            return;
        }

        var meta = MetaData(frame.Comp.ContainerBoard.ContainedEntities[0]);
        args.PushMarkup(Loc.GetString(
            "machine-frame-ex-held-board",
            ("board", meta.EntityName)),
            priority: 2);

        if (CheckProgress(frame))
        {
            args.PushMarkup(
                Loc.GetString("machine-frame-ready"),
                priority: 1);
            return;
        }

        string parts = $"";

        foreach (var pair in frame.Comp.PartsRequired)
        {
            string part = "";
            int amount =
                (pair.Value.Amount - frame.Comp.PartsProgress[pair.Key]);

            if (pair.Value.ExamineName != null)
                part = Loc.GetString(pair.Value.ExamineName);
            else
            {
                if (ProtoMan.Resolve<EntityPrototype>(
                    (string)pair.Value.DefaultEntity,
                    out var def))
                    part = def.Name;
            }

            if (amount == 0)
                continue;

            parts += $"\n" + Loc.GetString(
                "machine-frame-ex-part",
                ("name", part),
                ("amount", amount));
        }

        args.PushMarkup(Loc.GetString(
            "machine-frame-ex-parts-list",
            ("parts", parts)),
            priority: 1);
    }

    // TODO: prediction
    [SubscribeLocalEvent]
    private void OnFrameCancelDoAfter(
        Entity<NewMachineFrameComponent> frame,
        ref MachineFrameCancelDoAfterEvent args)
    {
        if (!_net.IsServer)
            return; // TODO this should be predicted properly

        if (args.Cancelled)
            return;

        if (frame.Comp.ContainerParts.ContainedEntities.Count != 0)
        {
            _container.Remove(
                frame.Comp.ContainerParts.ContainedEntities[0], // TODO: this mispredicts
                frame.Comp.ContainerParts);
            VerifyProgress(frame);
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

    // TODO: prediction
    [SubscribeLocalEvent]
    private void OnFrameCompleteDoAfter(
        Entity<NewMachineFrameComponent> frame,
        ref MachineFrameCompleteDoAfterEvent args)
    {
        if (!_net.IsServer)
            return; // TODO this should be predicted properly

        if (args.Cancelled)
            return;

        if (frame.Comp.TargetMachine == null
            || !ProtoMan.Resolve(frame.Comp.TargetMachine, out _))
            return;

        ReplaceFrame(frame);
    }

    // TODO: prediction
    private void ReplaceFrame(Entity<NewMachineFrameComponent> frame)
    {
        if (!ProtoMan.Resolve(frame.Comp.TargetMachine, out var _))
            return;

        var xform = Transform(frame);

        // TODO: this runs MapInit on the machine before we can insert the old parts
        var newUid = PredictedSpawnAtPosition(
            frame.Comp.TargetMachine,
            xform.Coordinates);

        if (!TryComp<MachineDestructionComponent>(newUid, out var newComp)
            || newComp.ContainerBoard == null
            || newComp.ContainerParts == null)
            return;

        if (frame.Comp.ContainerBoard.ContainedEntity is not null)
            _container.Insert(
                frame.Comp.ContainerBoard.ContainedEntity.Value,
                newComp.ContainerBoard,
                force: true);

        List<EntityUid> oldParts = new (frame.Comp.ContainerParts.ContainedEntities);

        foreach (var part in oldParts)
            _container.Insert(part, newComp.ContainerParts, force: true);

        QueueDel(frame);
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
        if (!_tool.HasQuality(used, frame.Comp.CompleteTool))
            return false;

        if (!CheckProgress(frame))
        {
            _popup.PopupCursor(
                Loc.GetString("machine-frame-pop-not-finished"),
                user);
            return false;
        }

        return _tool.UseTool(
            used,
            user,
            frame,
            frame.Comp.CompleteTime.Seconds,
            [frame.Comp.CompleteTool],
            new MachineFrameCompleteDoAfterEvent()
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
                Loc.GetString("machine-board-pop-doesnt-fit"),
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

            _audio.PlayPredicted(
                frame.Comp.SoundInsertBoard,
                frame,
                user,
                frame.Comp.SoundInsertBoard.Params);
        }

        return inserted;
    }

    // TODO: prediction
    /// <remarks>This method is too big and too nested for its own good.</remarks>
    private bool TryInsertPart(
        Entity<NewMachineFrameComponent> frame,
        EntityUid part,
        EntityUid user)
    {
        var xform = Transform(frame);

        foreach (var pair in frame.Comp.PartsRequired)
        {
            EntityUid? fit = null;
            int required = pair.Value.Amount - frame.Comp.PartsProgress[pair.Key];

            if (TryComp<StackComponent>(part, out var stack)
                && pair.Value.StackFilter is not null)
            {
                if (stack.StackTypeId == pair.Value.StackFilter)
                {
                    int amount = (required > stack.Count) ?
                        stack.Count :
                        required; // genuinely what the fuck am i doing

                    if (_stack.TrySplit(
                        (part, stack),
                        amount,
                        xform.Coordinates,
                        out var split))
                        fit = split;
                }
            }

            if (HasComp<TagComponent>(part)
                && pair.Value.TagFilter is not null)
                if (_tag.HasTag(part, pair.Value.TagFilter.Value))
                    fit = part;

            if (fit == null)
                continue;

            if (required <= 0)
            {
                _popup.PopupCursor(
                    Loc.GetString("machine-frame-pop-part-enough"),
                    user);
                continue;
            }


            _container.Insert(
                fit.Value,
                frame.Comp.ContainerParts);

            /* TODO: because StackSystem.Split does nothing on the client,
             * the stack insertion logic never runs on the client
             * so either it only plays sounds only on insertion by tag
             * or it dupes audio in a mispredict. that or we do this */
            if (_net.IsServer)
                _audio.PlayPvs(
                    frame.Comp.SoundInsertPart,
                    frame,
                    frame.Comp.SoundInsertPart.Params);

            VerifyProgress(frame);

            return true;
        }

        return false;
    }

    private bool CheckProgress(Entity<NewMachineFrameComponent> frame)
    {
        if (frame.Comp.PartsRequired.Count == 0)
            return true; // always complete if it needs no parts

        bool matched = true;

        foreach (var pair in frame.Comp.PartsRequired)
            if (pair.Value.Amount != frame.Comp.PartsProgress[pair.Key])
                matched = false;

        return matched;
    }

    /// <remarks>Writing this tangibly hurt my self esteem.</remarks>
    private void VerifyProgress(Entity<NewMachineFrameComponent> frame)
    { // TODO: this method is a trainwreck
        Dictionary<string,int> newProgress = new();

        // TODO: AHHHHHHHHHHHH!!!!!!! AHHHHHHHHHHHHHHHHHHHHHHHHHHH!!!!!!!!!
        foreach (var old in frame.Comp.PartsProgress)
            newProgress.Add(old.Key, 0);

        foreach (var part in frame.Comp.ContainerParts.ContainedEntities)
        { // TODO: nested foreach awful
            foreach (var pair in frame.Comp.PartsRequired)
            { // TODO: i hate the amount of nesting here
                if (TryComp<StackComponent>(part, out var stack)
                    && pair.Value.StackFilter is not null)
                    if (stack.StackTypeId == pair.Value.StackFilter)
                    {
                        newProgress[pair.Key] += stack.Count;
                        continue;
                    }

                if (HasComp<TagComponent>(part)
                    && pair.Value.TagFilter is not null)
                    if (_tag.HasTag(part, pair.Value.TagFilter.Value))
                    {
                        newProgress[pair.Key] += 1;
                        continue;
                    }
            }
        }

        frame.Comp.PartsProgress = newProgress;
        DirtyField(frame.AsNullable(), nameof(frame.Comp.PartsProgress));
    }

    /// <summary>Simple check for board presence when spawning from e.g. destruction.</summary>
    public void UpdateFrameVisuals(Entity<NewMachineFrameComponent?> frame)
    {
        if (!Resolve(frame, ref frame.Comp))
            return;

        if (frame.Comp.ContainerBoard.ContainedEntities.Count > 0)
            _appearance.SetData(frame, NewMachineFrameVisuals.Body, true);
    }
}

[Serializable, NetSerializable]
public sealed partial class MachineFrameCancelDoAfterEvent : SimpleDoAfterEvent;

[Serializable, NetSerializable]
public sealed partial class MachineFrameCompleteDoAfterEvent : SimpleDoAfterEvent;
