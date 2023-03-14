using Server.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Commands
{
	public class PouchCommand
	{
		public static void Initialize()
		{
			CommandSystem.Register("Pouch", AccessLevel.Player, new CommandEventHandler(Pouch_OnCommand));
		}

		[Usage("Pouch")]
		[Description("Finds a trapped pouch in backpack and detonates it.")]
		private static void Pouch_OnCommand(CommandEventArgs e)
		{
			if (e.Mobile.CheckAlive())
			{
				Pouch pouchToTrigger = Pouch.FindPouch(e.Mobile.Backpack, true);
				pouchToTrigger.Open(e.Mobile);
			}
		}
	}
}
