using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ExileBelts.Common;

namespace ExileBelts.Items
{
	public class Mageblood : ChaseUniqueItem
	{
		private static int MaxSockets => ModContent.GetInstance<ChaseUniquesConfig>().MaxPotions;

		// Arcane blue, for the bottled magic
		public override Color ThemeColor => new(130, 190, 255);

		// Item types of the socketed potions
		public List<int> socketedPotions = new();

		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ModContent.RarityType<ChaseUniqueRarity>();
			Item.value = Item.sellPrice(gold: 50);
		}

		public override void UpdateChaseUnique(Player player, bool hideVisual)
		{
			foreach (int itemType in socketedPotions)
				ApplyPotionEffect(player, ContentSamples.ItemsByType[itemType].buffType);
		}

		// Common stat potions are applied as raw stats so they stack with
		// drinking the same potion. Anything without a mapping falls back to
		// keeping its buff active (which cannot stack with itself).
		private static void ApplyPotionEffect(Player player, int buffType)
		{
			switch (buffType)
			{
				case BuffID.Ironskin: player.statDefense += 8; break;
				case BuffID.Swiftness: player.moveSpeed += 0.25f; break;
				case BuffID.Regeneration: player.lifeRegen += 4; break;
				case BuffID.Rage: player.GetCritChance(DamageClass.Generic) += 10f; break;
				case BuffID.Wrath: player.GetDamage(DamageClass.Generic) += 0.10f; break;
				case BuffID.MagicPower: player.GetDamage(DamageClass.Magic) += 0.20f; break;
				case BuffID.Archery: player.arrowDamage += 0.10f; break;
				case BuffID.Endurance: player.endurance += 0.10f; break;
				case BuffID.Lifeforce: player.statLifeMax2 += player.statLifeMax / 5; break;
				case BuffID.Thorns: player.thorns += 1f; break;
				case BuffID.ManaRegeneration: player.manaRegenBuff = true; break;
				case BuffID.AmmoReservation: player.ammoCost80 = true; break;
				// Additive stats that would otherwise be lost to the buff
				// fallback, so they stack with drinking the same potion
				case BuffID.Summoning: player.maxMinions += 1; break;
				case BuffID.Titan: player.GetKnockback(DamageClass.Generic) += 0.4f; break;
				case BuffID.Calm: player.aggro -= 400; break;
				case BuffID.Mining: player.pickSpeed -= 0.25f; break;
				case BuffID.Sharpened: player.GetArmorPenetration(DamageClass.Melee) += 12f; break;
				default: player.AddBuff(buffType, 5 * 60, quiet: true); break;
			}
		}

		private static bool IsSocketablePotion(Item item) =>
			!item.IsAir && item.consumable && item.buffType > 0;

		public override bool CanRightClick() => IsSocketablePotion(Main.mouseItem);

		// Right-clicking must never consume the belt itself
		public override bool ConsumeItem(Player player) => false;

		public override void RightClick(Player player)
		{
			Item potion = Main.mouseItem;
			int buffType = potion.buffType;

			// Same potion already socketed: unsocket it and give it back
			int existing = socketedPotions.FindIndex(t => ContentSamples.ItemsByType[t].buffType == buffType);
			if (existing >= 0)
			{
				int refundType = socketedPotions[existing];
				socketedPotions.RemoveAt(existing);
				player.QuickSpawnItem(player.GetSource_FromThis(), refundType);
				SoundEngine.PlaySound(SoundID.Unlock);
				Main.NewText($"Unsocketed {Lang.GetItemNameValue(refundType)} from the Mageblood.", 180, 180, 255);
				return;
			}

			if (socketedPotions.Count >= MaxSockets)
			{
				Main.NewText($"The Mageblood already holds {MaxSockets} potions.", 255, 120, 120);
				return;
			}

			socketedPotions.Add(potion.type);
			potion.stack--;
			if (potion.stack <= 0)
				potion.TurnToAir();
			SoundEngine.PlaySound(SoundID.Grab);
			Main.NewText($"Socketed {Lang.GetItemNameValue(socketedPotions[^1])} into the Mageblood.", 140, 220, 255);
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			base.ModifyTooltips(tooltips);

			foreach (TooltipLine line in tooltips)
				line.Text = line.Text.Replace("{maxpotions}", MaxSockets.ToString());

			if (socketedPotions.Count == 0)
			{
				tooltips.Add(new TooltipLine(Mod, "MagebloodEmpty", "No potions socketed")
				{
					OverrideColor = new Color(150, 150, 150)
				});
				return;
			}

			for (int i = 0; i < socketedPotions.Count; i++)
			{
				// [i:type] renders the potion's sprite inline in the tooltip
				tooltips.Add(new TooltipLine(Mod, "MagebloodSocket" + i, $"[i:{socketedPotions[i]}] {Lang.GetItemNameValue(socketedPotions[i])}")
				{
					OverrideColor = new Color(140, 200, 255)
				});
			}
		}

		public override ModItem Clone(Item newEntity)
		{
			Mageblood clone = (Mageblood)base.Clone(newEntity);
			clone.socketedPotions = new List<int>(socketedPotions);
			return clone;
		}

		public override void SaveData(TagCompound tag)
		{
			tag["socketedPotions"] = socketedPotions;
		}

		public override void LoadData(TagCompound tag)
		{
			socketedPotions = new List<int>(tag.GetList<int>("socketedPotions"));
		}

		public override void NetSend(BinaryWriter writer)
		{
			writer.Write((byte)socketedPotions.Count);
			foreach (int type in socketedPotions)
				writer.Write(type);
		}

		public override void NetReceive(BinaryReader reader)
		{
			int count = reader.ReadByte();
			socketedPotions.Clear();
			for (int i = 0; i < count; i++)
				socketedPotions.Add(reader.ReadInt32());
		}
	}
}
