using Terraria;
using Terraria.ModLoader;
using ExileBelts.Common;

namespace ExileBelts.Buffs
{
	public class SoulEater : ModBuff
	{
		public override void SetStaticDefaults()
		{
			Main.buffNoSave[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex)
		{
			ChaseUniquesConfig config = ModContent.GetInstance<ChaseUniquesConfig>();
			int stacks = player.GetModPlayer<ExileBeltsPlayer>().soulEaterStacks;
			player.GetDamage(DamageClass.Generic) += config.DamagePerStack / 100f * stacks;
			// Attack speed and weapon size are applied in SoulEaterGlobalItem,
			// via use time so the speed works for every weapon class
		}

		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
		{
			ChaseUniquesConfig config = ModContent.GetInstance<ChaseUniquesConfig>();
			int stacks = Main.LocalPlayer.GetModPlayer<ExileBeltsPlayer>().soulEaterStacks;
			buffName = $"{buffName} ({stacks})";
			tip = $"{config.DamagePerStack / 100f * stacks:0.#%} increased damage\n{config.AttackSpeedPerStack / 100f * stacks:0.#%} increased attack speed\n{config.WeaponSizePerStack / 100f * stacks:0.#%} increased melee weapon size";
		}
	}
}
