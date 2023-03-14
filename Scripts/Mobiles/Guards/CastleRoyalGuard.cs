using System;
using System.Collections;
using Server.Misc;
using Server.Items;
using Server.Mobiles;
using Server.Targeting;
using System.Diagnostics;
using Server.Spells.Fourth;
using Server.Spells.First;

namespace Server.Mobiles
{
	public class CastleRoyalGuard : BaseGuard
	{
		private Timer m_AttackTimer, m_IdleTimer;

		private Mobile m_Focus;
		
		public Direction PatrolDirection { get; set; }

		[Constructable]
		public CastleRoyalGuard() : this(null)
		{
		}

		public CastleRoyalGuard(Mobile target) : base(target)
		{
			InitStats(1000, 1000, 1000);
			Title = "the castleguard";

			SpeechHue = Utility.RandomDyedHue();
			Hue = Utility.RandomSkinHue();
			Utility.AssignRandomHair(this);

			if (Female = Utility.RandomBool())
			{
				Body = 0x191;
				Name = NameList.RandomName("female");

				AddItem(new FemalePlateChest());
			}
			else
			{
				Body = 0x190;
				Name = NameList.RandomName("male");

				AddItem(new PlateChest());

				if (Utility.RandomBool())
					Utility.AssignRandomFacialHair(this, HairHue);
			}

			AddItem(new PlateArms());
			AddItem(new PlateGloves());
			AddItem(new PlateGorget());
			AddItem(new PlateLegs());
			AddItem(new PlateHelm());

			Broadsword weapon = new Broadsword();
			weapon.BlessedFor = this;
			weapon.Movable = false;
			weapon.Crafter = this;
			weapon.Quality = WeaponQuality.Exceptional;
			weapon.DamageLevel = WeaponDamageLevel.Vanq;

			AddItem(weapon);

			OrderShield shield = new OrderShield();
			shield.BlessedFor = this;
			shield.Movable = false;
			shield.Crafter = this;
			shield.Quality = ArmorQuality.Exceptional;
			shield.ProtectionLevel = ArmorProtectionLevel.Invulnerability;
			AddItem(shield);

			Container pack = new Backpack();

			pack.Movable = false;

			pack.DropItem(new Gold(10, 25));

			AddItem(pack);

			Skills[SkillName.Anatomy].Base = 120.0;
			Skills[SkillName.Tactics].Base = 120.0;
			Skills[SkillName.Swords].Base = 120.0;
			Skills[SkillName.Magery].Base = 120.0;
			Skills[SkillName.MagicResist].Base = 120.0;
			Skills[SkillName.DetectHidden].Base = 100.0;

			this.NextCombatTime = Core.TickCount + 500;
			this.Focus = target;
		}

		public CastleRoyalGuard(Serial serial) : base(serial)
		{
		}

		public override bool OnBeforeDeath()
		{
			//if ( m_Focus != null && m_Focus.Alive )
			//	new AvengeTimer(m_Focus, this).Start(); // If a guard dies, three more guards will spawn

			return base.OnBeforeDeath();
		}

		[CommandProperty(AccessLevel.GameMaster)]
		public override Mobile Focus
		{
			get
			{
				return m_Focus;
			}
			set
			{
				if (Deleted)
					return;

				Mobile oldFocus = m_Focus;

				if (oldFocus != value)
				{
					m_Focus = value;

					if (value != null)
						this.AggressiveAction(value);

					Combatant = value;

					if (oldFocus != null && !oldFocus.Alive)
						Say("Thou hast suffered thy punishment, scoundrel.");

					if (value != null)
						Say(500131); // Thou wilt regret thine actions, swine!

					if (m_AttackTimer != null)
					{
						m_AttackTimer.Stop();
						m_AttackTimer = null;
					}

					if (m_IdleTimer != null)
					{
						m_IdleTimer.Stop();
						m_IdleTimer = null;
					}

					if (m_Focus != null)
					{
						m_AttackTimer = new AttackTimer(this);
						m_AttackTimer.Start();
						((AttackTimer)m_AttackTimer).DoOnTick();
					}
					else
					{
						m_IdleTimer = new IdleTimer(this);
						m_IdleTimer.Start();
					}
				}
				else if (m_Focus == null && m_IdleTimer == null)
				{
					m_IdleTimer = new IdleTimer(this);
					m_IdleTimer.Start();
				}
			}
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0); // version

