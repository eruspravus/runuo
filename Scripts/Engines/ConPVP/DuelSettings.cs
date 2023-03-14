namespace Server.Engines.ConPVP
{
	public class DuelSettings
	{
		private DuelSetting sizeSetting = new DuelSetting(new string[] { "1vs1", "2vs2", "3vs3" }, 0);
		private DuelSetting winsSetting = new DuelSetting(new string[] { "1 win", "2 wins", "3 wins" }, 0);
		private DuelSetting skillSetSetting = new DuelSetting(new string[] { "700 (7x)", "500 (5x)" }, 0);
		private DuelSetting wndOnSetting = new DuelSetting(new string[] { "First", "All" }, 0);

		//Item Setting
		private DuelSetting itemConsumtion = new DuelSetting(new string[] { "Free Use", "Free Potions", "Free Regs", "Standard" }, 0);
		private DuelSetting equipmentQuality = new DuelSetting(new string[] { "Exceptional", "Runic", "Magic", "Standard" }, 0);

		public DuelSetting Size { get { return sizeSetting; } }
		public DuelSetting Wins { get { return winsSetting; } }
		public DuelSetting SkillSet { get { return skillSetSetting; } }
		public DuelSetting EndOn { get { return wndOnSetting; } }


		public DuelSetting ItemConsumtion { get { return itemConsumtion; } }
		public DuelSetting EquipmentQuality { get { return equipmentQuality; } }
	}

	public class DuelSetting
	{
		private string[] options = new string[] { "" };
		private int selectedIndex = 0;

		public DuelSetting(string[] settingOptions, int defaultIndex)
		{
			options = settingOptions;
			selectedIndex = defaultIndex;
		}

		public string Text { get { return options[selectedIndex]; } }
		public int Index { get { return selectedIndex; } }
		public void Next()
		{
			if (selectedIndex+1 >= options.Length)
				selectedIndex = 0;
			else
				selectedIndex++;
		}
		public void Prev()
		{
			if (selectedIndex-1 < 0)
				selectedIndex = options.Length - 1;
			else
				selectedIndex--;
		}
	}
}
