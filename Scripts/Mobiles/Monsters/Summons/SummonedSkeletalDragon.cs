using System;
using Server;
using Server.Items;

namespace Server.Mobiles
{
	[CorpseName( "risen corpse" )]
	public class SummonedSkeletalDragon : BaseCreature
	{
		[Constructable]
		public SummonedSkeletalDragon(BaseCreature risenCreature) : base( AIType.AI_Mage, FightMode.Closest, 10, 1, 0.2, 0.4 )
		{
			Name = risenCreature.Name + " reincarnated";
			Body = risenCreature.Body;
			BaseSoundID = risenCreature.BaseSoundID;
			Hue = 0x835;

			SetStr(risenCreature.Str-(risenCreature.Str / 4), risenCreature.Str);
			SetDex(risenCreature.Dex-(risenCreature.Dex / 5), risenCreature.Dex);
			SetInt(risenCreature.Int-(risenCreature.Int / 5), risenCreature.Int);

			SetHits(risenCreature.Hits - (risenCreature.Hits / 5), risenCreature.Hits);

			SetDamage(risenCreature.DamageMin, risenCreature.DamageMax);

			SetDamageType( ResistanceType.Physical, risenCreature.Resistances[(int)ResistanceType.Physical]);
			SetDamageType( ResistanceType.Fire, risenCreature.Resistances[(int)ResistanceType.Fire]);

			SetResistance( ResistanceType.Physical, risenCreature.Resistances[(int)ResistanceType.Physical]);
			SetResistance( ResistanceType.Fire, risenCreature.Resistances[(int)ResistanceType.Fire]);
			SetResistance( ResistanceType.Cold, risenCreature.Resistances[(int)ResistanceType.Cold]);
			SetResistance( ResistanceType.Poison, risenCreature.Resistances[(int)ResistanceType.Poison]);
			SetResistance( ResistanceType.Energy, risenCreature.Resistances[(int)ResistanceType.Energy]);

			SetSkill( SkillName.EvalInt, risenCreature.Skills[SkillName.EvalInt].Value);
			SetSkill( SkillName.Magery, risenCreature.Skills[SkillName.Magery].Value);
			SetSkill( SkillName.MagicResist, risenCreature.Skills[SkillName.MagicResist].Value);
			SetSkill( SkillName.Tactics, risenCreature.Skills[SkillName.Tactics].Value);
			SetSkill( SkillName.Wrestling, risenCreature.Skills[SkillName.Wrestling].Value);
			SetSkill( SkillName.Swords, risenCreature.Skills[SkillName.Swords].Value);
			SetSkill( SkillName.Anatomy, risenCreature.Skills[SkillName.Anatomy].Value);
			////SetSkill( SkillName.Necromancy, risenCreature.Skills[SkillName.Necromancy].Value);
			SetSkill( SkillName.SpiritSpeak, risenCreature.Skills[SkillName.SpiritSpeak].Value);

			Hits = HitsMax / 3;
			Fame = risenCreature.Fame;
			Karma = risenCreature.Karma;
			ControlSlots = 1+Math.Max(Math.Min((int)Math.Floor((risenCreature.HitsMax - 100f) * .01f), 4), 0);
			hasBreath = risenCreature.HasBreath;
			breathColdDamage = risenCreature.BreathColdDamage;
			//Always converted to cold.
			if (risenCreature.BreathFireDamage > risenCreature.BreathColdDamage)
				breathColdDamage = risenCreature.BreathFireDamage;

			dispelDifficulty = risenCreature.Skills[SkillName.MagicResist].Value + 20;

			VirtualArmor = risenCreature.VirtualArmor;
		}

		double dispelDifficulty = 0;
		public override double DispelDifficulty { get { return dispelDifficulty; } }
		public override double DispelFocus { get { return 15.0; } }

		public override bool DeleteCorpseOnDeath { get { return true; } }
		public override bool ReacquireOnMovement{ get{ return true; } }

		bool hasBreath = false;
		public override bool HasBreath{ get{ return hasBreath; } } // fire breath enabled
		public override int BreathFireDamage{ get{ return 0; } }
		int breathColdDamage = 0;
		public override int BreathColdDamage{ get{ return breathColdDamage; } }
		public override int BreathEffectHue{ get{ return 0x480; } }
		public override double BonusPetDamageScalar{ get{ return (Core.SE)? 3.0 : 1.0; } }
		// TODO: Undead summoning?

		public override bool AutoDispel{ get{ return true; } }
		public override Poison PoisonImmune{ get{ return Poison.Lethal; } }
		public override bool BleedImmune{ get{ return true; } }

		public SummonedSkeletalDragon( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}
