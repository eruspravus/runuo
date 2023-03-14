using System;
using Server;
using Server.Items;
using EDI = Server.Mobiles.EscortDestinationInfo;

namespace Server.Mobiles
{
	public class Bondsman : BaseEscortable
	{
		[Constructable]
		public Bondsman()
		{
			Title = "the bondsman";

			SetSkill( SkillName.Tracking, 80.0, 100.0 );
			SetSkill( SkillName.Swords, 80.0, 100.0 );
			SetSkill( SkillName.Tactics, 80.0, 100.0 );
		}

		public override bool CanTeach{ get{ return true; } }
		public override bool ClickTitle{ get{ return false; } } // Do not display 'the noble' when single-clicking

		private static int GetRandomHue()
		{
			switch ( Utility.Random( 6 ) )
			{
				default:
				case 0: return 0;
				case 1: return Utility.RandomBlueHue();
				case 2: return Utility.RandomGreenHue();
				case 3: return Utility.RandomRedHue();
				case 4: return Utility.RandomYellowHue();
				case 5: return Utility.RandomNeutralHue();
			}
		}

		public override void InitOutfit()
		{
			if ( Female )
				AddItem( new FancyDress() );
			else
				AddItem( new FancyShirt( GetRandomHue() ) );

			int lowHue = GetRandomHue();

			AddItem( new ShortPants( lowHue ) );

			if ( Female )
				AddItem( new ThighBoots( lowHue ) );
			else
				AddItem( new Boots( lowHue ) );

			if ( !Female )
				AddItem( new BodySash( lowHue ) );

			AddItem( new Cloak( GetRandomHue() ) );

			if ( !Female )
				AddItem( new Longsword() );

			Utility.AssignRandomHair( this );

			PackGold( 200, 250 );
		}

		public override bool OnDragDrop(Mobile from, Item dropped)
		{
			var bh = dropped as Head;
			var player = World.FindMobile(bh.PlayerSerial);

			if (player != null && !player.Deleted && bh.DeathTime + TimeSpan.FromDays(1.0) > DateTime.UtcNow)
			{
				SayTo(from, 500670); // Ah, a head!  Let me check to see if there is a bounty on this.
				Timer.DelayCall(TimeSpan.FromSeconds(5.0), CheckBountyOnHead, new object[] { bh, from, player });
				return true;
			}
			//else if (dropped is Head)
			//{
			//	Say(RejectedHeadSayings[Utility.Random(RejectedHeadSayings.Count)]);
			//	dropped.Delete();
			//	return true;
			//}

			SayTo(from, 500660); // If this were the head of a murderer, I would check for a bounty.
			return false;
		}

		private void CheckBountyOnHead(object[] states)
		{
			var head = (Head)states[0];
			var bountyHunter = (Mobile)states[1];
			var player = (PlayerMobile)states[2];

			if (player.Bounty == null)
			{
				Say("The reward on this scoundrel's head has already been claimed!");
				head.Delete();
				return;
			}

			AwardBounty(bountyHunter, head.PlayerName, player.Bounty.Bounty);
			head.Delete();
		}

		private void AwardBounty(Mobile bountyHunter, string killer, int total)
		{
			var bountySize = 0;

			if (total > 15000)
				bountySize = 2;
			else if (total > 100)
				bountySize = 1;

			switch (bountySize)
			{
				case 2:
					bountyHunter.PlaySound(0x2E6);
					Say("Thou hast brought the infamous " + killer + " to justice!  Thy reward of " + total + "gp hath been deposited in thy bank account.");
					break;
				case 1:
					bountyHunter.PlaySound(0x2E5);
					Say("Tis a minor criminal, thank thee. Thy reward of " + total + "gp hath been deposited in thy bank account.");
					break;
				default:
					bountyHunter.PlaySound(0x2E4);
					Say("Thou hast wasted thy time for " + total + "gp.");
					break;
			}

			Banker.Deposit(bountyHunter, total);
		}

		public Bondsman( Serial serial ) : base( serial )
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
