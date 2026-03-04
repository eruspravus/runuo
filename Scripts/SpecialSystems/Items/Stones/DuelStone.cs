using System;
using Server.Items;

namespace Server.Items
{
	public class DuelStone : Item
	{
		public override string DefaultName
		{
			get { return "a resource stone"; }
		}

		[Constructable]
		public DuelStone() : base( 0xED4 )
		{
			Movable = false;
			Hue = 0x2D1;
		}

		public override void OnDoubleClick( Mobile from )
		{
			BagOfReagents regBag = new BagOfReagents( 50 );
			regBag.DropItem(new ExplosionPotion());
			regBag.DropItem(new ExplosionPotion());
			regBag.DropItem(new ExplosionPotion());
			regBag.DropItem(new GreaterAgilityPotion() {Amount = 10});
			regBag.DropItem(new GreaterCurePotion() {Amount = 10});
			regBag.DropItem(new GreaterHealPotion() {Amount = 10});
			regBag.DropItem(new GreaterStrengthPotion() {Amount = 10});
			regBag.DropItem(new TotalRefreshPotion() {Amount = 10});
			if (from.Skills.Healing.Base > 0)
			{
				regBag.DropItem(new Bandage(50));
			}
			if (from.Skills.Archery.Base > 0)
			{
				regBag.DropItem(new Arrow(100));
				regBag.DropItem(new Bolt(50));
			}
			if (from.Skills.Magery.Base > 0)
			{
				regBag.DropItem(new EarthquakeScroll(3));
				regBag.DropItem(new FlamestrikeScroll(3));
			}

			if ( !from.AddToBackpack( regBag ) )
				regBag.Delete();
		}

		public DuelStone( Serial serial ) : base( serial )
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