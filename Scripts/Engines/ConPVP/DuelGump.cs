using System;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;
using Server.Targeting;

namespace Server.Engines.ConPVP
{
	public class DuelGump : Gump
	{
		private Mobile from;
		private DuelContext context;

		private const int LabelColor32 = 0x000000;
		private const int ReadyColor = 0x00FF00;
		private const int NotReadyColor = 0xFF0000;


		private string[] pages = new string[] { "Rules", "Template", "Other" };
		private int count = -1;

		public Mobile From { get { return from; } }
		public DuelContext Context { get { return context; } }

		public DuelGump(Mobile fromMobile, DuelContext duelContext) : this(fromMobile, duelContext, -1)
		{
		}

		public DuelGump(Mobile fromMobile, DuelContext duelContext, int count) : base(50, 50)
		{
			from = fromMobile;
			context = duelContext;
			this.count = count;

			if (count != -1)
			{
				Closable = false;
				Dragable = false;
			}

			from.CloseGump(typeof(DuelGump));
			from.CloseGump(typeof(RulesetGump));
			from.CloseGump(typeof(DuelContextGump));
			from.CloseGump(typeof(ParticipantGump));

			DrawCurrentPage(0);
		}

		public void DrawCurrentPage(int currentPage)
		{
			int xOffset = 30;
			AddBackground(1, 1, 800, 600, 9380);
			AddHtml(xOffset, 5, 800 - 30, 50, Center(Color("Duel", LabelColor32, 7)), false, false);
			//DrawPageMenu(50, 1, 800 - 80, 50, currentPage);
			PlayerMobile fromPlayer = from as PlayerMobile;

			DrawParticipant(xOffset, 40, fromPlayer);

			DrawReadyButton(xOffset, 530, fromPlayer);
		}

		public void DrawReadyButton(int x, int y, PlayerMobile fromPlayer)
		{
			int size = 7;
			int textOffset = 40;
			int rdyTextColor = fromPlayer.DuelPlayer.Ready ? ReadyColor : NotReadyColor;
			if (count == -1)
			{
				AddButton(x, y, fromPlayer.DuelPlayer.Ready ? 9730 : 9727, fromPlayer.DuelPlayer.Ready ? 9727 : 9730, GetButtonID(0, 0), GumpButtonType.Reply, 0);
				//AddHtml(x + textOffset - 1, y, 250, 20, Color("Ready", BlackColor32, size), false, false);
				//AddHtml(x + textOffset + 1, y, 250, 20, Color("Ready", BlackColor32, size), false, false);
				//AddHtml(x + textOffset, y - 1, 250, 20, Color("Ready.", BlackColor32, size), false, false);
				//AddHtml(x + textOffset, y + 1, 250, 20, Color("Ready", BlackColor32, size), false, false);
				AddHtml(x + textOffset, y, 250, 20, Color("Ready", rdyTextColor, size), false, false);
			}
			else
			{
				AddHtml(x + textOffset, y, 250, 20, Color("Match Starting: " + count.ToString(), NotReadyColor, 22), false, false);
			}
		}
		public void DrawParticipant(int x, int y, PlayerMobile fromPlayer)
		{
			int xColumnSize = 200;
			int yRowSize = 22;
			int xOffset = 15;
			int yOffset = 15;

			for (int participantsIndex = 0; participantsIndex < context.Participants.Count; ++participantsIndex)
			{
				Participant p = (Participant)context.Participants[participantsIndex];
				int hight = yOffset + (yRowSize * (p.Count + 1));

				int xDrawColumn = x + ((xColumnSize + xOffset) * participantsIndex);
				AddBackground(xDrawColumn, y + yOffset, xColumnSize, hight, 9300);
				AddHtml(xDrawColumn + 5, y + 15, 180, 20, Color(string.Format("Team {0} ({1}/{2})", 1 + participantsIndex, p.FilledSlots, p.Count), LabelColor32), false, false);
				if (fromPlayer == context.Initiator)
				{
					AddButton(xDrawColumn + (xColumnSize - 30), y + yOffset, 55, 55, GetButtonID(1, GetPartID(participantsIndex, p.Players.Length + 1)), GumpButtonType.Reply, 0);
					AddButton(xDrawColumn + (xColumnSize - 15), y + yOffset, 56, 56, GetButtonID(1, GetPartID(participantsIndex, p.Players.Length + 2)), GumpButtonType.Reply, 0);
				}
				for (int playerIndex = 0; playerIndex < p.Players.Length; ++playerIndex)
				{
					DuelPlayer pl = p.Players[playerIndex];

					int drawColor = LabelColor32;
					int drawY = y + yOffset + (yRowSize * (playerIndex + 1));
					string drawText = Color("[Empty]", drawColor);
					int normalID = 4029, pressedID = 4030;
					if (pl != null)
					{
						drawColor = pl.Ready ? ReadyColor : LabelColor32;
						drawText = Color(pl.Mobile.Name, drawColor);
						normalID = 4002;
						pressedID = 4003;
					}
					AddHtml(xDrawColumn + 5, drawY, 150, 20, (playerIndex + 1).ToString() + ": " + drawText, false, false);
					if (fromPlayer == context.Initiator)
					{
						AddButton(xDrawColumn + (xColumnSize - 35), drawY, normalID, pressedID, GetButtonID(1, GetPartID(participantsIndex, playerIndex)), GumpButtonType.Reply, 0);
					}
				}
			}

			AddHtml(x, y, 230, 20, Color("Participants", LabelColor32, 6), false, false);
		}

