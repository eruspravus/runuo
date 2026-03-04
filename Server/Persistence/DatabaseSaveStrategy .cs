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
using System.Transactions;
using Microsoft.EntityFrameworkCore;
using static Server.World;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Configuration;

namespace Server
{
	public class DatabaseSaveStrategy : SaveStrategy
	{
		private ServerContext context;
		public override string Name
		{
			get { return "Database"; }
		}

		private Queue<Item> _decayQueue;

		public DatabaseSaveStrategy()
		{
			_decayQueue = new Queue<Item>();
			context = new ServerContext("Saves/current.db");
			context.Database.EnsureCreated();
		}
		public override void Save()
		{
			try
			{
				SaveMobiles();
			}
			catch (Exception ex)
			{
				Debug.WriteLine($"SaveMobiles failed with error; {ex.Message}.");
				Debug.WriteLineIf(ex.InnerException != null, $"InnerException {ex.InnerException}.");
				Debug.WriteLineIf(ex.StackTrace != null, $"StackTrace {ex.StackTrace}.");
				throw new Exception("SaveMobiles failed with error.", ex);
			}
			try
			{
				SaveItems();
			}
			catch (Exception ex)
			{
				Debug.WriteLine($"SaveItems failed with error; {ex.Message}.");
				Debug.WriteLineIf(ex.InnerException != null, $"InnerException {ex.InnerException}.");
				Debug.WriteLineIf(ex.StackTrace != null, $"StackTrace {ex.StackTrace}.");
				throw new Exception("SaveItems failed with error.", ex);
			}
			try
			{
				SaveGuilds();
			}
			catch (Exception ex)
			{
				Debug.WriteLine($"SaveGuilds failed with error; {ex.Message}.");
				Debug.WriteLineIf(ex.InnerException != null, $"InnerException {ex.InnerException}.");
				Debug.WriteLineIf(ex.StackTrace != null, $"StackTrace {ex.StackTrace}.");
				throw new Exception("SaveGuilds failed with error.", ex);
			}
		}
		public override FailReport? Load(EntryCollection entries)
		{
			var mobileFailReport = TryLoadMobiles(entries.Mobiles);
			if (mobileFailReport != null)
				return mobileFailReport;

			var itemFailReport = TryLoadItems(entries.Items);
			if (itemFailReport != null)
				return itemFailReport;

			var guildFailReport = TryLoadGuilds(entries.Guilds);
			if (guildFailReport != null)
				return guildFailReport;

			return null;
		}
		public override EntryCollection LoadIndexes()
		{
			Stopwatch sw = new Stopwatch();
			sw.Start();
			EntryCollection entries = new EntryCollection();
			entries.Items = LoadItemIndexes();
			entries.Mobiles = LoadMobileIndexes();
			entries.Guilds = LoadGuildIndexes();
			sw.Stop();

			Debug.WriteLine($"Loaded indexes in {sw.Elapsed.ToString()}");

			return entries;
		}

