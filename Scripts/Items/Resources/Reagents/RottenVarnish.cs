using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Items
{
	public class RottenVarnish : Item
	{
		public override int LabelNumber
		{
			get { return 1061266; }
		}

		public RottenVarnish() : base(0x0F04)
		{
			Stackable = true;
			Amount = 1;
		}
		public RottenVarnish(int amount) : base(0x0F04)
		{
			Stackable = true;
			Amount = amount;
		}
		public RottenVarnish(Serial serial) : base(serial)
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
	public class EnchantedCloth : Item
	{
		public override int LabelNumber
		{
			get { return 1061268; }
		}

		public EnchantedCloth() : base(0x175D)
		{
			Stackable = true;
			Amount = 1;
		}
		public EnchantedCloth(int amount) : base(0x175D)
		{
			Stackable = true;
			Amount = amount;
		}
		public EnchantedCloth(Serial serial) : base(serial)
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