		private void DrawPageMenu(int x, int y, int width, int height, int currentPage)
		{
			int xColumnSize = 120;
			int xOffset = 10;
			int yOffset = 20;

			//AddBackground(x, y, width, height, 9270);
			AddHtml(x + xOffset, y, 200, 20, Color("Duel Menu", LabelColor32), false, false);
			for (int i = 0; i < pages.Length; i++)
			{
				AddGoldenButtonLabeled(x + xOffset + xOffset + (xColumnSize * i), y + yOffset, i + 1, pages[i]);
			}
		}

		public void AddGoldenButton(int x, int y, int bid)
		{
			AddButton(x, y, 0xD2, 0xD2, bid, GumpButtonType.Reply, 0);
			AddButton(x + 3, y + 3, 0xD8, 0xD8, bid, GumpButtonType.Reply, 0);
		}

		public void AddGoldenButtonLabeled(int x, int y, int bid, string text)
		{
			AddGoldenButton(x, y, bid);
			AddHtml(x + 25, y, 200, 20, Color(text, LabelColor32), false, false);
		}

		public string Center(string text)
		{
			return String.Format("<CENTER>{0}</CENTER>", text);
		}

		public string Color(string text, int color)
		{
			return String.Format("<BASEFONT COLOR=#{0:X6}>{1}</BASEFONT>", color, text);
		}
		public string Color(string text, int color, int size)
		{
			return String.Format("<BASEFONT COLOR=#{0:X6} SIZE={2}>{1}</BASEFONT>", color, text, size);
		}
		public int GetButtonID(int type, int index)
		{
			return 1 + (index * 11) + type;
		}
		public int GetPartID(int part, int player)
		{
			return 1 + (player * 8) + part;
		}

		public override void OnResponse(NetState sender, RelayInfo info)
		{
			if (!Context.Registered)
				return;

			switch (info.ButtonID)
			{
				case -1: // CloseGump
					{
						break;
					}
				case 0: // closed
					{
						if (!context.StartedReadyCountdown && !context.Started && !context.StartedBeginCountdown && from == context.Initiator)
							context.Unregister();
						else
						{
							PlayerMobile pm = from as PlayerMobile;
							if (pm != null)
							{
								Participant participant = pm.DuelPlayer.Participant;
								DuelPlayer duelPlayer = pm.DuelPlayer;

								pm.DuelPlayer = null;
								for (int i = 0; i < participant.Players.Length; i++)
								{
									if (participant.Players[i] == duelPlayer)
									{
										participant.Players[i] = null;
									}
									else
									{
										if (participant.Players[i] != null)
											participant.Players[i].Mobile.SendMessage(from.Name + " left the duel.");
									}
								}
								context.AllReadyDuelGumpCountdown(-1);
							}
						}
						break;
					}
				default:
					{
						int val = info.ButtonID - 1;
						int type = val % 11;
						int index = val / 11;
						//from.SendMessage(type + " " + index);

						switch (type)
						{
							case 0: // Ready
								{
									switch (index)
									{
										case 0:
											{
												PlayerMobile pm = from as PlayerMobile;

												if (pm == null)
													break;

												pm.DuelPlayer.Ready = !pm.DuelPlayer.Ready;
												context.AllReadyDuelGumpCountdown(-1);
												
												break;
											}
									}
									break;
								}
							case 1:
								{
									var val2 = index - 1;
									int part = val2 % 8;
									int bid = val2 / 8;

#if DEBUG
									from.SendMessage(part + " " + bid);
#endif

									Participant participant = context.Participants[part] as Participant;

									if (bid >= 0 && bid < participant.Players.Length)
									{
										if (participant.Players[bid] == null)
										{
											from.Target = new ParticipantTarget(context, participant, bid);
											from.SendMessage("Target a player.");
										}
										else
										{
											Mobile mob = participant.Players[bid].Mobile;
											mob.SendMessage("You have been removed from the duel.");

											if (participant.Players[bid].Mobile is PlayerMobile)
												((PlayerMobile)(participant.Players[bid].Mobile)).DuelPlayer = null;

											participant.Players[bid] = null;
											from.SendMessage("They have been removed from the duel.");
											//from.SendGump(new DuelGump(from, context));
											context.AllReadyDuelGumpCountdown(-1);
											mob.CloseGump(typeof(DuelGump));
										}
									}
									else if (bid == participant.Players.Length + 1)
									{
										if (participant.Count < 8)
											participant.Resize(participant.Count + 1);
										else
											from.SendMessage("You may not raise the team size any further.");

										//from.SendGump(new DuelGump(from, context));
										context.AllReadyDuelGumpCountdown(-1);
									}
									else if (bid == participant.Players.Length + 2)
									{
										if (participant.Count > 1 && participant.Count > participant.FilledSlots)
											participant.Resize(participant.Count - 1);
										else
											from.SendMessage("You may not lower the team size any further.");

										//from.SendGump(new DuelGump(from, context));
										context.AllReadyDuelGumpCountdown(-1);
									}
									break;
								}
						}
						break;
					}
			}
		}


		internal class ParticipantTarget : Target
		{
			private DuelContext m_Context;
			private Participant m_Participant;
			private int m_Index;
			private bool isFirstInvite = false;

			public ParticipantTarget(DuelContext context, Participant p, int index, bool firstInvite = false) : base(12, false, TargetFlags.None)
			{
				m_Context = context;
				m_Participant = p;
				m_Index = index;
				isFirstInvite = firstInvite;
			}

			protected override void OnTarget(Mobile from, object targeted)
			{
				if (!m_Context.Registered)
					return;

				int index = m_Index;

				if (index < 0 || index >= m_Participant.Players.Length)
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
						mob.SendGump(new AcceptDuelGump(from, mob, m_Context, m_Participant, m_Index));
					}
				}
			}

			protected override void OnTargetFinish(Mobile from)
			{
				from.SendGump(new DuelGump(from, m_Context));
			}
		}
	}
}