		private List<GuildEntry> LoadGuildIndexes()
		{
			object[] ctorArgs = new object[1];

			Stopwatch debugSw = new Stopwatch();
			debugSw.Start();
			List<ServerData.Guild> dbGuilds = context.Guilds.ToList();
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadGuildIndexes: {dbGuilds.Count} Guild(s) loaded from database in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			debugSw.Start();
			var guildEntries = new List<GuildEntry>(dbGuilds.Count);
			CreateGuildEventArgs createEventArgs = new CreateGuildEventArgs(-1);
			foreach (var dbGuild in dbGuilds)
			{
				createEventArgs.Id = dbGuild.Id;
				EventSink.InvokeCreateGuild(createEventArgs);
				BaseGuild guild = createEventArgs.Guild;
				if (guild != null)
					guildEntries.Add(new GuildEntry(guild, dbGuild.Data));
			}
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadGuildIndexes: {guildEntries.Count} GuildEntries created in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			return guildEntries;
		}
		private List<MobileEntry> LoadMobileIndexes()
		{
			object[] ctorArgs = new object[1];

			Stopwatch debugSw = new Stopwatch();
			debugSw.Start();
			List<ServerData.MobileType> mobileTypes = context.MobileTypes.OrderBy(mt => mt.IndexRef).ToList();
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadMobileIndexes: {mobileTypes.Count} MobileType(s) loaded from database in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			debugSw.Start();
			var dbMobiles = context.Mobiles.ToList();
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadMobileIndexes: {dbMobiles.Count} Mobiles(s) loaded from database in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			debugSw.Start();
			List<Type> typeList;
			List<Tuple<ConstructorInfo, string>> types = ReadTypes(mobileTypes, out typeList);
			World.m_MobileTypes = typeList;
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadMobileIndexes: {typeList.Count} types created in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			debugSw.Start();
			World.Mobiles = new Dictionary<Serial, Mobile>(dbMobiles.Count);
			var mobileEntries = new List<MobileEntry>(dbMobiles.Count);
			foreach (var dbItem in dbMobiles)
			{
				Tuple<ConstructorInfo, string> objs = types[dbItem.TypeRef];
				if (objs == null)
					continue;

				MobileEntry entry = null;
				Mobile mobile = null;
				ConstructorInfo ctor = objs.Item1;
				string typeName = objs.Item2;

				try
				{
					ctorArgs = new object[1] { (Serial)dbItem.Serial };
					mobile = (Mobile)(ctor.Invoke(ctorArgs));
				}
				catch (System.Exception ex)
				{
					Debug.WriteLine($"Exception loading item {dbItem.Serial}; {ex.Message}.");
					dbMobiles.RemoveAt(dbItem.Serial);
				}

				if (mobile != null)
				{
					entry = new MobileEntry(mobile, dbItem.TypeRef, typeName, dbItem.Data);
					mobileEntries.Add(entry);
					AddMobile(mobile);
				}
			}
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadItemIndexes: {mobileEntries.Count} ItemEntries created in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			return mobileEntries;
		}
		private List<ItemEntry> LoadItemIndexes()
		{
			object[] ctorArgs = new object[1];

			Stopwatch debugSw = new Stopwatch();
			debugSw.Start();
			List<ServerData.ItemType> itemTypes = context.ItemTypes.OrderBy(it => it.IndexRef).ToList();
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadItemIndexes: {itemTypes.Count} ItemType(s) loaded from database in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			debugSw.Start();
			var dbItems = context.Items.ToList();
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadItemIndexes: {dbItems.Count} Item(s) loaded from database in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			debugSw.Start();
			List<Type> typeList;
			List<Tuple<ConstructorInfo, string>> types = ReadTypes(itemTypes, out typeList);
			World.m_ItemTypes = typeList;
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadItemIndexes: {typeList.Count} types created in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			debugSw.Start();
			World.Items = new Dictionary<Serial, Item>(dbItems.Count);
			var itemEntries = new List<ItemEntry>(dbItems.Count);
			foreach (var dbItem in dbItems)
			{
				Tuple<ConstructorInfo, string> objs = types[dbItem.TypeRef];
				if (objs == null)
					continue;

				ItemEntry entry = null;
				Item item = null;
				ConstructorInfo ctor = objs.Item1;
				string typeName = objs.Item2;

				try
				{
					ctorArgs = new object[1] { (Serial)dbItem.Serial };
					item = (Item)(ctor.Invoke(ctorArgs));
				}
				catch (System.Exception ex)
				{
					Debug.WriteLine($"Exception loading item {dbItem.Serial}; {ex.Message}.");
					dbItems.RemoveAt(dbItem.Serial);
				}

				if (item != null)
				{
					entry = new ItemEntry(item, dbItem.TypeRef, typeName, dbItem.Data);
					itemEntries.Add(entry);
					AddItem(item);
				}
			}
			debugSw.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.LoadItemIndexes: {itemEntries.Count} ItemEntries created in {debugSw.Elapsed.ToString()}.");
			debugSw.Reset();

			return itemEntries;
		}

