using System;
using Server;
using Server.Network;

namespace Server.Items
{
	public class FarmableMandrakeRoot : FarmableCrop
	{
		public static int GetCropID()
		{
			return Utility.Random(0x18DF, 1);
		}

		public override Item GetCropObject(Mobile from)
		{
			return new UncutMandrakeRoot(GetForencicsCount(from.Skills.Forensics.Value, 1, 5));
		}

		public override int GetPickedID()
		{
			return 3254;
		}

		[Constructable]
		public FarmableMandrakeRoot() : base( GetCropID() )
		{
		}

		public FarmableMandrakeRoot( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.WriteEncodedInt( 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadEncodedInt();
		}
	}
	public class UncutMandrakeRoot : Item, ICarvable
	{
		public void Carve(Mobile from, Item item)
		{
			base.ScissorHelper(from, new MandrakeRoot(), GetForencicsCount(from.Skills.Forensics.Value, 4, 13));
		}

		[Constructable]
		public UncutMandrakeRoot() : base(0x18DD)
		{
			Movable = true;
			Stackable = true;
		}

		public UncutMandrakeRoot(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0);
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
		}
	}

	public class FarmableGinseng : FarmableCrop
	{
		public static int GetCropID()
		{
			return Utility.Random(0x18E9, 1);
		}

		public override Item GetCropObject(Mobile from)
		{
			return new UncutGinseng(GetForencicsCount(from.Skills.Forensics.Value, 1, 5));
		}

		public override int GetPickedID()
		{
			return 3254;
		}

		[Constructable]
		public FarmableGinseng() : base(GetCropID())
		{
		}

		public FarmableGinseng(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.WriteEncodedInt(0); // version
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadEncodedInt();
		}
	}
	public class UncutGinseng : Item, ICarvable
	{
		public void Carve(Mobile from, Item item)
		{
			base.ScissorHelper(from, new Ginseng(), GetForencicsCount(from.Skills.Forensics.Value, 4, 13));
		}

		[Constructable]
		public UncutGinseng() : base(0x18EB)
		{
			Movable = true;
			Stackable = true;
		}

		public UncutGinseng(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0);
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
		}
	}

	public class FarmableGarlic : FarmableCrop
	{
		public static int GetCropID()
		{
			return Utility.Random(0x18E1, 1);
		}

		public override Item GetCropObject(Mobile from)
		{
			return new UncutGarlic(GetForencicsCount(from.Skills.Forensics.Value, 1, 5));
		}

		public override int GetPickedID()
		{
			return 3254;
		}

		[Constructable]
		public FarmableGarlic() : base(GetCropID())
		{
		}

		public FarmableGarlic(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.WriteEncodedInt(0); // version
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadEncodedInt();
		}
	}
	public class UncutGarlic : Item, ICarvable
	{
		public void Carve(Mobile from, Item item)
		{
			base.ScissorHelper(from, new Garlic(), GetForencicsCount(from.Skills.Forensics.Value, 4, 13));
		}

		[Constructable]
		public UncutGarlic() : base(0x18EB)
		{
			Movable = true;
			Stackable = true;
		}

		public UncutGarlic(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0);
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
		}
	}

	public class FarmableNightshade : FarmableCrop
	{
		public static int GetCropID()
		{
			return Utility.Random(0x18E5, 1);
		}

		public override Item GetCropObject(Mobile from)
		{
			return new UncutNightshade(GetForencicsCount(from.Skills.Forensics.Value, 1, 5));
		}

		public override int GetPickedID()
		{
			return 3254;
		}

		[Constructable]
		public FarmableNightshade() : base(GetCropID())
		{
		}

		public FarmableNightshade(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.WriteEncodedInt(0); // version
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadEncodedInt();
		}
	}
	public class UncutNightshade : Item, ICarvable
	{
		public void Carve(Mobile from, Item item)
		{
			base.ScissorHelper(from, new Nightshade(), GetForencicsCount(from.Skills.Forensics.Value, 4, 13));
		}

		[Constructable]
		public UncutNightshade() : base(0x18E7)
		{
			Movable = true;
			Stackable = true;
		}

		public UncutNightshade(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0);
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
		}
	}

	//4650 Bloodmoss
}
