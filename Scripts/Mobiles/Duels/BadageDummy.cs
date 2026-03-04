using Server.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Mobiles.Duels
{
	public class BadageDummy : BaseCreature
	{
		public Timer m_BandageTimer;

		public override Mobile Combatant { get { return null; } set { base.Combatant = null; } }
		public override void OnWarmodeChanged()
		{
			//base.OnWarmodeChanged();
			if (this.Warmode)
				this.Warmode = false;
		}

		[Constructable]
		public BadageDummy() : base(AIType.Dummy_Bandage, FightMode.None, 0, 0, 0D, 0D)
		{
			this.Body = 400 + Utility.Random(2);
			this.Hue = Utility.RandomSkinHue();

			this.Name = "a combat dummy";
			this.Str = 90;
			this.Dex = 35;
			this.Int = 100;
			this.Hits = 100;

			Utility.AssignRandomHair(this);			

			this.Skills[SkillName.MagicResist].Base = 100.0D;
			this.Skills[SkillName.Healing].Base = 100.0D;
			this.Skills[SkillName.Anatomy].Base = 100.0D;
			this.Skills[SkillName.Wrestling].Base = 100.0D;
		}
		public BadageDummy(Serial serial) : base(serial)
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

		public override void TurnInternal(int iTurnSteps)
		{
			return;
		}
		protected override bool OnMove(Direction d)
		{
			return false;
		}		 

		public override bool OnBeforeDeath()
		{
			this.Say("Lethal");
			this.Hits = this.HitsMax;
			this.CurePoison(this);
			return false;

			//return base.OnBeforeDeath();
		}
		private class BandageTimer : Timer
		{
			private CombatDummy m_Owner;

			public BandageTimer(CombatDummy owner) : base(TimeSpan.FromSeconds(14.0))
			{
				m_Owner = owner;
				Priority = TimerPriority.OneSecond;
			}

			protected override void OnTick()
			{
				var bandage = new Bandage();
				m_Owner.Backpack.DropItem(bandage);
				//bandage.CheckItemUse
				//m_Own
				//m_Owner.Use(new Bandage());
				//m_Owner.Target = new InternalTarget()
				//Stop();
			}			
		}
	}
}
