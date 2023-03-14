using System;
using System.Collections.Generic;
using Server;
using Server.Items;

namespace Server.Mobiles
{
	public class MineForeman : BaseCreature
	{
		[Constructable]
		public MineForeman() : base(AIType.AI_Animal, FightMode.None, 10, 1, 0.2, 0.4 )
		{
			SetSkill(SkillName.Mining, 65.0, 88.0);
			this.Title = "the mine foreman";
			this.Karma = Utility.Random(5000, 10000);
			this.Fame = 500;

			InitStats(Utility.Random(60, 80), Utility.Random(20, 40), Utility.Random(50, 100));

			if (this.Female = Utility.RandomBool())
			{
				this.Body = 0x191;
				this.Name = NameList.RandomName("female");
			}
			else
			{
				this.Body = 0x190;
				this.Name = NameList.RandomName("male");
			}
			AddItem(new Server.Items.FancyShirt(Utility.RandomDyedHue()));
			AddItem(new Server.Items.LongPants(Utility.RandomNeutralHue()));
			AddItem(new Server.Items.ThighBoots(Utility.RandomNeutralHue()));
			if (Utility.RandomBool())
				AddItem(new Server.Items.Lantern());
			else
				AddItem(new Server.Items.Torch());

			SpeechHue = Utility.RandomDyedHue();
		}

		public MineForeman( Serial serial ) : base( serial )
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