		private FailReport? TryLoadMobiles(List<MobileEntry> mobiles)
		{
			foreach (var entry in mobiles)
			{
				if (entry.Data == null)
					continue; //ToDo; Find cause & add cleanup
				Mobile mobile = entry.Mobile;

				if (mobile != null)
				{
					try
					{
						using MemoryStream ms = new MemoryStream(entry.Data);
						using BinaryReader br = new BinaryReader(ms);
						BinaryFileReader reader = new BinaryFileReader(br);

						SetLoadingType(entry.TypeName);
						mobile.Deserialize(reader);

						reader.Close();
						br.Dispose();
						ms.Dispose();
					}
					catch (Exception e)
					{
						//mobiles.RemoveAt(i);
						var report = new FailReport();
						report.Failed = e;
						report.FailedMobiles = true;
						report.FailedType = mobile.GetType();
						report.FailedTypeID = entry.TypeID;
						report.FailedSerial = mobile.Serial;

						return report;
					}
				}
			}

			return null;
		}
		private FailReport? TryLoadItems(List<ItemEntry> items)
		{
			foreach (var entry in items)
			{
				if (entry.Data?.Length == 0)
					continue; //ToDo; Find cause & add cleanup

				Item item = entry.Item;
				if (item != null)
				{
					try
					{
						using MemoryStream ms = new MemoryStream(entry.Data);
						using BinaryReader br = new BinaryReader(ms);
						BinaryFileReader reader = new BinaryFileReader(br);

						SetLoadingType(entry.TypeName);
						item.Deserialize(reader);

						reader.Close();
						br.Dispose();
						ms.Dispose();
					}
					catch (System.Exception ex)
					{
						Debug.WriteLine($"Exception loading item {item.Serial}; {ex.Message}.");
						//items.RemoveAt(item.Serial);

						var report = new FailReport();
						report.Failed = ex;
						report.FailedItems = true;
						report.FailedType = item.GetType();
						report.FailedTypeID = entry.TypeID;
						report.FailedSerial = item.Serial;

						return report;
					}
				}
			}

			return null;
		}
		private FailReport? TryLoadGuilds(List<GuildEntry> guilds)
		{
			foreach (var entry in guilds)
			{
				BaseGuild guild = entry.Guild;
				if (guild != null)
				{
					try
					{
						using MemoryStream ms = new MemoryStream(entry.Data);
						using BinaryReader br = new BinaryReader(ms);
						BinaryFileReader reader = new BinaryFileReader(br);

						guild.Deserialize(reader);

						reader.Close();
						br.Dispose();
						ms.Dispose();
					}
					catch (System.Exception ex)
					{
						Debug.WriteLine($"Exception loading item {guild.Id}; {ex.Message}.");
						//items.RemoveAt(item.Serial);

						var report = new FailReport();
						report.Failed = ex;
						report.FailedItems = true;
						report.FailedType = guild.GetType();
						report.FailedTypeID = entry.TypeID;
						report.FailedSerial = guild.Id;

						return report;
					}
				}
			}

			return null;
		}

		private static readonly Type[] m_SerialTypeArray = new Type[1] { typeof(Serial) };
		private List<Tuple<ConstructorInfo, string>> ReadTypes(IEnumerable<ServerData.IEntityType> entityTypes, out List<Type> types)
		{
			int entityTypesCount = entityTypes.Count();
			List<Tuple<ConstructorInfo, string>> constructorInfoList = new List<Tuple<ConstructorInfo, string>>(entityTypesCount);
			Type[] worldItemTypes = new Type[entityTypesCount];

			foreach (var itemType in entityTypes)
			{
				string typeName = itemType.Name;

				Type t = ScriptCompiler.FindTypeByFullName(typeName);

				if (t == null)
				{
					Console.WriteLine("failed");

					if (!Core.Service)
					{
						Console.WriteLine("Error: Type '{0}' was not found. Delete all of those types? (y/n)", typeName);

						if (Console.ReadKey(true).Key == ConsoleKey.Y)
						{
							constructorInfoList.Add(null);
							Console.Write("World: Loading...");
							continue;
						}

						Console.WriteLine("Types will not be deleted. An exception will be thrown.");
					}
					else
					{
						Console.WriteLine("Error: Type '{0}' was not found.", typeName);
					}

					throw new Exception(String.Format("Bad type '{0}'", typeName));
				}

				ConstructorInfo ctor = t.GetConstructor(m_SerialTypeArray);

				if (ctor != null)
				{
					worldItemTypes[itemType.IndexRef] = t;
					constructorInfoList.Add(new Tuple<ConstructorInfo, string>(ctor, typeName));
				}
				else
				{
					throw new Exception(String.Format("Type '{0}' does not have a serialization constructor", t));
				}
			}

			types = worldItemTypes.ToList();
			return constructorInfoList;
		}

