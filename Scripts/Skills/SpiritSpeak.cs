using System;
using Server;
using Server.Items;
using Server.Spells;
using Server.Network;
using Server.Targeting;
using Server.Mobiles;

namespace Server.SkillHandlers
{
	class SpiritSpeak
	{
		public static void Initialize()
		{
			SkillInfo.Table[32].Callback = new SkillUseCallback(OnUse);
		}

		public static TimeSpan OnUse(Mobile m)
		{
			//if ( Core.AOS )
			//{
			//	Spell spell = new SpiritSpeakSpell( m );

			//	spell.Cast();

			//	if ( spell.IsCasting )
			//		return TimeSpan.FromSeconds( 5.0 );

			//	return TimeSpan.Zero;
			//}

			m.Target = new SpiritTarget();
			m.RevealingAction();

			return TimeSpan.FromSeconds(1.0);
		}

		public class SpiritTarget : Target
		{
			public SpiritTarget() : base(10, false, TargetFlags.None)
			{
			}

			protected override void OnTarget(Mobile from, object target)
			{
				if (target is Mobile)
				{
					Mobile m = (Mobile)target;
					if (m == from)
					{
						if (m.CheckSkill(SkillName.SpiritSpeak, 0, 100))
						{
							if (!m.CanHearGhosts)
							{
								Timer t = new SpiritSpeakTimer(m);
								double secs = m.Skills[SkillName.SpiritSpeak].Base / 50;
								secs *= 90;
								if (secs < 15)
									secs = 15;

								t.Delay = TimeSpan.FromSeconds(secs);//15seconds to 3 minutes
								t.Start();
								m.CanHearGhosts = true;
							}

							m.PlaySound(0x24A);
							m.SendLocalizedMessage(502444);//You contact the neitherworld.
						}
						else
						{
							m.SendLocalizedMessage(502443);//You fail to contact the neitherworld.
							m.CanHearGhosts = false;
						}
					}
					else if (!m.Alive)
					{
						if (from.CheckSkill(SkillName.SpiritSpeak, 0, 100))
						{
							var graveLocations = new Point3D[] { new Point3D(1351, 1500, 20) };

							Point3D fromLocation = m.Location;
							Point3D toLocation = graveLocations[0];
							double distance = double.MaxValue;
							foreach (var graveLoc in graveLocations)
							{
								double result = Math.Sqrt(graveLoc.X * m.Location.X + graveLoc.Y * m.Location.Y);
								if (result < distance)
								{
									distance = result;
									toLocation = graveLoc;
								}
							}

							m.Location = toLocation;

							Effects.SendLocationParticles(EffectItem.Create(fromLocation, m.Map, EffectItem.DefaultDuration), 0x3728, 10, 10, 2023);
							Effects.SendLocationParticles(EffectItem.Create(toLocation, m.Map, EffectItem.DefaultDuration), 0x3728, 10, 10, 5023);

							m.PlaySound(0x1FE);
							from.PlaySound(0x24A);
							from.SendLocalizedMessage(502444);//You contact the neitherworld.
						}
						else
						{
							from.SendLocalizedMessage(502443);//You fail to contact the neitherworld.
						}
					}
				}
				else if (target is Corpse)
				{
					Corpse c = (Corpse)target;
					SpiritSpeakSpell spell = new SpiritSpeakSpell(from, c);
					spell.Cast();
				}
			}
		}

		private class SpiritSpeakTimer : Timer
		{
			private Mobile m_Owner;
			public SpiritSpeakTimer(Mobile m) : base(TimeSpan.FromMinutes(2.0))
			{
				m_Owner = m;
				Priority = TimerPriority.FiveSeconds;
			}

			protected override void OnTick()
			{
				m_Owner.CanHearGhosts = false;
				m_Owner.SendLocalizedMessage(502445);//You feel your contact with the neitherworld fading.
			}
		}

		private class SpiritSpeakSpell : Spell
		{
			private static SpellInfo m_Info = new SpellInfo("Spirit Speak", "", 269);
			private Corpse corpse;

			public override bool BlockedByHorrificBeast { get { return false; } }

			public SpiritSpeakSpell(Mobile caster, Corpse target) : base(caster, null, m_Info)
			{
				corpse = target;
			}

			public override bool ClearHandsOnCast { get { return false; } }

			public override double CastDelayFastScalar { get { return 0; } }
			public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds(1.0); } }

			public override int GetMana()
			{
				return 0;
			}

			public override void OnCasterHurt()
			{
				if (IsCasting)
					Disturb(DisturbType.Hurt, false, true);
			}

			public override bool ConsumeReagents()
			{
				return true;
			}

			public override bool CheckFizzle()
			{
				return true;
			}
			public override bool CheckCast()
			{
				if (!base.CheckCast())
					return false;

				if ((Caster.Followers + 1) > Caster.FollowersMax)
				{
					Caster.SendLocalizedMessage(1049645); // You have too many followers to summon that creature.
					return false;
				}

				return true;
			}

