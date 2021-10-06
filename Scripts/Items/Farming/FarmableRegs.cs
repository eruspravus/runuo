using System;
using Server;
using Server.Network;

namespace Server.Items
{
	public class FarmableMandrakeRoot : FarmableCrop
	{
		public static int GetCropID()
		{
			return Utility.Random(3169, 3);
		}

		public override Item GetCropObject(Mobile from)
		{
			return new MandrakeRoot(GetForencicsCount(from.Skills.Forensics.Value, 10, 50));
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
	public class FarmableGinseng : FarmableCrop
	{
		public static int GetCropID()
		{
			return Utility.Random(3169, 3);
		}

		public override Item GetCropObject(Mobile from)
		{
			return new Ginseng(GetForencicsCount(from.Skills.Forensics.Value, 10, 50));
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
	public class FarmableNightshade : FarmableCrop
	{
		public static int GetCropID()
		{
			return Utility.Random(6809, 3);
		}

		public override Item GetCropObject(Mobile from)
		{
			return new Nightshade(GetForencicsCount(from.Skills.Forensics.Value, 10, 50));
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

	//4650 Bloodmoss
}