		protected void SaveMobiles()
		{
			Dictionary<Serial, Mobile> mobiles = World.Mobiles;
			var mobileSerials = context.Mobiles.Select(m => m.Serial).ToList();
			foreach (Mobile mobile in mobiles.Values)
			{
				var data = GetMobileData(mobile);
				var si = mobileSerials.BinarySearch((int)mobile.Serial);
				if (si >= 0)
				{
					var affected = context.Mobiles.Where(m => m.Serial == (int)mobile.Serial).ExecuteUpdate(setter => setter.SetProperty(m => m.Data, data));
					Debug.WriteLineIf(affected <= 0, $"DatabaseSaveStrategy.SaveMobiles: {affected} row(s) affected for {(int)mobile.Serial}.");
				}
				else
				{
					context.Mobiles.Add(
						new ServerData.Mobile()
						{
							TypeRef = mobile.m_TypeRef,
							Serial = (int)mobile.Serial,
							Data = data
						});
				}
			}
			Stopwatch saveStopwatch = new Stopwatch();
			saveStopwatch.Start();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveMobiles: SaveChanges started.");
			context.SaveChanges();
			saveStopwatch.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveMobiles: SaveChanges finished in {saveStopwatch.Elapsed}.");

			var deletedMobiles = World.SliceRemovedMobiles();
			foreach (var toRemove in deletedMobiles)
			{
				try
				{
					if (context.Mobiles.Where(m => m.Serial == (int)toRemove.Serial).ExecuteDelete() <= 0)
					{
						Debug.WriteLine($"Failed to delete Mobile; {(int)toRemove.Serial} ({toRemove})");
					}
				}
				catch (System.Exception ex)
				{
					Debug.WriteLine($"Failed to delete Mobile; {(int)toRemove.Serial} ({toRemove}) with {ex}; {ex.Message}.");
				}
			}

			var mobileTypes = World.m_MobileTypes;
			for (int i = 0; i < mobileTypes.Count; i++)
			{
				var typeName = mobileTypes[i]?.FullName ?? string.Empty;
				var affected = context.MobileTypes.Where(mt => mt.IndexRef == i).ExecuteUpdate(setter => setter.SetProperty(mt => mt.Name, typeName));
				if (affected <= 0)
				{
					context.MobileTypes.Add(new ServerData.MobileType()
					{
						IndexRef = i,
						Name = typeName
					});
				}
			}
			saveStopwatch.Start();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: SaveChanges started.");
			context.SaveChanges();
			saveStopwatch.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: SaveChanges finished in {saveStopwatch.Elapsed}.");
		}
		private byte[] GetMobileData(Mobile mobile)
		{
			using MemoryStream memoryStream = new MemoryStream();
			BinaryFileWriter bin = new BinaryFileWriter(memoryStream, true);

			mobile.Serialize(bin);

			bin.Flush();
			bin.Close();

			mobile.FreeCache();

			return memoryStream.GetBuffer();
		}