			public override bool CheckNextSpellTime { get { return false; } }

			public override void OnDisturb(DisturbType type, bool message)
			{
				Caster.NextSkillTime = Core.TickCount;

				base.OnDisturb(type, message);
			}

			public override bool CheckDisturb(DisturbType type, bool checkFirst, bool resistable)
			{
				if (type == DisturbType.EquipRequest || type == DisturbType.UseRequest)
					return false;

				return true;
			}

			public override void SayMantra()
			{
				// Anh Mi Sah Ko
				Caster.PublicOverheadMessage(MessageType.Regular, 0x3B2, 1062074, "", false);
				Caster.PlaySound(0x24A);
			}

			public override void OnCast()
			{
				int cost = 10;
				if (Caster.Mana < cost)
				{
					Caster.SendLocalizedMessage(1061285); // You lack the mana required to use this skill.
				}
				else if (Caster.Stam < cost)
				{
					//Todo: Find LocalizedMessage for stamina.
				}
				else
				{
					Caster.CheckSkill(SkillName.SpiritSpeak, 0.0, 120.0);

					if (Utility.RandomDouble() > (Caster.Skills[SkillName.SpiritSpeak].Value / 100.0))
					{
						Caster.SendLocalizedMessage(502443); // You fail your attempt at contacting the netherworld.
					}
					else
					{
						if (!corpse.Channeled)
						{
							if (CheckSequence())
							{
								TimeSpan duration = TimeSpan.FromSeconds((2 * Caster.Skills.SpiritSpeak.Fixed) / 5);
								corpse.Channeled = true;
								corpse.Hue = 0x835;

								Caster.Hits -= 10;
								Caster.Mana -= 10;
								Caster.Stam -= 10;

								Point3D p = new Point3D(corpse);

								if (SpellHelper.FindValidSpawnLocation(corpse.Map, ref p, true))
								{
									if (corpse.Owner != null)
									{
										if (corpse.Owner is BaseCreature)
											BaseCreature.Summon(new SummonedSkeletalDragon((BaseCreature)corpse.Owner), Caster, p, 0x217, duration);
										else
											BaseCreature.Summon(new SummonedSkeletalKnight(), Caster, p, 0x217, duration);
										//if (corpse.Owner is Dragon || corpse.Owner is SkeletalDragon || corpse.Owner is SerpentineDragon || corpse.Owner is AncientWyrm)

											//else if (corpse.Owner.Skills[SkillName.Magery].Value > 60 && corpse.Owner.Str > 80 && Caster.Skills[SkillName.SpiritSpeak].Value > 80)
											//	BaseCreature.Summon(new SummonedSkeletalMage(), Caster, p, 0x217, duration);
											//else if (corpse.Owner.Str > 80 && Caster.Skills[SkillName.SpiritSpeak].Value > 60)
											//	BaseCreature.Summon(new SummonedSkeletalKnight(), Caster, p, 0x217, duration);
											//else
											//	BaseCreature.Summon(new SummonedZombie(), Caster, p, 0x217, duration);
									}
									else
										BaseCreature.Summon(new SummonedZombie(), Caster, p, 0x217, duration);
								}
								Caster.FixedParticles(0x375A, 1, 15, 9501, 2100, 4, EffectLayer.Waist);
							}
						}
						FinishSequence();

						//Old SpiritSpeak
						//		if (toChannel != null)
						//		{
						//			toChannel.Channeled = true;
						//			toChannel.Hue = 0x835;
						//		}

						//		Caster.Mana -= mana;
						//		Caster.SendLocalizedMessage(number);

						//		if (min > max)
						//			min = max;

						//		Caster.Hits += Utility.RandomMinMax(min, max);

						//		Caster.FixedParticles(0x375A, 1, 15, 9501, 2100, 4, EffectLayer.Waist);

					}
				}

				//OldCode
				//Corpse toChannel = null;

				//foreach (Item item in Caster.GetItemsInRange(3))
				//{
				//	if (item is Corpse && !((Corpse)item).Channeled)
				//	{
				//		toChannel = (Corpse)item;
				//		break;
				//	}
				//}

				//int max, min, mana, number;

				//if (toChannel != null)
				//{
				//	min = 1 + (int)(Caster.Skills[SkillName.SpiritSpeak].Value * 0.25);
				//	max = min + 4;
				//	mana = 0;
				//	number = 1061287; // You channel energy from a nearby corpse to heal your wounds.
				//}
				//else
				//{
				//	min = 1 + (int)(Caster.Skills[SkillName.SpiritSpeak].Value * 0.25);
				//	max = min + 4;
				//	mana = 10;
				//	number = 1061286; // You channel your own spiritual energy to heal your wounds.
				//}
			}
		}
	}
}
