using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Mobiles.Duels
{
	public class CombatDummy : BaseCreature
	{
		[Constructable]
		public CombatDummy(AIType iAI, FightMode iFightMode, int iRangePerception, int iRangeFight, double dActiveSpeed, double dPassiveSpeed) : base(iAI, iFightMode, iRangePerception, iRangeFight, dActiveSpeed, dPassiveSpeed)
		{
			this.Body = 400 + Utility.Random(2);
			this.Hue = Utility.RandomSkinHue();

			this.Name = "a combat dummy";
			this.Str = 90;
			this.Dex = 35;
			this.Int = 100;

			Utility.AssignRandomHair(this);

			this.Skills[SkillName.MagicResist].Base = 100;
		}
		public CombatDummy(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0); // version
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
		}

		public override bool IsEnemy(Mobile m)
		{
			return true;
			//return base.IsEnemy(m);
		}

		public override bool OnBeforeDeath()
		{
			this.Say("Lethal");
			this.Hits = this.HitsMax;
			return false;

			//return base.OnBeforeDeath();
		}
	}
}
