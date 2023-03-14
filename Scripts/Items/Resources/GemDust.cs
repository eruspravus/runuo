using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Items
{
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
