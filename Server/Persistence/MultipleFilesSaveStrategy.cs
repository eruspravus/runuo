/***************************************************************************
 *                          StandardSaveStrategy.cs
 *                            -------------------
 *   begin                : May 1, 2002
 *   copyright            : (C) The RunUO Software Team
 *   email                : info@runuo.com
 *
 *   $Id$
 *
 ***************************************************************************/

/***************************************************************************
 *
 *   This program is free software; you can redistribute it and/or modify
 *   it under the terms of the GNU General Public License as published by
 *   the Free Software Foundation; either version 2 of the License, or
 *   (at your option) any later version.
 *
 ***************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading;
using System.Diagnostics;

using Server;
using Server.Guilds;
using System.Runtime.InteropServices;

namespace Server
{
	public class MultipleFilesSaveStrategy : SaveStrategy
	{
		public enum SaveOption
		{
			Normal,
			Threaded
		}

		public static SaveOption SaveType = SaveOption.Normal;

		public override string Name
		{
			get { return "MultiFile"; }
		}

		private Queue<Item> _decayQueue;
		private bool _permitBackgroundWrite;

		public MultipleFilesSaveStrategy()
		{
			_decayQueue = new Queue<Item>();
		}

		protected bool PermitBackgroundWrite { get { return _permitBackgroundWrite; } set { _permitBackgroundWrite = value; } }

		protected bool UseSequentialWriters { get { return (MultipleFilesSaveStrategy.SaveType == SaveOption.Normal || !_permitBackgroundWrite); } }

		public override async void Save()
		{
			SaveMobiles(null);
			try
			{
				await SaveItemsAsync();
			}
			catch (Exception ex)
			{
				throw new Exception("SaveItems failed with error.", ex);
			}
			SaveGuilds(null);
		}

		protected void SaveMobiles(SaveMetrics metrics)
		{
			Dictionary<Serial, Mobile> mobiles = World.Mobiles;

			GenericWriter idx;
			GenericWriter tdb;
			GenericWriter bin;

			if (UseSequentialWriters)
			{
				idx = new BinaryFileWriter(World.MobileIndexPath, false);
				tdb = new BinaryFileWriter(World.MobileTypesPath, false);
				bin = new BinaryFileWriter(World.MobileDataPath, true);
			}
			else
			{
				idx = new AsyncWriter(World.MobileIndexPath, false);
				tdb = new AsyncWriter(World.MobileTypesPath, false);
				bin = new AsyncWriter(World.MobileDataPath, true);
			}

			idx.Write((int)mobiles.Count);
			foreach (Mobile m in mobiles.Values)
			{
				long start = bin.Position;

				idx.Write((int)m.m_TypeRef);
				idx.Write((int)m.Serial);
				idx.Write((long)start);

				m.Serialize(bin);

				if (metrics != null)
				{
					metrics.OnMobileSaved((int)(bin.Position - start));
				}

				idx.Write((int)(bin.Position - start));

				m.FreeCache();
			}

			tdb.Write((int)World.m_MobileTypes.Count);

			for (int i = 0; i < World.m_MobileTypes.Count; ++i)
				tdb.Write(World.m_MobileTypes[i].FullName);

			idx.Close();
			tdb.Close();
			bin.Close();
		}

		protected void SaveItems()
		{
		}
		protected async Task SaveItemsAsync()
		{
			GenericWriter idx;
			GenericWriter tdb;

			if (UseSequentialWriters)
			{
				idx = new BinaryFileWriter(World.ItemIndexPath, false);
				tdb = new BinaryFileWriter(World.ItemTypesPath, false);
				//bin = new BinaryFileWriter( World.ItemDataPath, true );
			}
			else
			{
				idx = new AsyncWriter(World.ItemIndexPath, false);
				tdb = new AsyncWriter(World.ItemTypesPath, false);
				//bin = new AsyncWriter( World.ItemDataPath, true );
			}



			List<Item> itemToSave = World.SliceChangedItems();
			Console.Write($"World: {itemToSave.Count} item changes(s) to save...");
			int countItemsSaved = 0;
			await Parallel.ForEachAsync(itemToSave, async(itemToSave, ct) =>
			{
				await SaveItemAsync(itemToSave, ct);
				countItemsSaved++;
				Debug.WriteLineIf(countItemsSaved % 100000 == 0, $"{countItemsSaved} item(s) saved.");
			});

			var allItems = World.Items;
			Console.Write($"World: {allItems.Count} item serial(s) to save...");
			idx.Write((int)allItems.Count);
			foreach (Item item in allItems.Values)
			{
				idx.Write((int)item.m_TypeRef);
				idx.Write((int)item.Serial);
			}

			Console.Write($"World: {World.m_ItemTypes.Count} item types(s) to save...");
			tdb.Write((int)World.m_ItemTypes.Count);
			for (int i = 0; i < World.m_ItemTypes.Count; ++i)
				tdb.Write(World.m_ItemTypes[i].FullName);

			idx.Close();
			tdb.Close();
		}
		private async Task SaveItemAsync(Item item, CancellationToken ct)
		{
			DateTime n = DateTime.UtcNow;
			if (item.Decays && item.Parent == null && item.Map != Map.Internal && (item.LastMoved + item.DecayTime) <= n)
			{
				_decayQueue.Enqueue(item);
				return;
			}

			string serialS = $"{item.Serial:000}";
			string savePath = "Saves/Items/" + serialS.Substring(serialS.Length - 3) + "/";
			if (!Directory.Exists(savePath))
				System.IO.Directory.CreateDirectory(savePath);

			using MemoryStream memoryStream = new MemoryStream();
			BinaryFileWriter bin = new BinaryFileWriter(memoryStream, true);

			item.Serialize(bin);

			bin.Flush();
			bin.Close();
			await File.WriteAllBytesAsync(savePath + serialS + ".bin", memoryStream.GetBuffer(), ct);

			item.FreeCache();
		}

		protected void SaveGuilds(SaveMetrics metrics)
		{
			GenericWriter idx;
			GenericWriter bin;

			if (UseSequentialWriters)
			{
				idx = new BinaryFileWriter(World.GuildIndexPath, false);
				bin = new BinaryFileWriter(World.GuildDataPath, true);
			}
			else
			{
				idx = new AsyncWriter(World.GuildIndexPath, false);
				bin = new AsyncWriter(World.GuildDataPath, true);
			}

			idx.Write((int)BaseGuild.List.Count);
			foreach (BaseGuild guild in BaseGuild.List.Values)
			{
				long start = bin.Position;

				idx.Write((int)0);//guilds have no typeid
				idx.Write((int)guild.Id);
				idx.Write((long)start);

				guild.Serialize(bin);

				if (metrics != null)
				{
					metrics.OnGuildSaved((int)(bin.Position - start));
				}

				idx.Write((int)(bin.Position - start));
			}

			idx.Close();
			bin.Close();
		}

		public override void ProcessDecay()
		{
			while (_decayQueue.Count > 0)
			{
				Item item = _decayQueue.Dequeue();

				if (item.OnDecay())
				{
					item.Delete();
				}
			}

			if (!Directory.Exists("Saves/Items/Deleted/"))
				Directory.CreateDirectory("Saves/Items/Deleted/");

			var deletedItems = World.SliceRemovedItems();
			while (deletedItems.Count > 0)
			{
				Item deletedItem = deletedItems.Dequeue();
				string serialS = $"{deletedItem.Serial:000}";
				string savePath = "Saves/Items/" + serialS.Substring(serialS.Length - 3) + "/" + serialS + ".bin";
				if (!File.Exists(savePath))
				{
					string movePath = $"Saves/Items/Deleted/{serialS}-{DateTime.Now:yyyyMMddTHHmmss}.bin";
					File.Move(savePath, movePath);
				}
			}
		}
	}
}