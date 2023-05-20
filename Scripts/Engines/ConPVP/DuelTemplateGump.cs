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
		private const int mainFunc = 1, skillFunc = 2, statFunc = 3;

		private Mobile caller;
		private DuelContext context;

		public Mobile From { get { return caller; } }
		public DuelContext Context { get { return context; } }

		public DuelTemplateGump(Mobile from, DuelContext duelContext) : this()
		{
			if (from == null)
				return;

			from.CloseGump(typeof(DuelTemplateGump));

			if (duelContext == null)
				return;

			caller = from;
			context = duelContext;

			PlayerMobile fromPlayer = caller as PlayerMobile;
			DuelPlayer duelPlayer = fromPlayer.DuelPlayer;
			int skillCap = context.DuelSettings.SkillSet.Index == 0 ? 700 : 500;
			DuelTemplate template = fromPlayer.GetCurrentTemplate();

			int skillHeight = (25 * template.Skills.Count) + 60;
			int addHeight = (22 * (DuelTemplate.AllowedSkills.Length + 1 - template.Skills.Count));

			AddBackground(410, 40, 180, addHeight + 30, 5054);
			AddLabel(430, 45, 0, @"Add Skill");
			AddBackground(430, 60, 150, addHeight, 9350);

			//Shell
			AddBackground(30, 30, 390, 100 + skillHeight + 110, 5054);
			AddLabel(57, 45, 0, @"Template Setup");
			AddImage(160, 40, 10420);
			AddImageTiled(217, 52, 139, 15, 10100);
			AddImage(356, 40, 10430);

			//AddButton(55, 500, 208, 209, 0, GumpButtonType.Reply, 0);
			//AddLabel(80, 500, 0, @"Copy Character Skills");

			//Skills
			AddBackground(50, 70, 350, skillHeight + 20, 9350);
			AddLabel(60, 70, 1900, @"Skills");

			int ySkillLoc = 100;
			var skillAddList = DuelTemplate.AllowedSkills.ToList();
			foreach (var skillPair in template.Skills)
			{
				skillAddList.Remove(skillPair.Key);
				AddButton(60, ySkillLoc + 2, 3, 4, GetButtonID(mainFunc, 3, (int)skillPair.Key), GumpButtonType.Reply, 0);  //Remove
				AddLabel(80, ySkillLoc, 0, skillPair.Key.ToString());
				AddButton(280, ySkillLoc, 2223, 2223, GetButtonID(skillFunc, (int)skillPair.Key, true, false), GumpButtonType.Reply, 0);
				AddButton(300, ySkillLoc, 9706, 9707, GetButtonID(skillFunc, (int)skillPair.Key, false, false), GumpButtonType.Reply, 0);
				AddLabel(325, ySkillLoc, 1900, skillPair.Value.ToString());
				AddButton(350, ySkillLoc, 9702, 9703, GetButtonID(skillFunc, (int)skillPair.Key, false, true), GumpButtonType.Reply, 0);
				AddButton(370, ySkillLoc, 2224, 2224, GetButtonID(skillFunc, (int)skillPair.Key, true, true), GumpButtonType.Reply, 0);
				ySkillLoc += 25;
			}

			AddLabel(360, ySkillLoc, 1900, (skillCap - template.SkillTotal).ToString());
			AddLabel(285, ySkillLoc, 0, @"Remaining");
			AddLabel(360, ySkillLoc + 20, 1900, skillCap.ToString());
			AddLabel(285, ySkillLoc + 20, 0, @"Max Skills");

			ySkillLoc += 30 + 30;

			//Stats
			AddBackground(50, ySkillLoc, 350, (25 * 3) + 30, 9350);
			AddLabel(60, ySkillLoc, 1900, @"Stats");

			ySkillLoc += 25;
			AddLabel(65, ySkillLoc, 0, @"Strength");
			AddButton(175, ySkillLoc, 9706, 9707, GetButtonID(statFunc, (int)StatType.Str, false, false), GumpButtonType.Reply, 0);
			AddButton(230, ySkillLoc, 9702, 9703, GetButtonID(statFunc, (int)StatType.Str, false, true), GumpButtonType.Reply, 0);
			AddButton(153, ySkillLoc, 2223, 2223, GetButtonID(statFunc, (int)StatType.Str, true, false), GumpButtonType.Reply, 0);
			AddButton(250, ySkillLoc, 2224, 2224, GetButtonID(statFunc, (int)StatType.Str, true, true), GumpButtonType.Reply, 0);
			AddLabel(200, ySkillLoc, 1900, template.Str.ToString());

			ySkillLoc += 25;
			AddLabel(65, ySkillLoc, 0, @"Dexterety");
			AddButton(175, ySkillLoc, 9706, 9707, GetButtonID(statFunc, (int)StatType.Dex, false, false), GumpButtonType.Reply, 0);
			AddButton(230, ySkillLoc, 9702, 9703, GetButtonID(statFunc, (int)StatType.Dex, false, true), GumpButtonType.Reply, 0);
			AddButton(153, ySkillLoc, 2223, 2223, GetButtonID(statFunc, (int)StatType.Dex, true, false), GumpButtonType.Reply, 0);
			AddButton(250, ySkillLoc, 2224, 2224, GetButtonID(statFunc, (int)StatType.Dex, true, true), GumpButtonType.Reply, 0);
			AddLabel(200, ySkillLoc, 1900, template.Dex.ToString());

			AddLabel(290, ySkillLoc, 0, @"Remaining");
			AddLabel(365, ySkillLoc, 1900, (fromPlayer.StatCap - template.StatTotal).ToString());

			ySkillLoc += 25;
			AddLabel(65, ySkillLoc, 0, @"Intelligence");
			AddButton(175, ySkillLoc, 9706, 9707, GetButtonID(statFunc, (int)StatType.Int, false, false), GumpButtonType.Reply, 0);
			AddButton(230, ySkillLoc, 9702, 9703, GetButtonID(statFunc, (int)StatType.Int, false, true), GumpButtonType.Reply, 0);
			AddButton(153, ySkillLoc, 2223, 2223, GetButtonID(statFunc, (int)StatType.Int, true, false), GumpButtonType.Reply, 0);
			AddButton(250, ySkillLoc, 2224, 2224, GetButtonID(statFunc, (int)StatType.Int, true, true), GumpButtonType.Reply, 0);
			AddLabel(200, ySkillLoc, 1900, template.Int.ToString());

			AddLabel(365, ySkillLoc, 1900, fromPlayer.StatCap.ToString());
			AddLabel(290, ySkillLoc, 0, @"Max Stat");

			AddButton(335, ySkillLoc + 30, 247, 248, 0, GumpButtonType.Reply, 0); // Okey / Close

			//Add Skills
			ySkillLoc = 70;
			foreach (var addSkill in skillAddList)
			{
				AddButton(440, ySkillLoc, 2223, 2223, GetButtonID(mainFunc, 2, (int)addSkill), GumpButtonType.Reply, 0);
				AddLabel(465, ySkillLoc - 2, 0, addSkill.ToString());
				ySkillLoc += 22;
			}
		}

		public DuelTemplateGump() : base(0, 0)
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
			if (info.ButtonID == 0) // CloseGump
			{
				from.CloseGump(typeof(DuelGump));
				from.SendGump(new DuelGump(from, context));
				return;
			}

			DuelTemplate template = pm.GetCurrentTemplate();
			byte[] buttonBytes = BitConverter.GetBytes(info.ButtonID);
			bool[] flags = ConvertByteToBoolArray(buttonBytes[2]);

			switch (buttonBytes[0])
			{
				case mainFunc:
					{
						switch (buttonBytes[1])
						{
							case 0:
							default: //Next Template
								{
									pm.DuelTemplateIndex++;

									break;
								}
							case 1: //Prev Template
								{
									pm.DuelTemplateIndex--;

									break;
								}
							case 2: //Add Skill
								{
									SkillName skillToAdd = (SkillName)buttonBytes[2];
									double skillCap = pm.SkillsCap / 10D;
									double remainingSkill = skillCap - template.SkillTotal;
									if (remainingSkill > 100D)
										remainingSkill = 100D;

									template.Skills.Add(skillToAdd, remainingSkill);

									break;
								}
							case 3: //Remove Skill
								{
									SkillName skillToRemove = (SkillName)buttonBytes[2];
									template.Skills.Remove(skillToRemove);

									break;
								}
							case 4: //Add Template
								{
									pm.DuelTemplates.Add(new DuelTemplate() { Name = "Template " + pm.DuelTemplates.Count });
									pm.DuelTemplateIndex = pm.DuelTemplates.Count - 1;

									break;
								}
							case 5: //Remove Template
								{
									if (pm.DuelTemplates.Count <= 1)
									{
										pm.SendMessage("Can not remove last template.");
										break;
									}

									pm.DuelTemplates.RemoveAt(pm.DuelTemplateIndex);
									if (pm.DuelTemplateIndex >= pm.DuelTemplates.Count)
										pm.DuelTemplateIndex--;

									break;
								}
							case 6: //Copy Template
								{
									//ToDo
									break;
								}
							case 7: //Rename Template
								{
									//ToDo
									break;
								}
						}

						break;
					}
				case skillFunc: //Skills
					{
						SkillName skill = (SkillName)buttonBytes[1];
						double change = 0.1D;
						if (flags[0])
							change = 5D;

						if (flags[1])
							template.Skills[skill] += change;
						else
							template.Skills[skill] -= change;

						if (template.Skills[skill] > 100.0D)
							template.Skills[skill] = 100.0D;
						else if (template.Skills[skill] < 0.0D)
							template.Skills.Remove(skill);

						double skillCap = pm.SkillsCap / 10D;
						if (template.SkillTotal > skillCap)
						{
							template.Skills[skill] = (template.Skills[skill] - (template.SkillTotal - skillCap));
						}

						break;
					}
				case statFunc: //Stats
					{
						StatType stat = (StatType)buttonBytes[1];
						int change = 1;
						if (flags[0])
							change = 10;

						if (flags[1])
							template.Stats[stat] += change;
						else
							template.Stats[stat] -= change;

						if (template.Stats[stat] > 100)
							template.Stats[stat] = 100;
						else if (template.Stats[stat] < 25)
							template.Stats[stat] = 25;

						if (template.StatTotal > pm.StatCap)
						{
							template.Stats[stat] = template.Stats[stat] - (template.StatTotal - pm.StatCap);
						}

						break;
					}
			}

			from.SendGump(new DuelTemplateGump(from, context));
		}
	}
}
