using System;
using System.Xml;
using Server;

namespace Server.Regions
{
	public class CastleRegion : GuardedRegion
	{
		public override Type DefaultGuardType
		{
			get
			{
				return typeof(Mobiles.CastleRoyalGuard);
			}
		}

		public CastleRegion(XmlElement xml, Map map, Region parent) : base(xml, map, parent)
		{
		}

		public override bool AllowHousing(Mobile from, Point3D p)
		{
			return true;
		}
		public override void OnEnter(Mobile m)
		{
			m.SendMessage("You have entered a housing area.");
		}

		public override void OnExit(Mobile m)
		{
			m.SendMessage("You have exited the housing area.");
		}
	}
}
