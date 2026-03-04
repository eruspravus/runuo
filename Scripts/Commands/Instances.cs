using Server.Items;
using Server.Misc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Commands
{
	public class InstanceCommands
	{
		public static void Initialize()
		{
			CommandSystem.Register("Instances", AccessLevel.GameMaster, new CommandEventHandler(Instances_OnCommand));
		}

		[Usage("Instances")]
		[Description("List all running instances.")]
		private static void Instances_OnCommand(CommandEventArgs e)
		{
			e.Mobile.SendMessage($"{Map.InstanceMaps.Count} instance(s) running.");
			foreach (Map instanceMap in Map.InstanceMaps)
				e.Mobile.SendMessage($"({instanceMap.MapIndex}) {instanceMap.Name}");
		}
	}
}
