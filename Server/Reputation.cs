using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
	public class ReputationValues : ISerializable
	{
		private Mobile mobile;
		private Dictionary<int, int> values;

		public int TypeReference => throw new NotImplementedException();

		public int SerialIdentity => throw new NotImplementedException();

		public void Serialize(GenericWriter writer)
		{
			writer.Write(values.Count);
			foreach (var repValue in values)
			{
				writer.Write(repValue.Key);
				writer.Write(repValue.Value);
			}
		}
		public ReputationValues(Mobile owner)
		{
			mobile = owner;
		}
		public ReputationValues(Mobile owner, GenericReader reader)
		{
			mobile = owner;
			int count = reader.ReadInt();

			values = new Dictionary<int, int>(count);
			for (int i = 0; i < count; i++)
			{
				values.Add(reader.ReadInt(), reader.ReadInt());
			}
		}

		public int GetNotoriety(ReputationValues target)
		{
			int reputation = 0;
			foreach (var keyPair in values)
			{
				if (target.values.ContainsKey(keyPair.Key))
				{
					Reputation rep = Reputation.List[keyPair.Key];
					int targetValue = target.values[keyPair.Key];
					int sourceValue = keyPair.Value;

					decimal valuesDifference = Math.Abs(targetValue - sourceValue);
				}
			}
			return reputation;
		}
	}
	public class Reputation : ISerializable
	{
		private int m_Id;

		protected Reputation(int Id)//serialization ctor
		{
			m_Id = Id;
			m_ReputationList.Add(m_Id, this);
			if (m_Id + 1 > m_NextID)
				m_NextID = m_Id + 1;
		}

		protected Reputation()
		{
			m_Id = m_NextID++;
			m_ReputationList.Add(m_Id, this);
		}
		int ISerializable.TypeReference
		{
			get { return 0; }
		}

		int ISerializable.SerialIdentity
		{
			get { return m_Id; }
		}

		public void Deserialize(GenericReader reader)
		{
			Name = reader.ReadString();
		}
		public void Serialize(GenericWriter writer)
		{
			writer.Write(Name);

		}

		private static Dictionary<int, Reputation> m_ReputationList = new Dictionary<int, Reputation>();
		private static int m_NextID = 1;

		public static Dictionary<int, Reputation> List
		{
			get
			{
				return m_ReputationList;
			}
		}

		public string Name { get; set; }
	}
}
