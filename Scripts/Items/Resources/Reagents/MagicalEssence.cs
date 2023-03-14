using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Items
{
	public class MagicalEssence : Item
	{
		public override int LabelNumber
		{
			get { return 1061263; }
		}

		public MagicalEssence() : base(0x318E)
		{
			Stackable = true;
			Amount = 1;
		}
		public MagicalEssence(int amount) : base(0x318E)
		{
			Stackable = true;
			Amount = amount;
		}
		public MagicalEssence(Serial serial) : base(serial)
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
