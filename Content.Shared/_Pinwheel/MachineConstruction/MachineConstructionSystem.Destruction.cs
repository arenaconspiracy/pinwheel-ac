using Content.Shared.DoAfter;
using Content.Shared.Interaction;
using Content.Shared.Tools.Systems;
using Content.Shared.Destructible;
using Content.Shared.Wires;
using Robust.Shared.Containers;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <inheritdoc/>
public sealed partial class MachineConstructionSystem
{
    [Dependency] private SharedWiresSystem _wires = default!;

    [SubscribeLocalEvent]
    private void OnMachineComponentInit(
        Entity<MachineDestructionComponent> machine,
        ref ComponentInit args)
    {
        machine.Comp.ContainerBoard = _container.EnsureContainer<ContainerSlot>(
            machine, ContainerBoard);
        machine.Comp.ContainerParts = _container.EnsureContainer<Container>(
            machine, ContainerParts);
    }

    [SubscribeLocalEvent]
    private void OnMachineMapInit(
        Entity<MachineDestructionComponent> machine,
        ref MapInitEvent args)
    {
        if (machine.Comp.HasBoard)
            return;

        var boardUid = Spawn(machine.Comp.UsedBoard);

        if (!TryComp<NewMachineBoardComponent>(boardUid, out var boardComp))
            return;

        HashSet<EntityUid> parts = new();

        foreach (var pair in boardComp.PartsRequired)
            for (var i = 0; i < pair.Value.Amount; i++)
                parts.Add((Spawn(pair.Value.DefaultEntity)));

        foreach (var part in parts)
            _container.Insert(part, machine.Comp.ContainerParts);

        _stack.MergeStacks(ref parts);
        _container.Insert(boardUid, machine.Comp.ContainerBoard);
    }

    [SubscribeLocalEvent(before: [typeof(SharedDestructibleSystem)])]
    private void OnMachineDestroyed(
        Entity<MachineDestructionComponent> machine,
        ref DestructionEventArgs args)
    {
        var xform = Transform(machine);

        _audio.PlayPvs(
            machine.Comp.SoundDestroy,
            xform.Coordinates,
            machine.Comp.SoundDestroy.Params);

        ReplaceMachine(machine);
    }

    [SubscribeLocalEvent]
    private void OnMachineInteractUsing(
        Entity<MachineDestructionComponent> machine,
        ref InteractUsingEvent args)
    {
        if (!_wires.IsPanelOpen(machine.Owner))
            return;

        args.Handled = _tool.UseTool(
            args.Used,
            args.User,
            machine,
            machine.Comp.DeconstructTime.Seconds,
            [machine.Comp.DeconstructTool],
            new MachineDeconstructionEvent());
    }

    [SubscribeLocalEvent]
    private void OnMachineDeconstruction(
        Entity<MachineDestructionComponent> machine,
        ref MachineDeconstructionEvent args)
    => ReplaceMachine(machine);

    // TODO: prediction
    /// <remarks>Copypasted from the frame method. I couldn't make it polymorphic.</remarks>
    private void ReplaceMachine(Entity<MachineDestructionComponent> machine)
    {
        if (!ProtoMan.Resolve(machine.Comp.UsedFrame, out var _))
            return;

        var xform = Transform(machine);

        var newUid = PredictedSpawnAtPosition(
            machine.Comp.UsedFrame,
            xform.Coordinates);

        if (!TryComp<NewMachineFrameComponent>(newUid, out var newComp)
            || newComp.ContainerBoard == null
            || newComp.ContainerParts == null)
            return;

        if (machine.Comp.ContainerBoard.ContainedEntity is not null)
            _container.Insert(
                machine.Comp.ContainerBoard.ContainedEntity.Value,
                newComp.ContainerBoard,
                force: true);

        List<EntityUid> oldParts = new (machine.Comp.ContainerParts.ContainedEntities);

        foreach (var part in oldParts)
            _container.Insert(part, newComp.ContainerParts, force: true);

        UpdateFrameVisuals(newUid);
        QueueDel(machine);
    }
}

[Serializable, NetSerializable]
public sealed partial class MachineDeconstructionEvent : SimpleDoAfterEvent;