			writer.Write(m_Focus);
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();

			switch (version)
			{
				case 0:
					{
						m_Focus = reader.ReadMobile();

						if (m_Focus != null)
						{
							m_AttackTimer = new AttackTimer(this);
							m_AttackTimer.Start();
						}
						else
						{
							m_IdleTimer = new IdleTimer(this);
							m_IdleTimer.Start();
						}

						break;
					}
			}
		}

		public override void OnAfterDelete()
		{
			if (m_AttackTimer != null)
			{
				m_AttackTimer.Stop();
				m_AttackTimer = null;
			}

			if (m_IdleTimer != null)
			{
				m_IdleTimer.Stop();
				m_IdleTimer = null;
			}

			base.OnAfterDelete();
		}
		private class AttackTimer : Timer
		{
			private CastleRoyalGuard m_Owner;
			//private bool helpRequested = false;

			public AttackTimer(CastleRoyalGuard owner) : base(TimeSpan.FromSeconds(0.25), TimeSpan.FromSeconds(0.1))
			{
				m_Owner = owner;
			}

			public void DoOnTick()
			{
				OnTick();
			}

			protected override void OnTick()
			{
				if (m_Owner.Deleted)
				{
					Stop();
					return;
				}

				m_Owner.Criminal = false;
				m_Owner.Karma = 0;
				m_Owner.Stam = m_Owner.StamMax;
				m_Owner.Mana = m_Owner.ManaMax;
				m_Owner.Poison = null;

				Mobile target = m_Owner.Focus;
				if (target == null)
				{
					Stop();
					return;
				}

				if (target != null && (target.Deleted || !target.Alive || !m_Owner.CanBeHarmful(target)))
				{
					m_Owner.Focus = null;
					Stop();
					return;
				}
				else if (m_Owner.Weapon is Fists)
				{
					m_Owner.Kill();
					Stop();
					return;
				}

				if (target != null && m_Owner.Combatant != target)
					m_Owner.Combatant = target;

				if (target == null)
				{
					Stop();
				}
				else
				{// <instakill>
					if (!m_Owner.InRange(target, 1))
					{
						TeleportTo(target);
						target.BoltEffect(0);
					}

					if (target is BaseCreature)
						((BaseCreature)target).NoKillAwards = true;

					if (target != null && m_Owner.Combatant != target)
						m_Owner.Combatant = target;
					//target.Damage(target.HitsMax, m_Owner);
					//target.Kill(); // just in case, maybe Damage is overriden on some shard

					//if (target.Corpse != null && !target.Player)
					//	target.Corpse.Delete();

					m_Owner.Focus = null;
					Stop();
				}// </instakill>
			}

			private void TeleportTo(Mobile target)
			{
				Point3D from = m_Owner.Location;
				Point3D to = target.Location;

				m_Owner.Location = to;

				Effects.SendLocationParticles(EffectItem.Create(from, m_Owner.Map, EffectItem.DefaultDuration), 0x3728, 10, 10, 2023);
				Effects.SendLocationParticles(EffectItem.Create(to, m_Owner.Map, EffectItem.DefaultDuration), 0x3728, 10, 10, 5023);

				m_Owner.PlaySound(0x1FE);
			}
		}

		private class IdleTimer : Timer
		{
			private CastleRoyalGuard m_Owner;

			public IdleTimer(CastleRoyalGuard owner) : base(TimeSpan.FromSeconds(2.0), TimeSpan.FromSeconds(.5))
			{
				m_Owner = owner;
			}

			protected override void OnTick()
			{
				if (m_Owner.Deleted)
				{
					Stop();
					return;
				}

				foreach (var mobile in m_Owner.GetMobilesInRange(18))
				{
					if (IsGuardCandidate(mobile))
					{
						m_Owner.Focus = mobile;
						Stop();
						return;
					}
				}
			}

			public bool IsGuardCandidate(Mobile m)
			{
				if (m is BaseGuard || !m.Alive || m.AccessLevel > AccessLevel.Player || m.Blessed || (m is BaseCreature && ((BaseCreature)m).IsInvulnerable))
					return false;

				return (m.Karma <= Titles.RedKarma) || m.Criminal;
			}
		}
	}
}
