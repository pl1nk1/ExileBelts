using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ExileBelts.Common;

namespace ExileBelts.Items
{
	// Only one Chase Unique accessory may be equipped at a time
	public abstract class ChaseUniqueItem : ModItem
	{
		private static readonly Color FlavorColor = new(170, 160, 150);

		// Accent color for the item's effect description lines
		public virtual Color ThemeColor => new(255, 170, 60);

		public sealed override void UpdateAccessory(Player player, bool hideVisual)
		{
			ExileBeltsPlayer modPlayer = player.GetModPlayer<ExileBeltsPlayer>();
			if (modPlayer.chaseUniqueActive)
				return;

			modPlayer.chaseUniqueActive = true;
			UpdateChaseUnique(player, hideVisual);
		}

		public abstract void UpdateChaseUnique(Player player, bool hideVisual);

		public override bool CanEquipAccessory(Player player, int slot, bool modded)
		{
			// Vanity accessory slots (armor[13+]) never conflict, so a spare
			// belt can sit in vanity for quick swapping
			if (!modded && slot >= 13)
				return true;

			// Only one Chase Unique may occupy the functional accessory
			// slots (armor[3..9]); vanity slots don't count
			for (int i = 3; i < 10; i++)
			{
				if (!modded && i == slot)
					continue;
				if (player.armor[i].ModItem is ChaseUniqueItem && player.armor[i].type != Item.type)
					return false;
			}
			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			foreach (TooltipLine line in tooltips)
			{
				if (line.Mod != "Terraria" || !line.Name.StartsWith("Tooltip"))
					continue;

				line.OverrideColor = line.Text.StartsWith('"') ? FlavorColor : ThemeColor;
			}

			TooltipLine limit = new(Mod, "ChaseUniqueLimit", Language.GetTextValue("Mods.ExileBelts.ChaseUniqueLimit"))
			{
				OverrideColor = new Color(255, 140, 40)
			};

			int index = tooltips.FindIndex(line => line.Mod == "Terraria" && line.Name == "Tooltip0");
			if (index >= 0)
				tooltips.Insert(index, limit);
			else
				tooltips.Add(limit);
		}
	}
}
