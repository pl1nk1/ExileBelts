using Terraria;
using Terraria.ModLoader;
using ExileBelts.Buffs;

namespace ExileBelts.Common
{
	public class SoulEaterGlobalItem : GlobalItem
	{
		public override void ModifyItemScale(Item item, Player player, ref float scale)
		{
			int stacks = player.GetModPlayer<ExileBeltsPlayer>().soulEaterStacks;
			if (stacks > 0)
				scale *= 1f + ModContent.GetInstance<ChaseUniquesConfig>().WeaponSizePerStack / 100f * stacks;
		}

		// The vanilla attack speed stat only affects melee-style weapons, so
		// Soul Eater scales use time instead - that reaches every weapon class.
		private static float AttackSpeedMultiplier(Item item, Player player)
		{
			if (item.damage <= 0)
				return 1f;

			int stacks = player.GetModPlayer<ExileBeltsPlayer>().soulEaterStacks;
			if (stacks <= 0)
				return 1f;

			return 1f / (1f + ModContent.GetInstance<ChaseUniquesConfig>().AttackSpeedPerStack / 100f * stacks);
		}

		public override float UseTimeMultiplier(Item item, Player player) =>
			AttackSpeedMultiplier(item, player);

		public override float UseAnimationMultiplier(Item item, Player player) =>
			AttackSpeedMultiplier(item, player);
	}
}
