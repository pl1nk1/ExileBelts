using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ExileBelts.Items;

namespace ExileBelts.Common
{
	// Chase uniques drop very rarely from any hostile enemy (0.01% chance)
	public class ChaseUniqueDrops : GlobalNPC
	{
		public const int DropDenominator = 10000;

		public override void ModifyGlobalLoot(GlobalLoot globalLoot)
		{
			ChaseUniqueDropCondition condition = new();
			globalLoot.Add(ItemDropRule.ByCondition(condition, ModContent.ItemType<Headhunter>(), DropDenominator));
			globalLoot.Add(ItemDropRule.ByCondition(condition, ModContent.ItemType<Mageblood>(), DropDenominator));
		}
	}

	public class ChaseUniqueDropCondition : IItemDropRuleCondition
	{
		public bool CanDrop(DropAttemptInfo info)
		{
			NPC npc = info.npc;
			if (npc == null)
				return false;

			return !npc.friendly && npc.lifeMax > 5 && !npc.SpawnedFromStatue;
		}

		public bool CanShowItemDropInUI() => true;

		public string GetConditionDescription() => "Drops rarely from any enemy";
	}
}
