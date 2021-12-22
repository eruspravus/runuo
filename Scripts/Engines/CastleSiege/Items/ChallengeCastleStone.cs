using Server.Guilds;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Engines.CastleSiege
{
	public class ChallengeCastleStone : Item
	{
		private TownCastle castle;

		[Constructable]
		public ChallengeCastleStone() : this(null)
		{
		}

		[Constructable]
		public ChallengeCastleStone(TownCastle owningCastle) : base(0xEDC)
		{
			Movable = false;
			Castle = owningCastle;
		}

		public TownCastle Castle
		{
			get { return castle; }
			set
			{
				castle = value;
			}
		}

		public override void OnDoubleClick(Mobile from)
		{
			if (castle == null)
				return;

			if (!from.InRange(GetWorldLocation(), 2))
			{
				from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
			}
			else if (from.HasGump(typeof(ChallengeCastleGump))) // FactionGump.Exists(from))
			{
				//from.SendLocalizedMessage(1042160); // You already have a faction menu open.
				from.SendMessage("You already have a castle menu open.");
			}
			else if (from is PlayerMobile)
			{
				Guild guild = from.Guild as Guild;
				if (guild == null)
				{
					from.SendMessage("You need to be in a guild too challenge.");
				}
				else if (guild.Leader.Serial != from.Serial)
				{
					from.SendMessage("You need to be the guild leader to challenge.");
				}
				else
				{
					from.SendGump(new ChallengeCastleGump((PlayerMobile)from, castle));
				}
			}
		}
	}
}
