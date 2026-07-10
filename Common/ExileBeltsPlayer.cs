using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExileBelts.Buffs;

namespace ExileBelts.Common
{
	public class ExileBeltsPlayer : ModPlayer
	{
		// Stacks fade if no new stack is gained for 20 seconds
		private const int StackDuration = 20 * 60;
		// Hitting a boss grants at most one stack per 1.5 seconds
		private const int BossHitCooldownTicks = 90;

		public bool headhunter;
		public bool showSkull;
		public bool chaseUniqueActive;
		public int soulEaterStacks;

		private int bossHitCooldown;

		public override void ResetEffects()
		{
			headhunter = false;
			showSkull = false;
			chaseUniqueActive = false;
		}

		public override void PostUpdateEquips()
		{
			// Stack gain/decay is owned by the local player; remote players'
			// stacks arrive via sync packets instead
			if (Main.netMode != NetmodeID.Server && Player.whoAmI != Main.myPlayer)
				return;

			if (bossHitCooldown > 0)
				bossHitCooldown--;

			if (soulEaterStacks <= 0)
				return;

			// Follow a lowered config cap
			int maxStacks = ModContent.GetInstance<ChaseUniquesConfig>().MaxStacks;
			if (soulEaterStacks > maxStacks)
				soulEaterStacks = maxStacks;

			if (!headhunter)
			{
				// Belt removed: souls escape immediately
				soulEaterStacks = 0;
				int buffIndex = Player.FindBuffIndex(ModContent.BuffType<SoulEater>());
				if (buffIndex >= 0)
					Player.DelBuff(buffIndex);
			}
			else if (!Player.HasBuff(ModContent.BuffType<SoulEater>()))
			{
				// Buff timed out without a refresh
				soulEaterStacks = 0;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (!headhunter || target.friendly || target.SpawnedFromStatue)
				return;

			// Killing blows always grant a stack (lifeMax gate excludes critters)
			if (target.life <= 0 && target.lifeMax > 5)
			{
				GainStack();
			}
			else if (target.boss && bossHitCooldown <= 0)
			{
				// Bosses feed the belt slowly - one stack per 1.5 seconds
				bossHitCooldown = BossHitCooldownTicks;
				GainStack();
			}
		}

		private void GainStack()
		{
			soulEaterStacks = Math.Min(soulEaterStacks + 1, ModContent.GetInstance<ChaseUniquesConfig>().MaxStacks);
			Player.AddBuff(ModContent.BuffType<SoulEater>(), StackDuration);
		}

		internal void SyncStacks(int toWho, int fromWho)
		{
			ModPacket packet = Mod.GetPacket();
			packet.Write((byte)Player.whoAmI);
			packet.Write(soulEaterStacks);
			packet.Send(toWho, fromWho);
		}

		public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
		{
			SyncStacks(toWho, fromWho);
		}

		public override void CopyClientState(ModPlayer targetCopy)
		{
			((ExileBeltsPlayer)targetCopy).soulEaterStacks = soulEaterStacks;
		}

		public override void SendClientChanges(ModPlayer clientPlayer)
		{
			if (((ExileBeltsPlayer)clientPlayer).soulEaterStacks != soulEaterStacks)
				SyncStacks(toWho: -1, fromWho: Main.myPlayer);
		}
	}
}
