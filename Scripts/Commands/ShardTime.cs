using System;

namespace Server.Commands
{
	public class ShardTime
	{
		public static void Initialize()
		{
			CommandSystem.Register( "Time", AccessLevel.Player, new CommandEventHandler( Time_OnCommand ) );
			CommandSystem.Register( "GameTime", AccessLevel.Player, new CommandEventHandler( GameTime_OnCommand ) );
		}

		[Usage( "Time" )]
		[Description( "Returns the server's local time." )]
		private static void Time_OnCommand( CommandEventArgs e )
		{
			e.Mobile.SendMessage( DateTime.UtcNow.ToString() );
		}

		[Usage( "GameTime" )]
		[Description( "Returns the ultima game time." )]
		private static void GameTime_OnCommand( CommandEventArgs e )
		{
			int hours, minutes;
			Server.Items.Clock.GetTime( e.Mobile.Map, e.Mobile.X, e.Mobile.Y, out hours, out minutes );

			e.Mobile.SendMessage( $"{hours} {minutes}" );
		}
	}
}