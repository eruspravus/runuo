using System;
using System.Collections;
using Server.Misc;
using Server.Items;
using Server.Mobiles;
using Server.Targeting;
using System.Diagnostics;
using Server.Spells.Fourth;
using Server.Spells.First;
using Server.Spells;
using Server.Spells.Sixth;
using Server.Spells.Third;
using Server.Spells.Seventh;
using Server.Spells.Fifth;
using Server.Spells.Second;

namespace Server.Mobiles
{
	public class MageGuard : BaseGuard
	{
		private Timer m_AttackTimer, m_IdleTimer;

		private Mobile m_Focus;


		[Constructable]
		public MageGuard() : this(null)
		{
		}

		public MageGuard(Mobile target) : base(target)
		{
			Console.WriteLine("Guard Created");
			InitStats(200, 50, 1000);
			Title = "the mage-guard";

			SpeechHue = Utility.RandomDyedHue();

			Hue = Utility.RandomSkinHue();

			Utility.AssignRandomHair(this);

			if (Female = Utility.RandomBool())
			{
				Body = 0x191;
				Name = NameList.RandomName("female");
				AddItem(new LeatherSkirt());
				AddItem(new FemaleLeatherChest());
			}
			else
			{
				Body = 0x190;
				Name = NameList.RandomName("male");

				if (Utility.RandomBool())
					Utility.AssignRandomFacialHair(this, HairHue);

				AddItem(new LeatherChest());
				AddItem(new LeatherLegs());
			}

			AddItem(new LeatherArms());
			AddItem(new Robe(Utility.RandomMetalHue()));
			AddItem(new WizardsHat(Utility.RandomMetalHue()));

			new Horse().Rider = this;

			Container pack = new Backpack();

			pack.Movable = false;

			pack.DropItem(new Gold(10, 25));

			AddItem(pack);

			Skills[SkillName.Anatomy].Base = 120.0;
			Skills[SkillName.Tactics].Base = 120.0;
			Skills[SkillName.Wrestling].Base = 120.0;
			Skills[SkillName.Meditation].Base = 120.0;
			Skills[SkillName.Magery].Base = 120.0;
			Skills[SkillName.EvalInt].Base = 120.0;
			Skills[SkillName.MagicResist].Base = 120.0;
			Skills[SkillName.DetectHidden].Base = 100.0;

			this.NextCombatTime = Core.TickCount + 500;
			this.Focus = target;
		}

		public MageGuard(Serial serial) : base(serial)
		{
		}

