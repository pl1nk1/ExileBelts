using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace ExileBelts.Common
{
	public class ChaseUniquesConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		[Header("Headhunter")]

		[DefaultValue(0.5f)]
		[Range(0f, 5f)]
		[Increment(0.05f)]
		public float DamagePerStack { get; set; }

		[DefaultValue(0.5f)]
		[Range(0f, 5f)]
		[Increment(0.05f)]
		public float AttackSpeedPerStack { get; set; }

		[DefaultValue(2f)]
		[Range(0f, 10f)]
		[Increment(0.25f)]
		public float WeaponSizePerStack { get; set; }

		[DefaultValue(100)]
		[Range(1, 1000)]
		public int MaxStacks { get; set; }

		[Header("Mageblood")]

		[DefaultValue(4)]
		[Range(1, 10)]
		public int MaxPotions { get; set; }
	}
}
