using System;
using System.Collections;
using Server.Targeting;
using Server.Network;
using Server.Items;
using System.Diagnostics;

//
// This is a first simple AI
//
//

namespace Server.Mobiles
{
	public class DummyBandageAI : BaseAI
	{
		public DummyBandageAI(BaseCreature m) : base (m)
		{
		}

		DateTime nextBandage = DateTime.Now;
		DateTime nextCure = DateTime.Now;
		public override bool DoActionWander()
		{
			DoActionBandage();
			return true;
		}

		public override bool DoActionCombat()
		{
			DoActionBandage();
			return true;
		}

		BandageContext context;
		private void DoActionBandage()
		{
			if (m_Mobile.Poisoned && nextCure <= DateTime.Now)
			{
				var potion = new GreaterCurePotion();
				potion.Drink(m_Mobile);
				nextCure = DateTime.Now.AddSeconds(BaseCurePotion.CureDelay);
			}
			if (m_Mobile.Hits < m_Mobile.HitsMax && nextBandage <= DateTime.Now)
			{
				context = BandageContext.BeginHeal(m_Mobile, m_Mobile);
				nextBandage = DateTime.Now.AddSeconds(context.Timer.Delay.TotalSeconds);
			}
		}
	}
}