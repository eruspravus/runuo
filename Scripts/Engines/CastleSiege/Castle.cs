using Server.Guilds;
using Server.Mobiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Engines.CastleSiege
{
	public class Castle
	{
		public static Castle[] List = new Castle[] {
			new Castle("Blackthorn Castle", new Rectangle2D(0, 0, 0, 0)),
			new Castle("Royal Stables Castle", new Rectangle2D(1332, 1747, 23, 23)),
			new Castle("Eastern Castle", new Rectangle2D(0, 0, 0, 0))
		};

		private string name = string.Empty;
		private Guild owner;

		public string Name
		{
			get { return name; }
			set
			{
				name = value;
			}
		}
		public Guild Owner
		{
			get { return owner; }
			set
			{
				owner = value;
			}
		}

		private Castle(string name, Rectangle2D location)
		{

		}

		internal void OnChallengeAccepted(PlayerMobile m_From)
		{
			throw new NotImplementedException();
		}
	}
}
