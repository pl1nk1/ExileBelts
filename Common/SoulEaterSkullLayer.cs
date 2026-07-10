using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ExileBelts.Common
{
	// Floating skull above the player that escalates with Soul Eater stacks.
	// Hidden via the Headhunter's accessory visibility toggle.
	public class SoulEaterSkullLayer : PlayerDrawLayer
	{
		public const float SkullScale = 1f;
		public const float HoverOffset = -46f;
		private const int SkullStages = 7;
		private const int AnimationFps = 8;

		// Frames per stage; animated stages are horizontal strips
		private static readonly int[] StageFrames = { 1, 1, 1, 1, 1, 8, 8 };

		public static float HoverBob => (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) * 2f;

		// Stage 0 is the bare skull at 0 souls; the final engulfed stage is
		// reserved for max stacks, with stages 1-5 spread evenly across the
		// climb (roughly 20-stack bands)
		public static int StageForStacks(int stacks)
		{
			int maxStacks = ModContent.GetInstance<ChaseUniquesConfig>().MaxStacks;
			if (stacks <= 0)
				return 0;
			if (stacks >= maxStacks)
				return SkullStages - 1;
			return 1 + Math.Min(SkullStages - 3, (stacks - 1) * (SkullStages - 2) / Math.Max(1, maxStacks - 1));
		}

		public override Position GetDefaultPosition() => PlayerDrawLayers.AfterLastVanillaLayer;

		public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
		{
			ExileBeltsPlayer modPlayer = drawInfo.drawPlayer.GetModPlayer<ExileBeltsPlayer>();
			return modPlayer.headhunter && modPlayer.showSkull && !drawInfo.drawPlayer.dead;
		}

		protected override void Draw(ref PlayerDrawSet drawInfo)
		{
			if (drawInfo.shadow != 0f)
				return;

			Player player = drawInfo.drawPlayer;
			int stage = StageForStacks(player.GetModPlayer<ExileBeltsPlayer>().soulEaterStacks);
			Texture2D skull = ModContent.Request<Texture2D>($"ExileBelts/Assets/SoulEaterSkull{stage}", AssetRequestMode.ImmediateLoad).Value;

			Vector2 center = player.Top + new Vector2(0f, HoverOffset + HoverBob) - Main.screenPosition;
			center = new Vector2((int)center.X, (int)center.Y);

			int frames = StageFrames[stage];
			int frameWidth = skull.Width / frames;
			int frame = frames > 1 ? (int)(Main.GlobalTimeWrappedHourly * AnimationFps) % frames : 0;
			Rectangle source = new(frame * frameWidth, 0, frameWidth, skull.Height);

			drawInfo.DrawDataCache.Add(new DrawData(
				skull, center, source, Color.White, 0f, new Vector2(frameWidth, skull.Height) / 2f, SkullScale, SpriteEffects.None, 0));
		}
	}
}
