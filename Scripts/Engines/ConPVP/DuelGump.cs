using System;
using Server.Gumps;
using Server.Mobiles;

namespace Server.Engines.ConPVP
{
	public class DuelGump : Gump
	{
		private Mobile from;
		private DuelContext context;

		private const int LabelColor32 = 0xFFFFFF;
		private const int BlackColor32 = 0x000008;

		public Mobile From { get { return from; } }
		public DuelContext Context { get { return context; } }

		public DuelGump(Mobile fromMobile, DuelContext duelContext) : base(50, 50)
		{
			from = fromMobile;
			context = duelContext;

			from.CloseGump(typeof(DuelGump));
			from.CloseGump(typeof(RulesetGump));
			from.CloseGump(typeof(DuelContextGump));
			from.CloseGump(typeof(ParticipantGump));

			AddBackground(1, 1, 800, 600, 9270);
			//AddCheck(35, 22, )

			AddHtml(60, 105, 250, 20, Color("Test", LabelColor32), false, false);
		}
		public string Center(string text)
		{
			return String.Format("<CENTER>{0}</CENTER>", text);
		}

		public string Color(string text, int color)
		{
			return String.Format("<BASEFONT COLOR=#{0:X6}>{1}</BASEFONT>", color, text);
		}
	}
}
