using System;
using Server;
using Server.Items;

namespace Server.Items
{
	public class DuelBag : Bag
	{
		[Constructable]
		public DuelBag() : this(5)
		{
			Hue = 11;
		}

		[Constructable]
		public DuelBag(int amount)
		{
			DropItem(new BlackPearl(amount));
			DropItem(new Bloodmoss(amount));
			DropItem(new Garlic(amount));
			DropItem(new Ginseng(amount));
			DropItem(new MandrakeRoot(amount));
			DropItem(new Nightshade(amount));
			DropItem(new SulfurousAsh(amount));
			DropItem(new SpidersSilk(amount));
			DropItem(new Arrow(amount));
			DropItem(new Bolt(amount));
			DropItem(new Bandage(amount));
			DropItem(new GreaterExplosionPotion(amount));
			DropItem(new GreaterHealPotion(amount));
			DropItem(new GreaterCurePotion(amount));
			DropItem(new GreaterStrengthPotion(amount));
			DropItem(new GreaterAgilityPotion(amount));
			DropItem(new TotalRefreshPotion(amount));
		}

		public DuelBag(Serial serial) : base(serial)
		{
		}

		public override void Open(Mobile from)
		{
			//base.Open(from);
		}
		public override bool OnDragLift(Mobile from)
		{
			if (from.AccessLevel > AccessLevel.Player)
				return true;

			from.SendLocalizedMessage(500169); // You cannot pick that up.
			return false;
		}

		public override bool OnDragDropInto(Mobile from, Item item, Point3D p)
		{
			return false;
		}

		public override bool TryDropItem(Mobile from, Item dropped, bool sendFullMessage)
		{
			return false;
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
	}
}