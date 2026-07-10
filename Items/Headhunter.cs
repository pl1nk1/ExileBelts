using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExileBelts.Common;

namespace ExileBelts.Items
{
	public class Headhunter : ChaseUniqueItem
	{
		// Blood red, for the soul-drinking gem
		public override Color ThemeColor => new(255, 120, 90);

		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 33;
			Item.accessory = true;
			Item.defense = 4;
			Item.rare = ModContent.RarityType<ChaseUniqueRarity>();
			Item.value = Item.sellPrice(gold: 50);
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			base.ModifyTooltips(tooltips);

			ChaseUniquesConfig config = ModContent.GetInstance<ChaseUniquesConfig>();
			foreach (TooltipLine line in tooltips)
			{
				line.Text = line.Text
					.Replace("{damage}", config.DamagePerStack.ToString("0.##"))
					.Replace("{speed}", config.AttackSpeedPerStack.ToString("0.##"))
					.Replace("{size}", config.WeaponSizePerStack.ToString("0.##"))
					.Replace("{maxstacks}", config.MaxStacks.ToString());
			}
		}

		public override void UpdateChaseUnique(Player player, bool hideVisual)
		{
			ExileBeltsPlayer modPlayer = player.GetModPlayer<ExileBeltsPlayer>();
			modPlayer.headhunter = true;
			modPlayer.showSkull = !hideVisual;
		}
	}
}
