using System;
using Server;
using Server.Spells;

namespace Server.Items
{
	public class CureLevelInfo
	{
		private Poison m_Poison;
		private double m_Chance;

		public Poison Poison
		{
			get { return m_Poison; }
		}

		public double Chance
		{
			get { return m_Chance; }
		}

		public CureLevelInfo(Poison poison, double chance)
		{
			m_Poison = poison;
			m_Chance = chance;
		}
	}

	public abstract class BaseCurePotion : BasePotion
	{
		public static readonly double CureDelay = 3D;

		public abstract CureLevelInfo[] LevelInfo { get; }
		public virtual double Delay { get { return BaseCurePotion.CureDelay; } }

		public BaseCurePotion(PotionEffect effect) : base(0xF07, effect)
		{
		}

		public BaseCurePotion(Serial serial) : base(serial)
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

		public void DoCure(Mobile from)
		{
			bool cure = false;

			CureLevelInfo[] info = LevelInfo;

			for (int i = 0; i < info.Length; ++i)
			{
				CureLevelInfo li = info[i];

				if (li.Poison == from.Poison && li.Chance > Utility.RandomDouble())
				{
					cure = true;
					break;
				}
			}

			if (cure && from.CurePoison(from))
			{
				from.SendLocalizedMessage(500231); // You feel cured of poison!

				from.FixedEffect(0x373A, 10, 15);
				from.PlaySound(0x1E0);
			}
			else if (!cure)
			{
				from.SendLocalizedMessage(500232); // That potion was not strong enough to cure your ailment!
			}
		}

		public override void Drink(Mobile from)
		{
			//if ( TransformationSpellHelper.UnderTransformation( from, typeof( Spells.Necromancy.VampiricEmbraceSpell ) ) )
			//{
			//	from.SendLocalizedMessage( 1061652 ); // The garlic in the potion would surely kill you.
			//}
			//else

			if (from.Poisoned)
			{
				if (from.BeginAction(typeof(BaseCurePotion)))
				{
					DoCure(from);

					BasePotion.PlayDrinkEffect(from);

					from.FixedParticles(0x373A, 10, 15, 5012, EffectLayer.Waist);
					from.PlaySound(0x1E0);

					if (!Engines.ConPVP.DuelContext.IsFreeConsume(from) && !from.Region.IsFreeConsume)
						this.Consume();

					Timer.DelayCall(TimeSpan.FromSeconds(Delay), new TimerStateCallback(ReleaseCureLock), from);
				}
				else
				{
					from.LocalOverheadMessage(Network.MessageType.Regular, 0x22, 500235); // You must wait 10 seconds before using another healing potion.
					//from.PrivateOverheadMessage(Network.MessageType.Regular, 0x22, false, $"", from.NetState);
				}
			}
			else
			{
				from.SendLocalizedMessage(1042000); // You are not poisoned.
			}
		}
		private static void ReleaseCureLock(object state)
		{
			((Mobile)state).EndAction(typeof(BaseCurePotion));
		}
	}
}
