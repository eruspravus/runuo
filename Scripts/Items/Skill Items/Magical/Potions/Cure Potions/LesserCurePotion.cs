using System;
using Server;

namespace Server.Items
{
	public class LesserCurePotion : BaseCurePotion
	{
		private static CureLevelInfo[] m_LevelInfo = new CureLevelInfo[]
			{
				new CureLevelInfo( Poison.Lesser,  0.100 ), // 75% chance to cure lesser poison
				new CureLevelInfo( Poison.Regular, 0.75 ), // 50% chance to cure regular poison
				new CureLevelInfo( Poison.Greater, 0.25 )  // 15% chance to cure greater poison
			};

		public override CureLevelInfo[] LevelInfo{ get{ return m_LevelInfo; } }
		public override double Delay { get { return 1; } }

		[Constructable]
		public LesserCurePotion() : base( PotionEffect.CureLesser )
		{
		}

		public LesserCurePotion( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( (int) 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
		}
	}
}
