using System;
using System.Collections.Generic;
using Server;
using Server.Items;

namespace Server.Mobiles
{
	public class Miner : BaseCreature
	{
		[Constructable]
		public Miner() : base(AIType.AI_NPC_Animated, FightMode.None, 10, 1, 0.2, 0.4 )
		{
			SetSkill(SkillName.Mining, 65.0, 88.0);
			this.Title = "the miner";
			this.Karma = Utility.Random(500, 5000);
			this.Fame = 0;
			AnimatedNPCAI ai = ((AnimatedNPCAI)this.AIObject);
			ai.AnimationAction = 11;
			ai.AnimationDelayMin = 6000;
			ai.AnimationDelayMax = 20000;

			InitStats(Utility.Random(80, 100), Utility.Random(20, 60), Utility.Random(10, 40));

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
			AddItem(new Server.Items.Pickaxe());
			SpeechHue = Utility.RandomDyedHue();
		}

		public Miner( Serial serial ) : base( serial )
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
