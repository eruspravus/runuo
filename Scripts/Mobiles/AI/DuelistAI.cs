using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Mobiles.AI
{
	internal class DuelistAI : BaseAI
	{
		public virtual bool SmartAI
		{
			get { return true; } 
		}

		public DuelistAI(BaseCreature m) : base(m)
		{

		}

		public override bool Think()
		{
			return base.Think();

			//Check for Buffs & Debuffs

			//Is Bandage Running

			//Chain Explo Pots

			//What status is my enemy
				// - If Correct Time do Combo
				// - If needed go Defensive
		}
	}
}
