using System;
using Server;
using Server.Gumps;
using Server.Network;
using Server.Commands;
using Server.Engines.ConPVP;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Gumps
{
	public class DuelTemplateGump : Gump
	{
		private Mobile caller;
		private DuelContext context;

		public Mobile From { get { return caller; } }
		public DuelContext Context { get { return context; } }

		public DuelTemplateGump(Mobile from, DuelContext duelContext) : this()
		{
			caller = from;
			context = duelContext;
			PlayerMobile fromPlayer = caller as PlayerMobile;
			DuelPlayer duelPlayer = fromPlayer.DuelPlayer;
			int skillCap = context.DuelSettings.SkillSet.Index == 0 ? 700 : 500;

			//Shell
			AddBackground(34, 33, 390, 497, 5054);
			AddLabel(57, 45, 0, @"Template Setup");
			AddImage(160, 40, 10420);
			AddImageTiled(217, 52, 139, 15, 10100);
			AddImage(356, 40, 10430);
            AddButton(338, 499, 247, 248, 0, GumpButtonType.Reply, 0);

			//AddButton(55, 500, 208, 209, 0, GumpButtonType.Reply, 0);
			//AddLabel(80, 500, 0, @"Copy Character Skills");

			//Skills
			AddBackground(50, 69, 356, 307, 9350);
			AddLabel(57, 70, 1900, @"Skills");

			int ySkillLoc = 100;
			foreach (Skill skill in fromPlayer.Skills)
            {
				if (skill.Base > 0D)
				{
					AddButton(60, ySkillLoc, 3, 4, 0, GumpButtonType.Reply, 0);  //Remove
					AddLabel(80, ySkillLoc - 4, 0, skill.Name);
					AddLabel(330, ySkillLoc - 4, 1900, skill.Base.ToString());
					AddButton(285, ySkillLoc, 2223, 2223, 0, GumpButtonType.Reply, 0);
					AddButton(305, ySkillLoc, 9706, 9707, 0, GumpButtonType.Reply, 0);
					AddButton(360, ySkillLoc, 9702, 9703, 0, GumpButtonType.Reply, 0);
					AddButton(380, ySkillLoc, 2224, 2224, 0, GumpButtonType.Reply, 0);
					ySkillLoc += 30;
				}
			}

			if (fromPlayer.Skills.Total < skillCap)
				AddButton(62, 146, 55, 248, 0, GumpButtonType.Reply, 0); //Add

			AddLabel(360, 343, 1900, skillCap.ToString());
			AddLabel(285, 343, 0, @"Max Skills");
			AddLabel(360, 318, 1900, (skillCap - fromPlayer.Skills.Total/10).ToString());
			AddLabel(285, 318, 0, @"Remaining");

			//Stats
			AddBackground(52, 389, 356, 103, 9350);
			AddLabel(66, 411, 0, @"Strength");
			AddButton(175, 413, 9706, 9707, 0, GumpButtonType.Reply, 0);
			AddButton(230, 413, 9702, 9703, 0, GumpButtonType.Reply, 0);
			AddLabel(200, 411, 1900, fromPlayer.RawStr.ToString());
			AddLabel(65, 436, 0, @"Dexterety");
			AddButton(175, 436, 9706, 9707, 0, GumpButtonType.Reply, 0);
			AddButton(230, 438, 9702, 9703, 0, GumpButtonType.Reply, 0);
			AddLabel(200, 436, 1900, fromPlayer.RawDex.ToString());
			AddLabel(65, 461, 0, @"Intelligence");
			AddButton(175, 462, 9706, 9707, 0, GumpButtonType.Reply, 0);
			AddButton(230, 463, 9702, 9703, 0, GumpButtonType.Reply, 0);
			AddLabel(200, 461, 1900, fromPlayer.RawInt.ToString());
			AddLabel(365, 461, 1900, fromPlayer.StatCap.ToString());
			AddLabel(290, 461, 0, @"Max Stat");
			AddLabel(365, 436, 1900, (fromPlayer.StatCap - fromPlayer.RawStatTotal).ToString());
			AddLabel(290, 436, 0, @"Remaining");
			AddLabel(59, 390, 1900, @"Stats");
			AddButton(153, 414, 2223, 2223, 0, GumpButtonType.Reply, 0);
			AddButton(153, 437, 2223, 2223, 0, GumpButtonType.Reply, 0);
			AddButton(153, 463, 2223, 2223, 0, GumpButtonType.Reply, 0);
			AddButton(250, 414, 2224, 2224, 0, GumpButtonType.Reply, 0);
			AddButton(250, 439, 2224, 2224, 0, GumpButtonType.Reply, 0);
			AddButton(250, 464, 2224, 2224, 0, GumpButtonType.Reply, 0);
		}

		public DuelTemplateGump() : base(0, 0)
		{
			this.Closable = true;
			this.Disposable = true;
			this.Dragable = true;
			this.Resizable = false;
		}

		private int GetButtonID(int first, int secound = 0, int third = 0, int fourth = 0)
		{
			return this.GetButtonID(new byte[] { (byte)first, (byte)secound, (byte)third, (byte)fourth });
		}
		private int GetButtonID(byte[] bytes)
		{
			return BitConverter.ToInt32(bytes, 0);
		}

		public override void OnResponse(NetState sender, RelayInfo info)
		{
			if (Context == null)
				return;
			if (!Context.Registered)
				return;

            Mobile from = sender.Mobile;
            PlayerMobile pm = from as PlayerMobile;
			if (info.ButtonID == 0) // CloseGump
			{
				from.CloseGump(typeof(DuelGump));
				from.SendGump(new DuelGump(from, context));
				return;
			}

                //byte[] buttonBytes = BitConverter.GetBytes(info.ButtonID);
                //from.SendMessage(buttonBytes[0] + ";" + buttonBytes[1] + ";" + buttonBytes[2] + ";" + buttonBytes[3]);

                //switch (buttonBytes[0])
                //{
                //	case 1: //Main Functions
                //		{
                //			switch (buttonBytes[1]) //Ready
                //			{
                //				case 0:
                //					{
                //						bool ready = !pm.DuelPlayer.Ready; //buttonBytes[2] == 0;
                //						if (pm != null)
                //						{
                //							pm.DuelPlayer.Ready = ready;

                //							foreach (Participant p in context.Participants)
                //							{
                //								if (p == null)
                //									continue;

                //								foreach (DuelPlayer dp in p.Players)
                //								{
                //									if (dp == null)
                //										continue;
                //									if (dp.Mobile == null)
                //										continue;

                //									dp.Mobile.SendMessage(pm.Name + " is ready.");
                //									dp.Mobile.CloseGump(typeof(DuelGump));
                //									dp.Mobile.SendGump(new DuelGump(dp.Mobile, context));
                //								}
                //							}
                //						}
                //						break;
                //					}
                //				case 1:
                //					{
                //						//Show Skills
                //						break;
                //					}
                //			}
                //			break;
                //		}
                //	case 2: //Kick Player
                //		{
                //			int participantIndex = buttonBytes[1];
                //			Participant participant = (Participant)context.Participants[participantIndex];
                //			if (participant == null)
                //			{
                //				from.SendMessage("participant failed " + participantIndex);
                //				return;
                //			}

                //			int playerIndex = buttonBytes[2];
                //			DuelPlayer duelPalyer = participant.Players[playerIndex];
                //			if (duelPalyer == null)
                //			{
                //				from.SendMessage("duelPalyer failed " + playerIndex);
                //				return;
                //			}

                //			Mobile mobile = duelPalyer.Mobile;
                //			if (mobile == null)
                //			{
                //				from.SendMessage("mobile failed ");
                //				return;
                //			}

                //			PlayerMobile playerMobile = (PlayerMobile)mobile;
                //			if (playerMobile == null)
                //			{
                //				from.SendMessage("playerMobile failed ");
                //				return;
                //			}

                //			participant.Players[playerIndex] = null;
                //			playerMobile.DuelPlayer = null;

                //			mobile.SendMessage("You have been removed from the duel.");
                //			mobile.CloseGump(typeof(DuelGump));

                //			foreach (Participant p in context.Participants)
                //			{
                //				if (p == null)
                //					continue;

                //				foreach (DuelPlayer dp in p.Players)
                //				{
                //					if (dp == null)
                //						continue;
                //					if (dp.Mobile == null)
                //						continue;

                //					dp.Mobile.SendMessage(mobile.Name + " have been removed from the duel.");
                //					dp.Mobile.CloseGump(typeof(DuelGump));
                //					dp.Mobile.SendGump(new DuelGump(dp.Mobile, context));
                //				}
                //			}

                //			break;
                //		}
                //	case 3: //Add Player
                //		{
                //			int participantIndex = buttonBytes[1];
                //			Participant participant = (Participant)context.Participants[participantIndex];
                //			if (participant == null)
                //			{
                //				from.SendMessage("participant failed " + participantIndex);
                //				return;
                //			}

                //			from.Target = new ParticipantTarget(context, participant);
                //			from.SendMessage("Target a player.");

                //			break;
                //		}
                //	case 4: //Potions
                //		{
                //			int potionType = buttonBytes[1];
                //			if (potionType < 0 || potionType > 6)
                //				return;

                //			int potionAction = buttonBytes[2];
                //			switch (potionAction)
                //			{
                //				case 0: //Remove
                //					{
                //						context.Ruleset.PotionCount[potionType] -= 5;
                //						if (context.Ruleset.PotionCount[potionType] < 0)
                //							context.Ruleset.PotionCount[potionType] = 0;
                //						break;
                //					}
                //				case 1: //Add
                //					{
                //						context.Ruleset.PotionCount[potionType] += 5;
                //						if (context.Ruleset.PotionCount[potionType] > 99)
                //							context.Ruleset.PotionCount[potionType] = 99;
                //						break;
                //					}

                //				default:
                //					break;
                //			}

                //			foreach (Participant p in context.Participants)
                //			{
                //				if (p == null)
                //					continue;

                //				foreach (DuelPlayer dp in p.Players)
                //				{
                //					if (dp == null)
                //						continue;
                //					if (dp.Mobile == null)
                //						continue;

                //					dp.Mobile.CloseGump(typeof(DuelGump));
                //					dp.Mobile.SendGump(new DuelGump(dp.Mobile, context));
                //				}
                //			}

                //			break;
                //		}
                //	case 5: //Duel Settings
                //		{
                //			int settingIndex = buttonBytes[1];
                //			bool isNext = buttonBytes[2] == 1;

                //			from.SendMessage(settingIndex + ";" + isNext + ";" + context.DuelSettings.Size.Index);
                //			switch (settingIndex)
                //			{
                //				case 0:
                //					{
                //						if (isNext) { context.DuelSettings.Size.Next(); } else { context.DuelSettings.Size.Prev(); }
                //						from.SendMessage(context.DuelSettings.Size.Index.ToString());
                //						break;
                //					}
                //				case 1:
                //					{
                //						if (isNext) { context.DuelSettings.Wins.Next(); } else { context.DuelSettings.Wins.Prev(); }
                //						break;
                //					}
                //				case 2:
                //					{
                //						if (isNext) { context.DuelSettings.SkillSet.Next(); } else { context.DuelSettings.SkillSet.Prev(); }
                //						break;
                //					}
                //				case 3:
                //					{
                //						if (isNext) { context.DuelSettings.EndOn.Next(); } else { context.DuelSettings.EndOn.Prev(); }
                //						break;
                //					}

                //				default:
                //					break;
                //			}
                //			context.RefreshGumps();
                //			break;
                //		}
                //}
            }
	}
}
