namespace Server.Engines.ConPVP
{
	public class DuelTemplate
	{
		public static readonly DuelTemplate Default = new DuelTemplate()
		{
			name = "Heal Mage",
			skillValues = new Dictionary<SkillName, double>() {
				{ SkillName.Magery, 100.0D },
				{ SkillName.Meditation, 100.0D },
				{ SkillName.EvalInt, 100.0D },
				{ SkillName.MagicResist, 100.0D },
				{ SkillName.Wrestling, 100.0D },
				{ SkillName.Anatomy, 100.0D },
				{ SkillName.Healing, 100.0D }
			 },
			statValues = new Dictionary<StatType, int>() {
				{ StatType.Str, 90 },
				{ StatType.Dex, 35 },
				{ StatType.Int, 100 },
			}
		};
		public static readonly SkillName[] AllowedSkills = new SkillName[] {
		SkillName.Alchemy,
		SkillName.Anatomy,
		SkillName.AnimalLore,
		SkillName.AnimalTaming,
		SkillName.Archery,
		SkillName.EvalInt,
		SkillName.Fencing,
		SkillName.Focus,
		SkillName.Discordance,
		SkillName.Healing,
		SkillName.Inscribe,
		SkillName.Lumberjacking,
		SkillName.Macing,
		SkillName.Magery,
		SkillName.MagicResist,
		SkillName.Meditation,
		SkillName.Parry,
		SkillName.Poisoning,
		SkillName.SpiritSpeak,
		SkillName.Stealing,
		SkillName.Tactics,
		SkillName.Veterinary,
		SkillName.Swords,
		SkillName.Wrestling
		 };

		private string name;
		private Dictionary<SkillName, double> skillValues;
		private Dictionary<StatType, int> statValues;

		public Dictionary<SkillName, double> Skills { get => skillValues; }
		public Dictionary<StatType, int> Stats { get => statValues; }
		public int Str { get => Stats[StatType.Str]; }
		public int Dex { get => Stats[StatType.Dex]; }
		public int Int { get => Stats[StatType.Int]; }
		public int StatTotal { get { return Str + Dex + Int; } }
		public double SkillTotal
		{
			get
			{
				double skillTotal = 0D;
				foreach (var pair in skillValues)
					skillTotal += pair.Value;
				return skillTotal;
			}
		}

		public string Name { get => name; set => name = value; }

		internal static DuelTemplate Read(GenericReader reader)
		{
			var duelTemp = new DuelTemplate();
			int version = reader.ReadInt();

			switch (version)
			{
				case 0:
					{
						break;
					}
			}

			duelTemp.name = reader.ReadString();
			duelTemp.statValues = new Dictionary<StatType, int>(3);
			duelTemp.Stats.Add(StatType.Str, reader.ReadInt());
			duelTemp.Stats.Add(StatType.Dex, reader.ReadInt());
			duelTemp.Stats.Add(StatType.Int, reader.ReadInt());

			int skillCount = reader.ReadInt();
			duelTemp.skillValues = new Dictionary<SkillName, double>(skillCount);
			for (var i = 0; i < skillCount; i++)
			{
				duelTemp.skillValues.Add((SkillName)reader.ReadInt(), reader.ReadDouble());
			}

			return duelTemp;
		}

		internal void Write(GenericWriter writer)
		{
			writer.Write((int)0); // version

			writer.Write(name);
			writer.Write(Str);
			writer.Write(Dex);
			writer.Write(Int);

			writer.Write(skillValues.Count);
			foreach (var key in skillValues.Keys)
			{
				writer.Write((int)key);
				writer.Write(skillValues[key]);
			}
		}
	}
}