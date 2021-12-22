using Server.Commands;
using Server.Guilds;
using Server.Mobiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Engines.CastleSiege
{
	public class Generator
	{
		public static void Initialize()
		{
			CommandSystem.Register("GenerateCastles", AccessLevel.Administrator, new CommandEventHandler(GenerateCastles_OnCommand));
		}

		public static void GenerateCastles_OnCommand(CommandEventArgs e)
		{
			//Mobile lordBlackthorn = new ChaosGuard();
			//lordBlackthorn.Name = "Blackthorn";
			//lordBlackthorn.Fame = 25000;
			//lordBlackthorn.MoveToWorld(new Point3D(1525, 1426, 15), Map.Felucca);

			Guild blackthornGuild = new Guild(e.Mobile, "Blackthorn", "TB");
			TownCastle blackthornCastle = new BlackthornCastle(blackthornGuild);
			blackthornCastle.Name = "Blackthorn Castle";
			blackthornCastle.MoveToWorld(new Point3D(1525, 1426, 15), Map.Felucca);
		}
	}
}
