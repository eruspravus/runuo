using System;
using System.Xml;
using Server;

namespace Server.Regions
{
	public class CombatRegion : BaseRegion
	{
		public CombatRegion( XmlElement xml, Map map, Region parent ) : base( xml, map, parent )
		{
		}
	}
	public class PracticeDuelRegion : CombatRegion
	{
		public override bool IsFreeConsume { get => true; protected set => base.IsFreeConsume = value; }
		public PracticeDuelRegion( XmlElement xml, Map map, Region parent ) : base( xml, map, parent )
		{
		}
	}
}