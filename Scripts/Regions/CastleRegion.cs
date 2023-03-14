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
			return false;
		}
	}
}
