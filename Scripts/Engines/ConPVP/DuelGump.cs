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
	public class DuelGump : Gump
	{
		private Mobile caller;
		private DuelContext context;

		public Mobile From { get { return caller; } }
		public DuelContext Context { get { return context; } }

		//public static void Initialize()
		//      {
		//          CommandSystem.Register("DuelGump", AccessLevel.Administrator, new CommandEventHandler(DuelGump_OnCommand));
		//      }

		//      [Usage("DuelGump")]
		//      [Description("Makes a call to your custom gump.")]
		//      public static void DuelGump_OnCommand(CommandEventArgs e)
		//      {
		//          var caller = e.Mobile;

		//          if (caller.HasGump(typeof(DuelGump)))
		//              caller.CloseGump(typeof(DuelGump));
		//          caller.SendGump(new DuelGump(caller));
		//      }

		public DuelGump(Mobile from, DuelContext duelContext, int old = -1) : this()
		{
			caller = from;
			context = duelContext;

			PlayerMobile fromPlayer = caller as PlayerMobile;
			bool isInitiator = fromPlayer == context.Initiator;
			int readyHue = 33;
			int readyIcon = 2474;
			string readyLabel = "Not Ready";
			if (fromPlayer.DuelPlayer.Ready)
			{
				readyHue = 67;
				readyLabel = "Ready";
				readyIcon = 2154;
			}

			AddPage(0);

			//Shell
			AddBackground(60, 10, 688, 470, 5054);
			AddImage(10, 9, 10400);
			AddImage(10, 400, 10402);
			AddLabel(114, 20, 0, @"Duel Setup");
			AddImageTiled(220, 15, 479, 31, 10460);
			AddButton(600, 400, readyIcon, readyIcon, BitConverter.ToInt32(new byte[] { 1, 0, fromPlayer.DuelPlayer.Ready ? (byte)1 : (byte)0, 0 }, 0), GumpButtonType.Reply, 0); //Ready
			AddLabel(647, 404, readyHue, readyLabel);
			AddImageTiled(170, 438, 568, 31, 10460);
			AddButton(710, 19, 1150, 5201, 0, GumpButtonType.Reply, 0); //Skills
			AddButton(96, 444, 2017, 2016, BitConverter.ToInt32(new byte[] { 1, 1, 0, 0 }, 0), GumpButtonType.Reply, 0); //Close

			//Particiants
			int teamLocY = 50;
			int teamHeight = 100;
			int teamSpacer = 5;

			for (int participantsIndex = 0; participantsIndex < context.Participants.Count; ++participantsIndex)
			{
				Participant participant = (Participant)context.Participants[participantsIndex];
				if (participant == null)
					continue;
				bool myTeam = fromPlayer.DuelPlayer.Participant == participant;

				int fillCount = 0;
				int highestFilledSlotIndex = 0;
				for (int playerIndex = 0; playerIndex < participant.Players.Length; ++playerIndex)
				{
					if (participant.Players[playerIndex] != null)
					{
						highestFilledSlotIndex = playerIndex;
						fillCount++;
					}
				}

				AddBackground(90, teamLocY, 400, 100, 9350);
				AddLabel(100, teamLocY + 1, (myTeam ? 67 : 42), @"Team " + (1 + participantsIndex).ToString());
				AddItem(90, teamLocY + 20, (participantsIndex % 2 == 0 ? 15751 : 15785));
				AddLabel(180, teamLocY + 1, 1900, @"Players");
				AddLabel(380, teamLocY + 1, 1900, @"Bet");
				if (isInitiator && fillCount < context.DuelSettings.Size.Index + 1)
				{
					AddButton(435, teamLocY, 2460, 2461, BitConverter.ToInt32(new byte[] { 3, (byte)participantsIndex, 0, 0 }, 0), GumpButtonType.Reply, 0);
				}

				int playerLocY = teamLocY + 30;
				int playerHeight = 15;
				int playerSpacer = 5;
				int indexToDisplay = context.DuelSettings.Size.Index;
				if (highestFilledSlotIndex > indexToDisplay)
					indexToDisplay = highestFilledSlotIndex;

				for (int playerIndex = 0; playerIndex <= indexToDisplay; ++playerIndex)
				{
					if (playerIndex >= participant.Players.Length)
					{
						AddImage(165, playerLocY, 2362);
						AddLabel(180, playerLocY - 5, 0, "-");
						AddLabel(380, playerLocY - 5, 0, "-");
					}
					else
					{
						DuelPlayer duelPlayer = participant.Players[playerIndex];
						if (duelPlayer == null)
						{
							AddImage(165, playerLocY, 2362);
							AddLabel(180, playerLocY - 5, 0, "-");
							AddLabel(380, playerLocY - 5, 0, "-");
						}
						else
						{
							if (isInitiator && duelPlayer.Mobile != context.Initiator)
							{
								AddButton(145, playerLocY - 2, 3, 4, BitConverter.ToInt32(new byte[] { 2, (byte)participantsIndex, (byte)playerIndex, 0 }, 0), GumpButtonType.Reply, 0);
							}
							AddImage(165, playerLocY, duelPlayer.Ready ? 2361 : 2360);
							AddLabel(180, playerLocY - 5, 0, duelPlayer.Mobile.Name);
							AddLabel(380, playerLocY - 5, 0, duelPlayer.Bet.ToString());
						}
					}

					playerLocY += playerHeight + playerSpacer;
				}

				teamLocY += teamHeight + teamSpacer;
			}

			////Pots Settings
			//byte potionID = 4;
			//AddBackground(90, 260, 184, 175, 9350);
			//AddLabel(96, 262, 1900, @"Potion Settings");

			//AddLabel(123, 280, 0, @"Heal");
			//AddLabel(218, 280, context.Ruleset.PotionCount[0] > 0 ? 1900: 37, context.Ruleset.PotionCount[0].ToString());
			//if (isInitiator)
			//{
			//	AddButton(195, 280, 9706, 9707, BitConverter.ToInt32(new byte[] { potionID, 0, 0, 0 }, 0), GumpButtonType.Reply, 0);
			//	AddButton(245, 280, 9702, 9703, BitConverter.ToInt32(new byte[] { potionID, 0, 1, 0 }, 0), GumpButtonType.Reply, 0);
			//}

			//AddLabel(123, 300, 0, @"Cure");
			//AddLabel(218, 300, context.Ruleset.PotionCount[1] > 0 ? 1900 : 37, context.Ruleset.PotionCount[1].ToString());
			//if (isInitiator)
			//{
			//	AddButton(195, 300, 9706, 9707, BitConverter.ToInt32(new byte[] { potionID, 1, 0, 0 }, 0), GumpButtonType.Reply, 0);
			//	AddButton(245, 300, 9702, 9703, BitConverter.ToInt32(new byte[] { potionID, 1, 1, 0 }, 0), GumpButtonType.Reply, 0);
			//}

			//AddLabel(123, 320, 0, @"Refresh");
			//AddLabel(218, 320, context.Ruleset.PotionCount[2] > 0 ? 1900 : 37, context.Ruleset.PotionCount[2].ToString());
			//if (isInitiator)
			//{
			//	AddButton(195, 320, 9706, 9707, BitConverter.ToInt32(new byte[] { potionID, 2, 0, 0 }, 0), GumpButtonType.Reply, 0);
			//	AddButton(245, 320, 9702, 9703, BitConverter.ToInt32(new byte[] { potionID, 2, 1, 0 }, 0), GumpButtonType.Reply, 0);
			//}

			//AddLabel(123, 340, 0, @"Explotion");
			//AddLabel(218, 340, context.Ruleset.PotionCount[3] > 0 ? 1900 : 37, context.Ruleset.PotionCount[3].ToString());
			//if (isInitiator)
			//{
			//	AddButton(195, 340, 9706, 9707, BitConverter.ToInt32(new byte[] { potionID, 3, 0, 0 }, 0), GumpButtonType.Reply, 0);
			//	AddButton(245, 340, 9702, 9703, BitConverter.ToInt32(new byte[] { potionID, 3, 1, 0 }, 0), GumpButtonType.Reply, 0);
			//}

			//AddLabel(123, 360, 0, @"Strength");
			//AddLabel(218, 360, context.Ruleset.PotionCount[4] > 0 ? 1900 : 37, context.Ruleset.PotionCount[4].ToString());
			//if (isInitiator)
			//{
			//	AddButton(195, 360, 9706, 9707, BitConverter.ToInt32(new byte[] { potionID, 4, 0, 0 }, 0), GumpButtonType.Reply, 0);
			//	AddButton(245, 360, 9702, 9703, BitConverter.ToInt32(new byte[] { potionID, 4, 1, 0 }, 0), GumpButtonType.Reply, 0);
			//}

			//AddLabel(123, 380, 0, @"Agility");
			//AddLabel(218, 380, context.Ruleset.PotionCount[5] > 0 ? 1900 : 37, context.Ruleset.PotionCount[5].ToString());
			//if (isInitiator)
			//{
			//	AddButton(195, 380, 9706, 9707, BitConverter.ToInt32(new byte[] { potionID, 5, 0, 0 }, 0), GumpButtonType.Reply, 0);
			//	AddButton(244, 380, 9702, 9703, BitConverter.ToInt32(new byte[] { potionID, 5, 1, 0 }, 0), GumpButtonType.Reply, 0);
			//}

			//AddLabel(123, 400, 0, @"Poison");
			//AddLabel(218, 400, context.Ruleset.PotionCount[6] > 0 ? 1900 : 37, context.Ruleset.PotionCount[6].ToString());
			//if (isInitiator)
			//{
			//	AddButton(195, 400, 9706, 9707, BitConverter.ToInt32(new byte[] { potionID, 6, 0, 0 }, 0), GumpButtonType.Reply, 0);
			//	AddButton(245, 400, 9702, 9703, BitConverter.ToInt32(new byte[] { potionID, 6, 1, 0 }, 0), GumpButtonType.Reply, 0);
			//}

			//AddItem(90, 300, 3847);
			//AddItem(100, 384, 3848);
			//AddItem(100, 365, 3849);
			//AddItem(80, 400, 3850);
			//AddItem(85, 316, 3851);
			//AddItem(80, 276, 3852);
			//AddItem(100, 340, 3853);

			//Duel Settings
			byte duelSetID = 5;
			AddBackground(495, 49, 236, 141, 9350);
			AddLabel(501, 51, 1900, @"Duel Settings");
			AddLabel(507, 72, 0, @"Size");
			AddLabel(640, 72, 1900, context.DuelSettings.Size.Text);
			if (isInitiator)
			{
				AddButton(606, 74, 9706, 9707, GetButtonID(duelSetID, 0, 0), GumpButtonType.Reply, 0);
				AddButton(688, 74, 9702, 9703, GetButtonID(duelSetID, 0, 1), GumpButtonType.Reply, 0);
			}
			AddLabel(507, 93, 0, @"Best Of");
			AddLabel(634, 93, 1900, context.DuelSettings.Wins.Text);
			if (isInitiator)
			{
				AddButton(606, 95, 9706, 9707, GetButtonID(duelSetID, 1, 0), GumpButtonType.Reply, 0);
				AddButton(688, 95, 9702, 9703, GetButtonID(duelSetID, 1, 1), GumpButtonType.Reply, 0);
			}
			AddLabel(507, 115, 0, @"Skill Set");
			AddLabel(628, 115, 1900, context.DuelSettings.SkillSet.Text);
			if (isInitiator)
			{
				AddButton(606, 117, 9706, 9707, GetButtonID(duelSetID, 2, 0), GumpButtonType.Reply, 0);
				AddButton(689, 117, 9702, 9703, GetButtonID(duelSetID, 2, 1), GumpButtonType.Reply, 0);
			}
			AddLabel(507, 135, 0, @"End Death");
			AddLabel(639, 135, 1900, context.DuelSettings.EndOn.Text);
			if (isInitiator)
			{
				AddButton(606, 137, 9706, 9707, GetButtonID(duelSetID, 3, 0), GumpButtonType.Reply, 0);
				AddButton(689, 137, 9702, 9703, GetButtonID(duelSetID, 3, 1), GumpButtonType.Reply, 0);
			}

			//AddButton(502, 162, 2008, 2007, GetButtonID(duelSetID, 9), GumpButtonType.Reply, 0);

			//Item Settings
			byte itemSettingID = 6;
			AddBackground(93, 260, 370, 128, 9350);
			AddLabel(97, 261, 1900, @"Item Settings");
			AddLabel(137, 284, 0, @"Item Consumtion");
			AddLabel(325, 284, 67, context.DuelSettings.ItemConsumtion.Text);
			if (isInitiator)
			{
				AddButton(259, 286, 9706, 9707, GetButtonID(itemSettingID, 0, 0), GumpButtonType.Reply, 0);
				AddButton(423, 286, 9702, 9703, GetButtonID(itemSettingID, 0, 1), GumpButtonType.Reply, 0);
			}

			AddLabel(137, 309, 0, @"Equipment Quality");
			AddLabel(317, 309, 0, context.DuelSettings.EquipmentQuality.Text);
			if (isInitiator)
			{
				AddButton(259, 310, 9706, 9707, GetButtonID(itemSettingID, 1, 0), GumpButtonType.Reply, 0);
				AddButton(423, 310, 9702, 9703, GetButtonID(itemSettingID, 1, 1), GumpButtonType.Reply, 0);
			}

			//AddLabel(137, 335, 0, @"Something");
			//AddLabel(325, 334, 37, @"Disabled");
			//AddButton(259, 336, 9706, 9707, 0, GumpButtonType.Reply, 0);
			//AddButton(423, 336, 9702, 9703, 0, GumpButtonType.Reply, 0);

			AddItem(91, 306, 5115);
			AddItem(103, 306, 5118);
			AddItem(86, 285, 3847);
			AddItem(107, 277, 3848);
			AddItem(92, 278, 3849);
			AddItem(102, 285, 3850);
			AddItem(97, 286, 3851);
			AddItem(91, 285, 3852);
			AddItem(102, 287, 3853);

			//Cost
			int backpackFunds = from.Backpack.TotalGold;
			int bankFunds = Banker.GetBalance(from);
			int totalFunds = backpackFunds + bankFunds;
			int cost = 500;

			AddBackground(583, 263, 149, 126, 9350);
			AddLabel(589, 264, 1900, @"Cost");
			AddLabel(591, 287, totalFunds >= cost ? 67 : 37, cost + " gold");
			AddLabel(589, 321, 1900, @"Funds Available");
			AddLabel(591, 350, 0, totalFunds.ToString());
			AddItem(684, 269, 3823);
			AddItem(688, 318, 3084);
		}

		public DuelGump() : base(0, 0)
		{
			this.Closable = true;
			this.Disposable = true;
			this.Dragable = true;
			this.Resizable = false;
		}

		public override void OnResponse(NetState sender, RelayInfo info)
		{
			if (Context == null)
				return;
			if (!Context.Registered)
				return;

			Mobile from = sender.Mobile;
			PlayerMobile pm = from as PlayerMobile;
			bool isInitiator = from == context.Initiator;
			if (info.ButtonID == 0) // CloseGump
			{
				if (!context.StartedReadyCountdown && !context.Started && !context.StartedBeginCountdown && isInitiator)
				{
					context.Unregister();
				}
				else
				{
					if (pm != null)
					{
						Participant participant = pm.DuelPlayer.Participant;
						DuelPlayer duelPlayer = pm.DuelPlayer;

						for (int i = 0; i < participant.Players.Length; i++)
						{
							if (participant.Players[i] == duelPlayer)
							{
								participant.Players[i] = null;
								pm.DuelPlayer = null;

								from.CloseGump(typeof(DuelTemplateGump));
								break;
							}
						}

						foreach (Participant p in context.Participants)
						{
							if (p == null)
								continue;

							foreach (DuelPlayer dp in p.Players)
							{
								if (dp == null)
									continue;
								if (dp.Mobile == null)
									continue;

								dp.Mobile.SendMessage(from.Name + " left the duel.");
								dp.Mobile.CloseGump(typeof(DuelGump));
								dp.Mobile.SendGump(new DuelGump(dp.Mobile, context));
							}
						}
					}
				}
				return;
			}

			byte[] buttonBytes = BitConverter.GetBytes(info.ButtonID);
			//from.SendMessage(buttonBytes[0] + ";" + buttonBytes[1] + ";" + buttonBytes[2] + ";" + buttonBytes[3]);

			if (buttonBytes[0] > 1 && !isInitiator)
			{
				from.SendGump(new DuelGump(from, context));
				return;
			}

			switch (buttonBytes[0])
			{
				case 1: //Main Functions
					{
						switch (buttonBytes[1])
						{
							case 0: //Ready
								{
									bool ready = !pm.DuelPlayer.Ready; //buttonBytes[2] == 0;
									if (pm != null)
									{
										pm.DuelPlayer.Ready = ready;

										foreach (Participant p in context.Participants)
										{
											if (p == null)
												continue;

											foreach (DuelPlayer dp in p.Players)
											{
												if (dp == null)
													continue;
												if (dp.Mobile == null)
													continue;

												dp.Mobile.SendMessage(pm.Name + " is ready.");
												dp.Mobile.CloseGump(typeof(DuelGump));
												dp.Mobile.SendGump(new DuelGump(dp.Mobile, context));
											}
										}

										context.AllReadyDuelGumpCountdown(-1);
									}
									break;
								}
							case 1: //Template Setup
								{
									from.SendGump(new DuelGump(from, context));
									from.SendGump(new DuelTemplateGump(from, context));
									break;
								}
						}
						break;
					}
				case 2: //Kick Player
					{
						int participantIndex = buttonBytes[1];
						Participant participant = (Participant)context.Participants[participantIndex];
						if (participant == null)
						{
							from.SendMessage("participant failed " + participantIndex);
							return;
						}

						int playerIndex = buttonBytes[2];
						DuelPlayer duelPalyer = participant.Players[playerIndex];
						if (duelPalyer == null)
						{
							from.SendMessage("duelPalyer failed " + playerIndex);
							return;
						}

						Mobile mobile = duelPalyer.Mobile;
						if (mobile == null)
						{
							from.SendMessage("mobile failed ");
							return;
						}

						PlayerMobile playerMobile = (PlayerMobile)mobile;
						if (playerMobile == null)
						{
							from.SendMessage("playerMobile failed ");
							return;
						}

						participant.Players[playerIndex] = null;
						playerMobile.DuelPlayer = null;

						mobile.SendMessage("You have been removed from the duel.");
						mobile.CloseGump(typeof(DuelGump));

						foreach (Participant p in context.Participants)
						{
							if (p == null)
								continue;

							foreach (DuelPlayer dp in p.Players)
							{
								if (dp == null)
									continue;
								if (dp.Mobile == null)
									continue;

								dp.Mobile.SendMessage(mobile.Name + " have been removed from the duel.");
								dp.Mobile.CloseGump(typeof(DuelGump));
								dp.Mobile.SendGump(new DuelGump(dp.Mobile, context));
							}
						}

						break;
					}
				case 3: //Add Player
					{
						int participantIndex = buttonBytes[1];
						Participant participant = (Participant)context.Participants[participantIndex];
						if (participant == null)
						{
							from.SendMessage("participant failed " + participantIndex);
							return;
						}

						from.Target = new ParticipantTarget(context, participant);
						from.SendMessage("Target a player.");

						break;
					}
				case 4: //Potions
					{
						int potionType = buttonBytes[1];
						if (potionType < 0 || potionType > 6)
							return;

						int potionAction = buttonBytes[2];
						switch (potionAction)
						{
							case 0: //Remove
								{
									context.Ruleset.PotionCount[potionType] -= 5;
									if (context.Ruleset.PotionCount[potionType] < 0)
										context.Ruleset.PotionCount[potionType] = 0;
									break;
								}
							case 1: //Add
								{
									context.Ruleset.PotionCount[potionType] += 5;
									if (context.Ruleset.PotionCount[potionType] > 99)
										context.Ruleset.PotionCount[potionType] = 99;
									break;
								}

							default:
								break;
						}

						foreach (Participant p in context.Participants)
						{
							if (p == null)
								continue;

							foreach (DuelPlayer dp in p.Players)
							{
								if (dp == null)
									continue;
								if (dp.Mobile == null)
									continue;

								dp.Mobile.CloseGump(typeof(DuelGump));
								dp.Mobile.SendGump(new DuelGump(dp.Mobile, context));
							}
						}

						break;
					}
				case 5: //Duel Settings
					{
						int settingIndex = buttonBytes[1];
						bool isNext = buttonBytes[2] == 1;
						switch (settingIndex)
						{
							case 0:
								{
									if (isNext) { context.DuelSettings.Size.Next(); } else { context.DuelSettings.Size.Prev(); }
									break;
								}
							case 1:
								{
									if (isNext) { context.DuelSettings.Wins.Next(); } else { context.DuelSettings.Wins.Prev(); }
									break;
								}
							case 2:
								{
									if (isNext) { context.DuelSettings.SkillSet.Next(); } else { context.DuelSettings.SkillSet.Prev(); }
									break;
								}
							case 3:
								{
									if (isNext) { context.DuelSettings.EndOn.Next(); } else { context.DuelSettings.EndOn.Prev(); }
									break;
								}

							default:
								break;
						}
						context.RefreshGumps();
						break;
					}
				case 6: //Item Settings
					{
						int settingIndex = buttonBytes[1];
						bool isNext = buttonBytes[2] == 1;
						switch (settingIndex)
						{
							case 0:
								{
									if (isNext) { context.DuelSettings.ItemConsumtion.Next(); } else { context.DuelSettings.ItemConsumtion.Prev(); }
									break;
								}
							case 1:
								{
									if (isNext) { context.DuelSettings.EquipmentQuality.Next(); } else { context.DuelSettings.EquipmentQuality.Prev(); }
									break;
								}

							default:
								break;
						}
						context.RefreshGumps();
						break;
					}
				default:
					{
						from.SendGump(new DuelGump(from, context));
						break;
					}
			}
		}
	}

	internal class ParticipantTarget : Target
	{
		private DuelContext m_Context;
		private Participant m_Participant;
		private bool isFirstInvite = false;

		public ParticipantTarget(DuelContext context, Participant p, bool firstInvite = false) : base(12, false, TargetFlags.None)
		{
			m_Context = context;
			m_Participant = p;
			isFirstInvite = firstInvite;
		}

		protected override void OnTarget(Mobile from, object targeted)
		{
			if (!m_Context.Registered)
				return;

			Mobile mob = targeted as Mobile;

			if (mob == null)
			{
				from.SendMessage("That is not a player.");
			}
			else if (!mob.Player)
			{
				if (mob.Body.IsHuman)
					mob.SayTo(from, 1005443); // Nay, I would rather stay here and watch a nail rust.
				else
					mob.SayTo(from, 1005444); // The creature ignores your offer.
			}
			else if (AcceptDuelGump.IsIgnored(mob, from) || mob.Blessed)
			{
				from.SendMessage("They ignore your offer.");
			}
			else
			{
				PlayerMobile pm = mob as PlayerMobile;

				if (pm == null)
					return;

				if (pm.DuelContext != null)
					from.SendMessage("{0} cannot fight because they are already assigned to another duel.", pm.Name);
				else if (DuelContext.CheckCombat(pm))
					from.SendMessage("{0} cannot fight because they have recently been in combat with another player.", pm.Name);
				else if (mob.HasGump(typeof(DuelGump)))
					from.SendMessage("{0} has already been offered a duel.");
				else
				{
					from.SendMessage("You send {0} to {1}.", m_Participant.Find(from) == null ? "a challenge" : "an invitation", mob.Name);
					mob.SendGump(new AcceptDuelGump(from, mob, m_Context, m_Participant));
				}
			}
		}

		protected override void OnTargetFinish(Mobile from)
		{
			from.SendGump(new DuelGump(from, m_Context));
		}
	}

	public static class GumpButtonIDExtentions
	{
		public static int GetButtonID(this Gump gump, int first, int secound, bool flagOne, bool flagTwo = false, bool flagThree = false, bool flagFour = false)
		{
			byte flagByte = gump.ConvertBoolArrayToByte(new bool[] { flagOne, flagTwo, flagThree, flagFour, false, false, false, false });
			return gump.GetButtonID(new byte[] { (byte)first, (byte)secound, flagByte, (byte)0 });
		}
		public static int GetButtonID(this Gump gump, int first, int secound = 0, int third = 0, int fourth = 0)
		{
			return gump.GetButtonID(new byte[] { (byte)first, (byte)secound, (byte)third, (byte)fourth });
		}
		public static int GetButtonID(this Gump gump, byte[] bytes)
		{
			return BitConverter.ToInt32(bytes, 0);
		}

		public static byte ConvertBoolArrayToByte(this Gump gump, bool[] source)
		{
			byte result = 0;
			// This assumes the array never contains more than 8 elements!
			int index = 8 - source.Length;

			// Loop through the array
			foreach (bool b in source)
			{
				// if the element is 'true' set the bit at that position
				if (b)
					result |= (byte)(1 << (7 - index));

				index++;
			}

			return result;
		}
		public static bool[] ConvertByteToBoolArray(this Gump gump, byte b)
		{
			// prepare the return result
			bool[] result = new bool[8];

			// check each bit in the byte. if 1 set to true, if 0 set to false
			for (int i = 0; i < 8; i++)
				result[i] = (b & (1 << i)) != 0;

			// reverse the array
			Array.Reverse(result);

			return result;
		}
	}
}
