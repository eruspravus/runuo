using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Items
{
	public class MagicalEssencePotion : Item
	{
		public MagicalEssencePotion() : base(0xF06)
		{
			Stackable = true;
			Amount = 1;
		}
		public MagicalEssencePotion(int amount) : base(0xF06)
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
}
