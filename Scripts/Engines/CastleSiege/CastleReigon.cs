using Server.Guilds;
using Server.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Server.Engines.CastleSiege
{
	public class CastleReigon : BaseRegion
	{
		private Castle castle;

		public CastleReigon(XmlElement xml, Map map, Region parent) : base(xml, map, parent)
		{
		}
		public Castle Castle
		{
			get { return castle; }
			set
			{
				castle = value;
			}
		}
	}
}
