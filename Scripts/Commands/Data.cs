
namespace Server.Commands
{
	public class Data
	{
		public static void Initialize()
		{
			CommandSystem.Register("DbStats", AccessLevel.Administrator, new CommandEventHandler(DbStats_OnCommand));
		}

        [Usage("DbStats")]
		private static void DbStats_OnCommand(CommandEventArgs e)
		{
			using ServerContext context = new ServerContext("Saves/current.db");
			int itemCount = context.Items.Count();
			int itemTypeCount = context.ItemTypes.Count();

			e.Mobile.SendMessage($"{itemCount} item(s), {itemTypeCount} itemType(s) in database.");
		}
	}
}