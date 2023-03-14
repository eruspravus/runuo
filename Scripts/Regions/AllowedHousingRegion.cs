using System;
using System.Xml;
using Server;

namespace Server.Regions
{
	public class AllowedHousingRegion : BaseRegion
	{
		private string allowedHouseTypes = "town";
		public string AllowedHouseTypes { get { return allowedHouseTypes; } set { allowedHouseTypes = value; } }



		public AllowedHousingRegion( XmlElement xml, Map map, Region parent ) : base( xml, map, parent )
		{
		}

		public override bool AllowHousing( Mobile from, Point3D p )
		{
			return true;
		}
		public override void OnEnter(Mobile m)
		{
			m.SendMessage("You have entered a " + AllowedHouseTypes + " housing area.");
		}

		public override void OnExit(Mobile m)
		{
			m.SendMessage("You have exited the " + AllowedHouseTypes + " housing area.");
		}
	}
}
