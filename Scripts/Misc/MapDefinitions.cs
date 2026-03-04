using System;
using System.Security.Cryptography.X509Certificates;
using Server;

namespace Server.Misc
{
	public class MapDefinitions
	{
		public static void Configure()
		{
			/* Here we configure all maps. Some notes:
			 * 
			 * 1) The first 32 maps are reserved for core use.
			 * 2) Map 0x7F is reserved for core use.
			 * 3) Map 0xFF is reserved for core use.
			 * 4) Changing or removing any predefined maps may cause server instability.
			 */

			RegisterMap(0, 0, 0, 7168, 4096, 1, "Felucca", MapRules.FeluccaRules);
			//RegisterMap( 1, 1, 0, 7168, 4096, 4, "Trammel",		MapRules.FeluccaRules);
			//RegisterMap( 2, 2, 2, 2304, 1600, 1, "Ilshenar",	MapRules.FeluccaRules);
			//RegisterMap( 3, 3, 3, 2560, 2048, 1, "Malas",		MapRules.FeluccaRules);
			//RegisterMap( 4, 4, 4, 1448, 1448, 1, "Tokuno",		MapRules.FeluccaRules);
			//RegisterMap( 5, 5, 5, 1280, 4096, 1, "TerMur",		MapRules.FeluccaRules);

			RegisterMap(0x7F, 0x7F, 0x7F, Map.SectorSize, Map.SectorSize, 1, "Internal", MapRules.Internal);


			RegisterMap(32, 1, 1, 7168, 4096, 1, "Arena", MapRules.FeluccaRules);
			//for (int i = 0; i < 32; i++)
			//{
			//	RegisterMap(32 + i, 1, 1, 1448, 1448, 1, "Arena", MapRules.FeluccaRules);
			//}

			/* Example of registering a custom map:
			 * RegisterMap( 32, 0, 0, 6144, 4096, 3, "Iceland", MapRules.FeluccaRules );
			 * 
			 * Defined:
			 * RegisterMap( <index>, <mapID>, <fileIndex>, <width>, <height>, <season>, <name>, <rules> );
			 *  - <index> : An unreserved unique index for this map
			 *  - <mapID> : An identification number used in client communications. For any visible maps, this value must be from 0-5
			 *  - <fileIndex> : A file identification number. For any visible maps, this value must be from 0-5
			 *  - <width>, <height> : Size of the map (in tiles)
			 *  - <season> : Season of the map. 0 = Spring, 1 = Summer, 2 = Fall, 3 = Winter, 4 = Desolation
			 *  - <name> : Reference name for the map, used in props gump, get/set commands, region loading, etc
			 *  - <rules> : Rules and restrictions associated with the map. See documentation for details
			*/

			TileMatrixPatch.Enabled = true; // OSI Client Patch 6.0.0.0

			MultiComponentList.PostHSFormat = true; // OSI Client Patch 7.0.9.0
													//5.0.8.3
		}

		public static void RegisterMap(int mapIndex, int mapID, int fileIndex, int width, int height, int season, string name, MapRules rules)
		{
			Map newMap = new Map(mapID, mapIndex, fileIndex, width, height, season, name, rules);

			Map.Maps[mapIndex] = newMap;
			Map.AllMaps.Add(newMap);
		}

		private static uint nextInstance = 33;
		public static Map RegisterInstance(int fileIndex, int width, int height, int season, string name, MapRules rules)
		{
			int uniqueIndex = (int)nextInstance;
			nextInstance++;

			return RegisterInstance(new Map(1, uniqueIndex, 1, width, height, season, $"{name} ({uniqueIndex})", rules));
		}
		private static Map RegisterInstance(Map newMapInstance)
		{
			Map.AllMaps.Add(newMapInstance);
			Map.InstanceMaps.Add(newMapInstance);		
			return newMapInstance;	
		}
		public static void UnregisterInstance(Map mapToUnregister)
		{
			Map.AllMaps.Remove(mapToUnregister);
			Map.InstanceMaps.Remove(mapToUnregister);
		}
	}
}
