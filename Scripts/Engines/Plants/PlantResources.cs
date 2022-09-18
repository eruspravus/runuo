using System;
using Server;
using Server.Items;

namespace Server.Engines.Plants
{
	public class PlantResourceInfo
	{
		private static PlantResourceInfo[] m_ResourceList = new PlantResourceInfo[]
			{
				new PlantResourceInfo( PlantType.ElephantEarPlant, PlantHue.BrightRed, typeof( RedLeaves ) ),
				new PlantResourceInfo( PlantType.PonytailPalm, PlantHue.BrightRed, typeof( RedLeaves ) ),
				new PlantResourceInfo( PlantType.CenturyPlant, PlantHue.BrightRed, typeof( RedLeaves ) ),
				new PlantResourceInfo( PlantType.Poppies, PlantHue.BrightOrange, typeof( OrangePetals ) ),
				new PlantResourceInfo( PlantType.Bulrushes, PlantHue.BrightOrange, typeof( OrangePetals ) ),
				new PlantResourceInfo( PlantType.PampasGrass, PlantHue.BrightOrange, typeof( OrangePetals ) ),
				new PlantResourceInfo( PlantType.SnakePlant, PlantHue.BrightGreen, typeof( GreenThorns ) ),
				new PlantResourceInfo( PlantType.BarrelCactus, PlantHue.BrightGreen, typeof( GreenThorns ) ),
				new PlantResourceInfo( PlantType.CocoaTree, PlantHue.Plain, typeof( CocoaPulp ) ),
				new PlantResourceInfo( PlantType.Garlic, PlantHue.Plain, typeof( Garlic ), 8 ),
				new PlantResourceInfo( PlantType.Mandrake, PlantHue.Plain, typeof( MandrakeRoot ), 8 ),
				new PlantResourceInfo( PlantType.Nightshade, PlantHue.Plain, typeof( Nightshade ), 8 ),
				new PlantResourceInfo( PlantType.Ginseng, PlantHue.Plain, typeof( Ginseng ), 8 ),
			};

		public static PlantResourceInfo GetInfo( PlantType plantType, PlantHue plantHue )
		{
			foreach ( PlantResourceInfo info in m_ResourceList )
			{
				if ( info.PlantType == plantType && info.PlantHue == plantHue )
					return info;
			}

			return null;
		}

		private PlantType m_PlantType;
		private PlantHue m_PlantHue;
		private Type m_ResourceType;
		private int amount;

		public PlantType PlantType { get { return m_PlantType; } }
		public PlantHue PlantHue { get { return m_PlantHue; } }
		public Type ResourceType { get { return m_ResourceType; } }
		public int Amount { get { return amount; } }

		private PlantResourceInfo( PlantType plantType, PlantHue plantHue, Type resourceType, int spawnAmount = 1 )
		{
			m_PlantType = plantType;
			m_PlantHue = plantHue;
			m_ResourceType = resourceType;
			amount = spawnAmount;
		}

		public Item CreateResource()
		{
			Item returnItem = (Item)Activator.CreateInstance(m_ResourceType);
			returnItem.Amount = amount;
			return returnItem;
		}
	}
}