		protected void SaveItems()
		{
			List<Item> itemToSave = World.Items.Values.ToList(); // World.SliceChangedItems();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: {itemToSave.Count} item changes(s) to save...");
			var itemSerials = context.Items.Select(m => m.Serial).ToList();

			foreach (var item in itemToSave)
			{
				int serial = (int)item.Serial;
				var serialIndex = itemSerials.BinarySearch(serial);				
				var data = GetItemData(item);
				if (serialIndex >= 0)
				{
					var affected = context.Items.Where(i => i.Serial == serial).ExecuteUpdate(setter => setter.SetProperty(m => m.Data, data));
					Debug.WriteLineIf(affected <= 0, $"DatabaseSaveStrategy.SaveItems: {affected} row(s) affected for {serial}.");
				}
				else
				{
					context.Items.Add(new ServerData.Item()
					{
						TypeRef = item.m_TypeRef,
						Serial = serial,
						Data = data
					});
					itemSerials.Add(serial);
				}
			}
			Stopwatch saveStopwatch = new Stopwatch();
			saveStopwatch.Start();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: SaveChanges started.");
			context.SaveChanges();
			saveStopwatch.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: SaveChanges finished in {saveStopwatch.Elapsed}.");
			saveStopwatch.Reset();

			var deletedItems = World.SliceRemovedItems();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: {deletedItems.Count} item(s) to remove.");
			foreach (var itemToRemove in deletedItems)
			{
				try
				{
					if (context.Items.Where(i => i.Serial == (int)itemToRemove.Serial).ExecuteDelete() <= 0)
					{
						Debug.WriteLine($"Failed to delete item; {(int)itemToRemove.Serial} ({itemToRemove})");
					}
				}
				catch (System.Exception ex)
				{
					Debug.WriteLine($"Failed to delete item; {(int)itemToRemove.Serial} ({itemToRemove}) with {ex}; {ex.Message}.");
				}
			}

			//Dictionary<int, Type> newTypesToSave = World.newItemTypes;
			//World.newItemTypes = new Dictionary<int, Type>();

			var typesToSave = World.m_ItemTypes.ToList();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: {typesToSave.Count} itemTypes(s) to save.");

			for (int i = 0; i < typesToSave.Count; i++) //var typeToAdd in newTypesToSave)
			{
				var typeName = typesToSave[i]?.FullName ?? string.Empty;
				var affected = context.ItemTypes.Where(it => it.IndexRef == i).ExecuteUpdate(setter => setter.SetProperty(it => it.Name, typeName));
				if (affected <= 0)
				{
					context.ItemTypes.Add(
						new ServerData.ItemType()
						{
							IndexRef = i,
							Name = typeName
						});
				}
			}
			saveStopwatch.Start();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: SaveChanges started.");
			context.SaveChanges();
			saveStopwatch.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveItems: SaveChanges finished in {saveStopwatch.Elapsed}.");
		}
		private byte[] GetItemData(Item item)
		{
			DateTime n = DateTime.UtcNow;
			if (item.Decays && item.Parent == null && item.Map != Map.Internal && (item.LastMoved + item.DecayTime) <= n)
			{
				_decayQueue.Enqueue(item);
				Console.WriteLine($"Item {item.Serial} added to decayQueue.");
				return new byte[0];
			}

			using MemoryStream memoryStream = new MemoryStream();
			BinaryFileWriter bin = new BinaryFileWriter(memoryStream, true);

			item.Serialize(bin);

			bin.Flush();
			bin.Close();

			item.FreeCache();

			return memoryStream.GetBuffer();
		}

		protected void SaveGuilds()
		{
			foreach (BaseGuild guild in BaseGuild.List.Values)
			{
				var guildToUpdate = context.Guilds.Find(guild.Id);
				if (guildToUpdate != null)
				{
					guildToUpdate.Data = GetGuildData(guild);
					context.Guilds.Update(guildToUpdate);
				}
				else
				{
					context.Guilds.Add(
						new ServerData.Guild()
						{
							Id = guild.Id,
							Data = GetGuildData(guild)
						});
				}
			}

			Stopwatch saveStopwatch = new Stopwatch();
			saveStopwatch.Start();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveGuilds: SaveChanges started.");
			context.SaveChanges();
			saveStopwatch.Stop();
			Debug.WriteLine($"DatabaseSaveStrategy.SaveGuilds: SaveChanges finished in {saveStopwatch.Elapsed}.");
		}
		private byte[] GetGuildData(BaseGuild guild)
		{
			using MemoryStream memoryStream = new MemoryStream();
			BinaryFileWriter bin = new BinaryFileWriter(memoryStream, true);

			guild.Serialize(bin);

			bin.Flush();
			bin.Close();

			return memoryStream.GetBuffer();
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
		}
	}
}