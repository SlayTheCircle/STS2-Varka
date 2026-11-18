namespace VarkaMod.Content.Mechanics;

internal static class VarkaHealing
{
    public static async Task Notify(Creature creature, int amount)
    {
        if (amount <= 0 || creature.Player is not { } player || creature.CombatState is not { } combat || !CombatManager.Instance.IsInProgress) return;
        var record = creature.GetPower<VarkaBattleRecordPower>();
        if (record is null) return;
        bool first = record.RecordHealing();
        var listeners = creature.Powers.Cast<AbstractModel>().Concat(player.PlayerCombatState!.AllCards)
            .OfType<IVarkaHealingListener>().ToArray();
        if (MegaCrit.Sts2.Core.Context.LocalContext.NetId is { } localId)
        {
            // Heal has no choice context. Assign the complete dispatch task so a
            // drawn card can resume through a synchronized hook action after a choice.
            var context = new HookPlayerChoiceContext(record, localId, combat,
                MegaCrit.Sts2.Core.Entities.Multiplayer.GameActionType.Combat);
            Task task = Dispatch(context, listeners, player, amount, first);
            if (await context.AssignTaskAndWaitForPauseOrCompletion(task)) await task;
        }
        else await Dispatch(new BlockingPlayerChoiceContext(), listeners, player, amount, first);
    }

    private static async Task Dispatch(PlayerChoiceContext context, IVarkaHealingListener[] listeners, Player player, int amount, bool first)
    {
        foreach (var listener in listeners)
        {
            var model = (AbstractModel)listener;
            context.PushModel(model);
            await listener.AfterVarkaHealing(context, player, amount, first);
            context.PopModel(model);
            model.InvokeExecutionFinished();
        }
    }
}
