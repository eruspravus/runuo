using Server.Guilds;
using Server.Mobiles;
using Server.Multis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Engines.CastleSiege
{
	public abstract class TownCastle : BaseHouse
	{
		private Guild owner;
		//public new Mobile Owner { get { return this.OwningGuild.Leader; } }
		public Guild OwningGuild
		{
			get { return owner; }
			set
			{
				owner = value;
			}
		}
		protected TownCastle(Serial serial) : base(serial)
		{
		}

		protected TownCastle(Guild startingGuild) : base(73, startingGuild.Leader, 999, 99)
		{
			owner = startingGuild;
		}

		internal void OnChallengeAccepted(PlayerMobile m_From)
		{
			throw new NotImplementedException();
		}
		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write((int)1);//version
			writer.Write(OwningGuild.Id);
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			int version = reader.ReadInt();
			if (version >= 1)
			{
				int guildId = reader.ReadInt();
				OwningGuild = (Guild)Guild.Find(guildId);
			}
		}
	}
	public class BlackthornCastle : TownCastle
	{
		private Point3D baseBanLocation = new Point3D(1, 14, 0);
		private Rectangle2D[] area = new Rectangle2D[] { new Rectangle2D(-13, -4, 28, 18), new Rectangle2D(-3, -14, 17, 10) , new Rectangle2D(6, 14, 7, 3) };

		public override Rectangle2D[] Area { get { return area; } }
		public override Point3D BaseBanLocation { get { return baseBanLocation; } }

		public BlackthornCastle(Guild startingGuild) : base(startingGuild)
		{
			uint keyValue = CreateKeys(startingGuild.Leader);

			AddSouthDoors(-2, 13, 7, keyValue);
			AddSouthDoors(9, 13, 47, keyValue);

			SetSign(1, 14, 12);
		}

		public BlackthornCastle(Serial serial) : base(serial)
		{
		}
	}
}
