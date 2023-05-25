using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Items
{
	public class DuelBag : Bag
	{
		[Constructable]
		public DuelBag() : this(2)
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
			DropItem(new GreaterExplosionPotion());
			DropItem(new GreaterExplosionPotion());
			DropItem(new GreaterExplosionPotion());
			DropItem(new GreaterHealPotion() { Amount = amount });
			DropItem(new GreaterCurePotion() { Amount = amount });
			DropItem(new GreaterStrengthPotion() { Amount = amount });
			DropItem(new GreaterAgilityPotion() { Amount = amount });
			DropItem(new TotalRefreshPotion() { Amount = amount });
		}

		public DuelBag(Serial serial) : base(serial)
		{
			//this.Delete();
		}

		public override void Open(Mobile from)
		{
			PlayerMobile pm = from as PlayerMobile;
			if (pm == null || pm.DuelContext == null)
			{
				this.Delete();
				return;
			}

			base.Open(from);
		}
		public override bool OnDragLift(Mobile from)
		{
			if (from.AccessLevel > AccessLevel.Player)
				return true;

			PlayerMobile pm = from as PlayerMobile;
			if (pm == null || pm.DuelContext == null)
			{
				this.Delete();
			}

			from.SendLocalizedMessage(500169); // You cannot pick that up.
			return false;
		}

		public override bool OnDragDropInto(Mobile from, Item item, Point3D p)
		{
			PlayerMobile pm = from as PlayerMobile;
			if (pm == null || pm.DuelContext == null)
			{
				this.Delete();
			}

			return false;
		}

		public override bool TryDropItem(Mobile from, Item dropped, bool sendFullMessage)
		{
			PlayerMobile pm = from as PlayerMobile;
			if (pm == null || pm.DuelContext == null)
			{
				this.Delete();
			}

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

	public class DuelSpellbook : FullSpellbook
	{
		[Constructable]
		public DuelSpellbook() : base()
		{
			Hue = 11;
		}

		public override bool OnDragLift(Mobile from)
		{
			if (from.AccessLevel > AccessLevel.Player)
				return true;

			PlayerMobile pm = from as PlayerMobile;
			if (pm == null || pm.DuelContext == null)
			{
				this.Delete();
			}

			from.SendLocalizedMessage(500169); // You cannot pick that up.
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