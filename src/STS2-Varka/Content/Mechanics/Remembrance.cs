namespace VarkaMod.Content.Mechanics;

public enum MemoryKind { None, Fiery, Gentle, Swift, Chilly }

public static class Remembrance
{
    public static MemoryKind Current(Player player) => player.Creature.Powers.OfType<RemembrancePower>().FirstOrDefault()?.Kind ?? MemoryKind.None;

    public static async Task<bool> Enter(PlayerChoiceContext context, Player player, MemoryKind kind, CardModel? source)
    {
        MemoryKind previous = Current(player);
        if (previous == kind) return false;
        foreach (RemembrancePower old in player.Creature.Powers.OfType<RemembrancePower>().ToArray())
            await PowerCmd.Remove(old);
        switch (kind)
        {
            case MemoryKind.Fiery: await PowerCmd.Apply<FieryMemoryPower>(context, player.Creature, 1, player.Creature, source); break;
            case MemoryKind.Gentle: await PowerCmd.Apply<GentleMemoryPower>(context, player.Creature, 1, player.Creature, source); break;
            case MemoryKind.Swift: await PowerCmd.Apply<SwiftMemoryPower>(context, player.Creature, 1, player.Creature, source); break;
            case MemoryKind.Chilly: await PowerCmd.Apply<ChillyMemoryPower>(context, player.Creature, 1, player.Creature, source); break;
        }
        player.Creature.GetPower<VarkaBattleRecordPower>()?.RecordMemoryChange();
        var listeners = player.Creature.Powers.Cast<AbstractModel>().Concat(player.Relics).OfType<IRemembranceListener>().ToArray();
        foreach (var listener in listeners) await listener.AfterMemoryChanged(context, player, previous, kind);
        return true;
    }

    public static MemoryKind Random(Player player) => (MemoryKind)(1 + player.RunState.Rng.CombatCardGeneration.NextInt(4));

    public static async Task ChooseOther(PlayerChoiceContext context, Player player, CardModel source)
    {
        MemoryKind current = Current(player);
        if (current == MemoryKind.None) { await Enter(context, player, Random(player), source); return; }
        var combat = player.Creature.CombatState!;
        CardModel[] all = CreateTokens(combat, player);
        var options = all.Where(c => TokenKind(c) != current).ToArray();
        var chosen = await CardSelectCmd.FromChooseACardScreen(context, options, player);
        if (chosen is not null) await Enter(context, player, TokenKind(chosen), source);
    }

    private static MemoryKind TokenKind(CardModel card) => card switch
    {
        FieryMemory => MemoryKind.Fiery, GentleMemory => MemoryKind.Gentle,
        SwiftMemory => MemoryKind.Swift, ChillyMemory => MemoryKind.Chilly, _ => MemoryKind.None
    };

    /// <summary>执行一次正面有效载荷，不切换思念；附着实例另行负责自己的来源账本。</summary>
    public static async Task ApplyPositiveEffect(PlayerChoiceContext context, Player player, MemoryKind kind, CardModel? source)
    {
        switch (kind)
        {
            case MemoryKind.Fiery: await PowerCmd.Apply<StrengthPower>(context, player.Creature, 3, player.Creature, source); break;
            case MemoryKind.Gentle: await CreatureCmd.Heal(player.Creature, 1); break;
            case MemoryKind.Swift: await PlayerCmd.GainEnergy(1, player); break;
            case MemoryKind.Chilly: await CreatureCmd.GainBlock(player.Creature, 5, ValueProp.Unpowered, null); break;
        }
    }

    public static async Task ChoosePositiveEffect(PlayerChoiceContext context, Player player, MemoryKind previous)
    {
        if (previous == MemoryKind.None || player.Creature.CombatState is not { } combat) return;
        CardModel[] options = CreateTokens(combat, player).Where(c => TokenKind(c) != previous).ToArray();
        CardModel? choice = (await CardSelectCmd.FromSimpleGrid(context, options, player,
            new CardSelectorPrefs(new LocString("card_selection", "STS2_VARKA_CHOOSE_REMEMBRANCE_EFFECT"), 1))).FirstOrDefault();
        if (choice is not null) await ApplyPositiveEffect(context, player, TokenKind(choice), null);
    }

    public static async Task ChooseToken(PlayerChoiceContext context, Player player, int count)
    {
        if (player.Creature.CombatState is not { } combat) return;
        CardModel[] all = CreateTokens(combat, player);
        // Starter offers two distinct, seeded options; refinement offers all four.
#if MOD_GAME_0113_0
        if (count < all.Length) all = all.ToList().UnstableShuffle(player.RunState.Rng.CombatCardGeneration).ToArray();
#else
        if (count < all.Length) player.RunState.Rng.CombatCardGeneration.Shuffle(all);
#endif
        CardModel[] options = count == 4 ? all : all.Take(count).ToArray();
        // The vanilla choose-a-card screen rejects more than three cards (Charlotte's
        // seven-news-card fix uses this same grid path).
        CardModel? choice = options.Length <= 3
            ? await CardSelectCmd.FromChooseACardScreen(context, options, player)
            : (await CardSelectCmd.FromSimpleGrid(context, options, player,
                new CardSelectorPrefs(new LocString("card_selection", "STS2_VARKA_CHOOSE_REMEMBRANCE"), 1))).FirstOrDefault();
        if (choice is not null) await CardPileCmd.AddGeneratedCardToCombat(choice, PileType.Hand, player);
    }

    private static CardModel[] CreateTokens(ICombatState combat, Player player) => new CardModel[]
    {
        combat.CreateCard<FieryMemory>(player), combat.CreateCard<GentleMemory>(player),
        combat.CreateCard<SwiftMemory>(player), combat.CreateCard<ChillyMemory>(player)
    };
}
