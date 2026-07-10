using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExileBelts.Common;

namespace ExileBelts
{
	public class ExileBelts : Mod
	{
		// Soul Eater stack sync: [byte playerIndex][int stacks]
		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			byte playerIndex = reader.ReadByte();
			int stacks = reader.ReadInt32();

			// Never trust the client-claimed index on the server
			if (Main.netMode == NetmodeID.Server)
				playerIndex = (byte)whoAmI;

			ExileBeltsPlayer modPlayer = Main.player[playerIndex].GetModPlayer<ExileBeltsPlayer>();
			modPlayer.soulEaterStacks = stacks;

			// Relay to the other clients
			if (Main.netMode == NetmodeID.Server)
				modPlayer.SyncStacks(toWho: -1, fromWho: whoAmI);
		}
	}
}