		public override bool OnBeforeDeath()
		{
			//if (m_Focus != null && m_Focus.Alive)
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
			private MageGuard m_Owner;

			public AttackTimer(MageGuard owner) : base(TimeSpan.FromSeconds(0.25), TimeSpan.FromSeconds(0.2))
			{
				m_Owner = owner;
			}

			public void DoOnTick()
			{
				OnTick();
			}

			protected override void OnTick()
			{
				if (m_Owner == null)
				{
					Stop();
					return;
				}
				if (m_Owner.Deleted)
				{
					Stop();
					return;
				}

				m_Owner.Criminal = false;
				m_Owner.Karma = 0;
				m_Owner.Stam = m_Owner.StamMax;
				m_Owner.Mana = m_Owner.ManaMax;

				Mobile focusCriminal = m_Owner.Focus;
				if (focusCriminal == null)
				{
					Stop();
					return;
				}
				else if (focusCriminal != null && (focusCriminal.Deleted || !focusCriminal.Alive || !m_Owner.CanBeHarmful(focusCriminal)))
				{
					m_Owner.Focus = null;
					Stop();
					return;
				}

				if (focusCriminal != null && m_Owner.Combatant != focusCriminal)
				{
					m_Owner.Combatant = focusCriminal;
				}

				if (!m_Owner.StunReady && m_Owner.Skills[SkillName.Wrestling].Value >= 80.0 && m_Owner.Skills[SkillName.Anatomy].Value >= 80.0)
					EventSink.InvokeStunRequest(new StunRequestEventArgs(m_Owner));

				if (focusCriminal == null)
				{
					Stop();
				}
				else if (!m_Owner.InRange(focusCriminal, 20))
				{
					m_Owner.Focus = null;
				}
				else if (!m_Owner.InRange(focusCriminal, 10) || !m_Owner.InLOS(focusCriminal))
				{
					TeleportTo(focusCriminal);
				}
				else if (!m_Owner.InRange(focusCriminal, 5))
				{
					if (!m_Owner.Move(m_Owner.GetDirectionTo(focusCriminal) | Direction.Running))
						TeleportTo(focusCriminal);
				}
				else if (!m_Owner.CanSee(focusCriminal))
				{
					if (!m_Owner.UseSkill(SkillName.DetectHidden) && Utility.Random(50) == 0)
						m_Owner.Say("Reveal!");
				}
				else
				{
					Target target = m_Owner.Target;
					if (target != null)
					{
						if ((target.Flags & TargetFlags.Harmful) != 0)
						{
							target.Invoke(m_Owner, focusCriminal);
						}
						else if ((target.Flags & TargetFlags.Beneficial) != 0)
						{
							target.Invoke(m_Owner, m_Owner);
						}
					}
					else if ((m_Owner.Spell == null || !m_Owner.Spell.IsCasting) && target == null)
					{
						if (m_Owner.InRange(focusCriminal, 1))
						{
							if (!m_Owner.Move((Direction)(m_Owner.GetDirectionTo(focusCriminal) - (Direction)Utility.Random(3, 5)) | Direction.Running)) // Too close, move away
								TeleportTo(focusCriminal);
						}
						else if (!m_Owner.InRange(focusCriminal, 2))
						{
							if (!m_Owner.Move(m_Owner.GetDirectionTo(focusCriminal) | Direction.Running))
								TeleportTo(focusCriminal);
						}
						else if (m_Owner.InRange(focusCriminal, 10))
						{
							Spell spell = null;
							if (m_Owner.Poisoned)
							{
								spell = new CureSpell(m_Owner, null);
							}
							else if (m_Owner.Hits <= (m_Owner.Hits - (m_Owner.HitsMax / 2)))
							{
								spell = new GreaterHealSpell(m_Owner, null);
							}
							else
							{
								spell = DoCombo(focusCriminal);
							}
							Console.WriteLine("I am going to cast {0}", spell.Name);
							spell.Cast();
						}
					}
				}
			}

			protected int m_Combo = 0;
			public virtual Spell DoCombo(Mobile c)
			{
				Spell spell = null;

				if (m_Combo == 0)
				{
					spell = new ExplosionSpell(m_Owner, null);
					++m_Combo; // Move to next spell
				}
				else if (m_Combo == 1)
				{
					spell = new WeakenSpell(m_Owner, null);
					++m_Combo; // Move to next spell
				}
				else if (m_Combo == 2)
				{
					if (!c.Poisoned)
						spell = new PoisonSpell(m_Owner, null);
					//else if (IsNecromancer)
					//	spell = new StrangleSpell(m_Mobile, null);

					++m_Combo; // Move to next spell
				}

				if (m_Combo == 3 && spell == null)
				{
					switch (Utility.Random(3))
					{
						case 0:
							{
								if (c.Int < c.Dex)
									spell = new FeeblemindSpell(m_Owner, null);
								else
									spell = new ClumsySpell(m_Owner, null);

								++m_Combo; // Move to next spell

								break;
							}
						case 1:
							{
								spell = new EnergyBoltSpell(m_Owner, null);
								m_Combo = 0; // Reset combo state
								break;
							}
						case 2:
							{
								spell = new FlameStrikeSpell(m_Owner, null);
								m_Combo = 0; // Reset combo state
								break;
							}
						default:
							{
								spell = new FlameStrikeSpell(m_Owner, null);
								m_Combo = 0; // Reset combo state
								break;
							}
					}
				}
				else if (m_Combo == 4 && spell == null)
				{
					spell = new MindBlastSpell(m_Owner, null);
					m_Combo = 0;
				}

				return spell;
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
			private MageGuard m_Owner;
			private int m_Stage;

			public IdleTimer(MageGuard owner) : base(TimeSpan.FromSeconds(2.0), TimeSpan.FromSeconds(2.5))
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

				if ((m_Stage++ % 4) == 0 || !m_Owner.Move(m_Owner.Direction))
					m_Owner.Direction = (Direction)Utility.Random(8);

				if (m_Stage > Utility.Random(16, 20))
				{
					Effects.SendLocationParticles(EffectItem.Create(m_Owner.Location, m_Owner.Map, EffectItem.DefaultDuration), 0x3728, 10, 10, 2023);
					m_Owner.PlaySound(0x1FE);

					m_Owner.Delete();
				}
			}
		}
	}
}
