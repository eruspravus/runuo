using System;
using System.Text;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.ConPVP
{
	public class Participant
	{
		private DuelContext m_Context;
		private DuelPlayer[] m_Players;
		private TournyParticipant m_TournyPart;

		public int Count { get { return m_Players.Length; } }
		public DuelPlayer[] Players { get { return m_Players; } }
		public DuelContext Context { get { return m_Context; } }
		public TournyParticipant TournyPart { get { return m_TournyPart; } set { m_TournyPart = value; } }

		public DuelPlayer Find(Mobile mob)
		{
			if (mob is PlayerMobile)
			{
				PlayerMobile pm = (PlayerMobile)mob;

				if (pm.DuelContext == m_Context && pm.DuelPlayer.Participant == this)
					return pm.DuelPlayer;

				return null;
			}

			for (int i = 0; i < m_Players.Length; ++i)
			{
				if (m_Players[i] != null && m_Players[i].Mobile == mob)
					return m_Players[i];
			}

			return null;
		}

		public bool Contains(Mobile mob)
		{
			return (Find(mob) != null);
		}

		public void Broadcast(int hue, string message, string nonLocalOverhead, string localOverhead)
		{
			for (int i = 0; i < m_Players.Length; ++i)
			{
				if (m_Players[i] != null)
				{
					if (message != null)
						m_Players[i].Mobile.SendMessage(hue, message);

					if (nonLocalOverhead != null)
						m_Players[i].Mobile.NonlocalOverheadMessage(Network.MessageType.Regular, hue, false, String.Format(nonLocalOverhead, m_Players[i].Mobile.Name, m_Players[i].Mobile.Female ? "her" : "his"));

					if (localOverhead != null)
						m_Players[i].Mobile.LocalOverheadMessage(Network.MessageType.Regular, hue, false, localOverhead);
				}
			}
		}

		public int FilledSlots
		{
			get
			{
				int count = 0;

				for (int i = 0; i < m_Players.Length; ++i)
				{
					if (m_Players[i] != null)
						++count;
				}

				return count;
			}
		}

		public bool HasOpenSlot
		{
			get
			{
				for (int i = 0; i < m_Players.Length; ++i)
				{
					if (m_Players[i] == null)
						return true;
				}

				return false;
			}
		}

		public bool Eliminated
		{
			get
			{
				for (int i = 0; i < m_Players.Length; ++i)
				{
					if (m_Players[i] != null && !m_Players[i].Eliminated)
						return false;
				}

				return true;
			}
		}

		public string NameList
		{
			get
			{
				StringBuilder sb = new StringBuilder();

				for (int i = 0; i < m_Players.Length; ++i)
				{
					if (m_Players[i] == null)
						continue;

					Mobile mob = m_Players[i].Mobile;

					if (sb.Length > 0)
						sb.Append(", ");

					sb.Append(mob.Name);
				}

				if (sb.Length == 0)
					return "Empty";

				return sb.ToString();
			}
		}

		public int Wins { get; set; }

		public void Nullify(DuelPlayer player)
		{
			if (player == null)
				return;

			int index = Array.IndexOf(m_Players, player);

			if (index == -1)
				return;

			m_Players[index] = null;
		}

		public void Remove(DuelPlayer player)
		{
			if (player == null)
				return;

			int index = Array.IndexOf(m_Players, player);

			if (index == -1)
				return;

			DuelPlayer[] old = m_Players;
			m_Players = new DuelPlayer[old.Length - 1];

			for (int i = 0; i < index; ++i)
				m_Players[i] = old[i];

			for (int i = index + 1; i < old.Length; ++i)
				m_Players[i - 1] = old[i];
		}

		public void Remove(Mobile player)
		{
			Remove(Find(player));
		}

		public void Add(Mobile player)
		{
			if (Contains(player))
				return;

			for (int i = 0; i < m_Players.Length; ++i)
			{
				if (m_Players[i] == null)
				{
					m_Players[i] = new DuelPlayer(player, this);
					return;
				}
			}

			Resize(m_Players.Length + 1);
			m_Players[m_Players.Length - 1] = new DuelPlayer(player, this);
		}

		public void Resize(int count)
		{
			DuelPlayer[] old = m_Players;
			m_Players = new DuelPlayer[count];

			if (old != null)
			{
				int ct = 0;

				for (int i = 0; i < old.Length; ++i)
				{
					if (old[i] != null && ct < count)
						m_Players[ct++] = old[i];
				}
			}
		}

		public Participant(DuelContext context, int count)
		{
			m_Context = context;
			//m_Stakes = new StakesContainer( context, this );
			Resize(count);
		}
	}

	public class DuelPlayer
	{
		private Mobile m_Mobile;
		private bool m_Eliminated;
		private bool m_Ready;
		private Participant m_Participant;
		private int bet, orgHits, orgStam, orgMana;


		public Mobile Mobile { get { return m_Mobile; } }
		public bool Ready { get { return m_Ready; } set { m_Ready = value; } }
		public bool Eliminated { get { return m_Eliminated; } set { m_Eliminated = value; if (m_Participant.Context.m_Tournament != null && m_Eliminated) { m_Participant.Context.m_Tournament.OnEliminated(this); m_Mobile.SendEverything(); } } }
		public Participant Participant { get { return m_Participant; } set { m_Participant = value; } }
		public int Bet { get { return bet; } set { bet = value; } }
		public int StartHits
		{
			get { return orgHits; }
		}
		public int StartStam
		{
			get { return orgStam; }
		}
		public int StartMana
		{
			get { return orgMana; }
		}

		public List<Item> Items { get; internal set; }

		public DuelPlayer(Mobile mob, Participant p)
		{
			m_Mobile = mob;
			m_Participant = p;

			Items = new List<Item>();

			if (mob is PlayerMobile)
				((PlayerMobile)mob).DuelPlayer = this;
		}

		public void SetSkillTemplate()
		{
			PlayerMobile pm = m_Mobile as PlayerMobile;
			if (pm == null)
				return;

			TimeSpan autoTieSpan = TimeSpan.FromMinutes(DuelContext.AutoTieMinutes);
			DuelTemplate template = pm.GetCurrentTemplate();

			foreach (var skillPair in template.Skills)
			{
				pm.AddSkillMod(new TimedSkillMod(skillPair.Key, false, skillPair.Value, autoTieSpan));
			}

			/*pm.AddSkillMod(new TimedSkillMod(SkillName.Magery, false, 100.0, autoTieSpan));
			pm.AddSkillMod(new TimedSkillMod(SkillName.Meditation, false, 100.0, autoTieSpan));
			pm.AddSkillMod(new TimedSkillMod(SkillName.EvalInt, false, 100.0, autoTieSpan));
			pm.AddSkillMod(new TimedSkillMod(SkillName.MagicResist, false, 100.0, autoTieSpan));
			pm.AddSkillMod(new TimedSkillMod(SkillName.Wrestling, false, 100.0, autoTieSpan));
			pm.AddSkillMod(new TimedSkillMod(SkillName.Anatomy, false, 100.0, autoTieSpan));
			pm.AddSkillMod(new TimedSkillMod(SkillName.Healing, false, 100.0, autoTieSpan));*/

			orgHits = pm.Hits;
			orgStam = pm.Stam;
			orgMana = pm.Mana;

			pm.AddStatMod(new StatMod(StatType.Str, "DuelStr", template.Str - pm.RawStr, TimeSpan.FromMinutes(DuelContext.AutoTieMinutes)));
			pm.AddStatMod(new StatMod(StatType.Dex, "DuelDex", template.Dex - pm.RawDex, TimeSpan.FromMinutes(DuelContext.AutoTieMinutes)));
			pm.AddStatMod(new StatMod(StatType.Int, "DuelInt", template.Int - pm.RawInt, TimeSpan.FromMinutes(DuelContext.AutoTieMinutes)));


			pm.Hits = pm.HitsMax;
			pm.Stam = pm.StamMax;
			pm.Mana = pm.ManaMax;
		}
	}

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
