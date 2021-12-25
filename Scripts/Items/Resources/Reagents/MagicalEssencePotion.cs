using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Items
{
	public class MagicalEssencePotion : Item
	{
		public override int LabelNumber
		{
			get { return 1061263; }
		}

		public MagicalEssencePotion() : base(0x0F01)
		{
			Stackable = true;
			Amount = 1;
		}
		public MagicalEssencePotion(int amount) : base(0x0F01)
		{
			Stackable = true;
			Amount = amount;
		}
		public MagicalEssencePotion(Serial serial) : base(serial)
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
	}
	public class RottenVarnishPotion : Item
	{
		public override int LabelNumber
		{
			get { return 1061266; }
		}

		public RottenVarnishPotion() : base(0x0F04)
		{
			Stackable = true;
			Amount = 1;
		}
		public RottenVarnishPotion(int amount) : base(0x0F04)
		{
			Stackable = true;
			Amount = amount;
		}
		public RottenVarnishPotion(Serial serial) : base(serial)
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
	}
	public class GemDust : Item
	{
		public override int LabelNumber
		{
			get { return 1061267; }
		}

		public GemDust() : base(0x26B8)
		{
			Stackable = true;
			Amount = 1;
		}
		public GemDust(int amount) : base(0x26B8)
		{
			Stackable = true;
			Amount = amount;
		}
		public GemDust(Serial serial) : base(serial)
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
	}
}
