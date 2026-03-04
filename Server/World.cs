/***************************************************************************
 *                                 World.cs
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
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Diagnostics;
using Server;
using Server.Mobiles;
using Server.Accounting;
using Server.Network;
using Server.Guilds;

namespace Server
{
	public static class World
	{

		private static Dictionary<Serial, Mobile> m_Mobiles = new Dictionary<Serial, Mobile>();
		private static Dictionary<Serial, Item> m_Items = new Dictionary<Serial, Item>();
		private static List<Item> m_ChangedItems = new List<Item>();
		private static Queue<Item> m_RemovedItems = new Queue<Item>();
		private static Queue<Mobile> m_RemovedMobiles = new Queue<Mobile>();

		private static bool m_Loading;
		private static bool m_Loaded;

		private static bool m_Saving;
		private static ManualResetEvent m_DiskWriteHandle = new ManualResetEvent(true);

		private static Queue<IEntity> _addQueue, _deleteQueue;

		public static bool Saving { get { return m_Saving; } }
		public static bool Loaded { get { return m_Loaded; } }
		public static bool Loading { get { return m_Loading; } }

		public readonly static string MobileIndexPath = Path.Combine("Saves/Mobiles/", "Mobiles.idx");
		public readonly static string MobileTypesPath = Path.Combine("Saves/Mobiles/", "Mobiles.tdb");
		public readonly static string MobileDataPath = Path.Combine("Saves/Mobiles/", "Mobiles.bin");

		public readonly static string ItemIndexPath = Path.Combine("Saves/Items/", "Items.idx");
		public readonly static string ItemTypesPath = Path.Combine("Saves/Items/", "Items.tdb");
		public readonly static string ItemDataPath = "Saves/Items/"; //Path.Combine("Saves/Items/", "Items.bin");

		public readonly static string GuildIndexPath = Path.Combine("Saves/Guilds/", "Guilds.idx");
		public readonly static string GuildDataPath = Path.Combine("Saves/Guilds/", "Guilds.bin");

		public static void NotifyDiskWriteComplete()
		{
			if (m_DiskWriteHandle.Set())
			{
				Console.WriteLine("Closing Save Files. ");
			}
		}

		public static void WaitForWriteCompletion()
		{
			m_DiskWriteHandle.WaitOne();
		}

		public static Dictionary<Serial, Mobile> Mobiles
		{
			get { return m_Mobiles; } internal set { m_Mobiles = value; }
		}

		public static Dictionary<Serial, Item> Items
		{
			get { return m_Items; } internal set { m_Items = value; }
		}
		public static List<Item> SliceChangedItems()
		{
			List<Item> changedItems;
			lock (m_ChangedItems)
			{
				changedItems = m_ChangedItems;
				m_ChangedItems = new List<Item>();
			}
			return changedItems;
		}
		public static void QueueItemChanges(Item changingItem)
		{
			if (World.Loading)
				return;

			lock (m_ChangedItems)
				m_ChangedItems.Add(changingItem);
		}
		public static Queue<Item> SliceRemovedItems()
		{
			Queue<Item> removedItems;
			lock (m_RemovedItems)
			{
				removedItems = m_RemovedItems;
				m_RemovedItems = new Queue<Item>();
			}
			return removedItems;
		}		
		public static Queue<Mobile> SliceRemovedMobiles()
		{
			Queue<Mobile> removedMobiles;
			lock (m_RemovedMobiles)
			{
				removedMobiles = m_RemovedMobiles;
				m_RemovedMobiles = new Queue<Mobile>();
			}
			return removedMobiles;
		}

		public static bool OnDelete(IEntity entity)
		{
			Console.WriteLine($"World.OnDelete {(int)entity.Serial} ({entity})");
			if (m_Saving || m_Loading)
			{
				if (m_Saving)
				{
					AppendSafetyLog("delete", entity);
				}

				_deleteQueue.Enqueue(entity);

				return false;
			}

			return true;
		}

		public static void Broadcast(int hue, bool ascii, string text)
		{
			Packet p;

			if (ascii)
				p = new AsciiMessage(Serial.MinusOne, -1, MessageType.Regular, hue, 3, "System", text);
			else
				p = new UnicodeMessage(Serial.MinusOne, -1, MessageType.Regular, hue, 3, "ENU", "System", text);

			List<NetState> list = NetState.Instances;

			p.Acquire();

			for (int i = 0; i < list.Count; ++i)
			{
				if (list[i].Mobile != null)
					list[i].Send(p);
			}

			p.Release();

			NetState.FlushAll();
		}

		public static void Broadcast(int hue, bool ascii, string format, params object[] args)
		{
			Broadcast(hue, ascii, String.Format(format, args));
		}

		public interface IEntityEntry
		{
			Serial Serial { get; }
			int TypeID { get; }
			byte[] Data { get; }
			//long Position { get; }
			//int Length { get; }
		}

		public sealed class GuildEntry : IEntityEntry
		{
			private BaseGuild m_Guild;
			private long m_Position;
			private int m_Length;
			public byte[] m_Data;

			public byte[] Data
			{
				get
				{
					return m_Data;
				}
			}

			public BaseGuild Guild
			{
				get
				{
					return m_Guild;
				}
			}

			public Serial Serial
			{
				get
				{
					return m_Guild == null ? 0 : m_Guild.Id;
				}
			}

			public int TypeID
			{
				get
				{
					return 0;
				}
			}

			public long Position
			{
				get
				{
					return m_Position;
				}
			}

			public int Length
			{
				get
				{
					return m_Length;
				}
			}

			public GuildEntry(BaseGuild g, long pos, int length)
			{
				m_Guild = g;
				m_Position = pos;
				m_Length = length;
			}
			public GuildEntry(BaseGuild g)
			{
				m_Guild = g;
			}
			public GuildEntry(BaseGuild g, byte[] data) : this(g)
			{
				m_Data = data;
			}
		}

		public sealed class ItemEntry : IEntityEntry
		{
			private Item m_Item;
			private int m_TypeID;
			private string m_TypeName;
			private long m_Position;
			private int m_Length;

			public byte[] m_Data;

			public byte[] Data
			{
				get
				{
					return m_Data;
				}
			}
			public Item Item
			{
				get
				{
					return m_Item;
				}
			}

			public Serial Serial
			{
				get
				{
					return m_Item == null ? Serial.MinusOne : m_Item.Serial;
				}
			}

			public int TypeID
			{
				get
				{
					return m_TypeID;
				}
			}

			public string TypeName
			{
				get
				{
					return m_TypeName;
				}
			}

			public long Position
			{
				get
				{
					return m_Position;
				}
			}

			public int Length
			{
				get
				{
					return m_Length;
				}
			}

			public ItemEntry(Item item, int typeID, string typeName, long pos, int length)
			{
				m_Item = item;
				m_TypeID = typeID;
				m_TypeName = typeName;
				m_Position = pos;
				m_Length = length;
			}
			public ItemEntry(Item item, int typeID, string typeName, byte[] data) //, long pos, int length)
			{
				m_Item = item;
				m_TypeID = typeID;
				m_TypeName = typeName;
				m_Data = data;
			}
		}

		public sealed class MobileEntry : IEntityEntry
		{
			private Mobile m_Mobile;
			private int m_TypeID;
			private string m_TypeName;
			private long m_Position;
			private int m_Length;
			public byte[] m_Data;

			public byte[] Data
			{
				get
				{
					return m_Data;
				}
			}

			public Mobile Mobile
			{
				get
				{
					return m_Mobile;
				}
			}

			public Serial Serial
			{
				get
				{
					return m_Mobile == null ? Serial.MinusOne : m_Mobile.Serial;
				}
			}

			public int TypeID
			{
				get
				{
					return m_TypeID;
				}
			}

			public string TypeName
			{
				get
				{
					return m_TypeName;
				}
			}

			public long Position
			{
				get
				{
					return m_Position;
				}
			}

			public int Length
			{
				get
				{
					return m_Length;
				}
			}

			public MobileEntry(Mobile mobile, int typeID, string typeName, long pos, int length)
			{
				m_Mobile = mobile;
				m_TypeID = typeID;
				m_TypeName = typeName;
				m_Position = pos;
				m_Length = length;
			}
			public MobileEntry(Mobile mobile, int typeID, string typeName, byte[] data)
			{
				m_Mobile = mobile;
				m_TypeID = typeID;
				m_TypeName = typeName;
				m_Data = data;
			}
		}

		private static string m_LoadingType;

		public static string LoadingType
		{
			get { return m_LoadingType; }
			internal set { m_LoadingType = value; }
		}

		private static readonly Type[] m_SerialTypeArray = new Type[1] { typeof(Serial) };

		public static List<Tuple<ConstructorInfo, string>> ReadTypes(BinaryReader tdbReader)
		{
			int count = tdbReader.ReadInt32();

			List<Tuple<ConstructorInfo, string>> types = new List<Tuple<ConstructorInfo, string>>(count);

			for (int i = 0; i < count; ++i)
			{
				string typeName = tdbReader.ReadString();

				Type t = ScriptCompiler.FindTypeByFullName(typeName);

				if (t == null)
				{
					Console.WriteLine("failed");

					if (!Core.Service)
					{
						Console.WriteLine("Error: Type '{0}' was not found. Delete all of those types? (y/n)", typeName);

						if (Console.ReadKey(true).Key == ConsoleKey.Y)
						{
							types.Add(null);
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
					types.Add(new Tuple<ConstructorInfo, string>(ctor, typeName));
				}
				else
				{
					throw new Exception(String.Format("Type '{0}' does not have a serialization constructor", t));
				}
			}

			return types;
		}

		public static void Load()
		{
			if (m_Loaded)
				return;

			m_Loaded = true;
			m_LoadingType = null;

			Console.WriteLine("World: Loading...");

			Stopwatch watch = Stopwatch.StartNew();

			m_Loading = true;

			_addQueue = new Queue<IEntity>();
			_deleteQueue = new Queue<IEntity>();
			m_ChangedItems = new List<Item>();
			m_RemovedItems = new Queue<Item>();

			SaveStrategy strategy = SaveStrategy.Acquire();
			var entries = strategy.LoadIndexes();	
			var failReport = strategy.Load(entries);

			m_LoadingType = null;			

			if (failReport != null)
			{
				Console.WriteLine("An error was encountered while loading a saved object");

				Console.WriteLine(" - Type: {0}", failReport.FailedType);
				Console.WriteLine(" - Serial: {0}", failReport.FailedSerial);

				if (!Core.Service)
				{
					Console.WriteLine("Delete the object? (y/n)");

					if (Console.ReadKey(true).Key == ConsoleKey.Y)
					{
						if (failReport.FailedType != typeof(BaseGuild))
						{
							Console.WriteLine("Delete all objects of that type? (y/n)");

							if (Console.ReadKey(true).Key == ConsoleKey.Y)
							{
								if (failReport.FailedMobiles)
								{
									for (int i = 0; i < entries.Mobiles.Count;)
									{
										if (entries.Mobiles[i].TypeID == failReport.FailedTypeID)
											entries.Mobiles.RemoveAt(i);
										else
											++i;
									}
								}
								else if (failReport.FailedItems)
								{
									for (int i = 0; i < entries.Items.Count;)
									{
										if (entries.Items[i].TypeID == failReport.FailedTypeID)
											entries.Items.RemoveAt(i);
										else
											++i;
									}
								}
							}
						}

						SaveIndex<MobileEntry>(entries.Mobiles, MobileIndexPath);
						SaveIndex<ItemEntry>(entries.Items, ItemIndexPath);
						SaveIndex<GuildEntry>(entries.Guilds, GuildIndexPath);
					}

					Console.WriteLine("After pressing return an exception will be thrown and the server will terminate.");
					Console.ReadLine();
				}
				else
				{
					Console.WriteLine("An exception will be thrown and the server will terminate.");
				}

				throw new Exception(String.Format("Load failed (items={0}, mobiles={1}, guilds={2}, type={3}, serial={4})", failReport.FailedItems, failReport.FailedMobiles, failReport.FailedGuilds, failReport.FailedType, failReport.FailedSerial), failReport.Failed);
			}

			EventSink.InvokeWorldLoad();

			m_Loading = false;

			ProcessSafetyQueues();

			foreach (Item item in m_Items.Values)
			{
				if (item.Parent == null)
					item.UpdateTotals();

				item.ClearProperties();
			}

			foreach (Mobile m in m_Mobiles.Values)
			{
				m.UpdateRegion(); // Is this really needed?
				m.UpdateTotals();

				m.ClearProperties();
			}

			watch.Stop();

			Console.WriteLine("done ({1} items, {2} mobiles) ({0:F2} seconds)", watch.Elapsed.TotalSeconds, m_Items.Count, m_Mobiles.Count);
		}

		private static void ProcessSafetyQueues()
		{
			while (_addQueue.Count > 0)
			{
				IEntity entity = _addQueue.Dequeue();

				Item item = entity as Item;

				if (item != null)
				{
					AddItem(item);
				}
				else
				{
					Mobile mob = entity as Mobile;

					if (mob != null)
					{
						AddMobile(mob);
					}
				}
			}

			while (_deleteQueue.Count > 0)
			{
				IEntity entity = _deleteQueue.Dequeue();

				Item item = entity as Item;

				if (item != null)
				{
					item.Delete();
				}
				else
				{
					Mobile mob = entity as Mobile;

					if (mob != null)
					{
						mob.Delete();
					}
				}
			}
		}

		private static void AppendSafetyLog(string action, IEntity entity)
		{
			string message = String.Format("Warning: Attempted to {1} {2} during world save." +
				"{0}This action could cause inconsistent state." +
				"{0}It is strongly advised that the offending scripts be corrected.",
				Environment.NewLine,
				action, entity
			);

			Console.WriteLine(message);

			try
			{
				using (StreamWriter op = new StreamWriter("world-save-errors.log", true))
				{
					op.WriteLine("{0}\t{1}", DateTime.UtcNow, message);
					op.WriteLine(new StackTrace(2).ToString());
					op.WriteLine();
				}
			}
			catch
			{
			}
		}

		private static void SaveIndex<T>(List<T> list, string path) where T : IEntityEntry
		{
			if (!Directory.Exists("Saves/Mobiles/"))
				Directory.CreateDirectory("Saves/Mobiles/");

			if (!Directory.Exists("Saves/Items/"))
				Directory.CreateDirectory("Saves/Items/");

			if (!Directory.Exists("Saves/Guilds/"))
				Directory.CreateDirectory("Saves/Guilds/");

			using (FileStream idx = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				BinaryWriter idxWriter = new BinaryWriter(idx);

				idxWriter.Write(list.Count);

				for (int i = 0; i < list.Count; ++i)
				{
					T e = list[i];

					idxWriter.Write(e.TypeID);
					idxWriter.Write(e.Serial);
					//idxWriter.Write(e.Position);
					//idxWriter.Write(e.Length);
				}

				idxWriter.Close();
			}
		}

		internal static int m_Saves;


		public static void Save(bool message)
		{
			if (m_Saving)
				return;

			++m_Saves;

			NetState.FlushAll();
			NetState.Pause();

			World.WaitForWriteCompletion();//Blocks Save until current disk flush is done.

			m_Saving = true;

			m_DiskWriteHandle.Reset();

			if (message)
				Broadcast(0x35, true, "The world is saving, please wait.");

			SaveStrategy strategy = SaveStrategy.Acquire();
			Console.WriteLine("Core: Using {0} save strategy", strategy.Name.ToLowerInvariant());

			Console.WriteLine("World: Saving...");

			bool exceptionsOccured = false;
			Stopwatch watch = Stopwatch.StartNew();
			try
			{
				strategy.Save();
			}
			catch (Exception e)
			{
				Console.WriteLine($"strategy.Save failed with exception; {e.ToString()}");
				exceptionsOccured = true;
			}
			finally
			{
			try
			{
				EventSink.InvokeWorldSave(new WorldSaveEventArgs(message));
			}
			catch (Exception e)
			{
				Console.WriteLine($"World.InvokeWorldSave: Failed with exception; {e.ToString()}");
				exceptionsOccured = true;
			}
			}
			watch.Stop();

			m_Saving = false;

			//if (!permitBackgroundWrite)
			World.NotifyDiskWriteComplete();    //Sets the DiskWriteHandle.  If we allow background writes, we leave this upto the individual save strategies.

			ProcessSafetyQueues();

			strategy.ProcessDecay();

			Console.WriteLine("Save done in {0:F2} seconds.", watch.Elapsed.TotalSeconds);

			if (message)
			{
				if (!exceptionsOccured)
				{
					Broadcast(0x35, true, "World save complete. The entire process took {0:F1} seconds.", watch.Elapsed.TotalSeconds);
				}
				else
				{
					Broadcast(0x35, true, "World save failed. The entire process took {0:F1} seconds.", watch.Elapsed.TotalSeconds);
				}
			}

			NetState.Resume();
		}

		internal static List<Type> m_ItemTypes;
		//internal static Dictionary<int, Type> newItemTypes = new Dictionary<int, Type>();
		internal static List<Type> m_MobileTypes = new List<Type>();

		public static IEntity FindEntity(Serial serial)
		{
			if (serial.IsItem)
				return FindItem(serial);
			else if (serial.IsMobile)
				return FindMobile(serial);

			return null;
		}

		public static Mobile FindMobile(Serial serial)
		{
			Mobile mob;

			m_Mobiles.TryGetValue(serial, out mob);

			return mob;
		}

		public static void AddMobile(Mobile m)
		{
			if (m_Saving)
			{
				AppendSafetyLog("add", m);
				_addQueue.Enqueue(m);
			}
			else
			{
				m_Mobiles[m.Serial] = m;
			}
		}

		public static Item FindItem(Serial serial)
		{
			Item item;

			m_Items.TryGetValue(serial, out item);

			return item;
		}

		public static void AddItem(Item item)
		{
			if (m_Saving)
			{
				AppendSafetyLog("add", item);
				_addQueue.Enqueue(item);
			}
			else
			{
				m_Items[item.Serial] = item;
			}
		}

		public static void RemoveMobile(Mobile m)
		{
			Debug.WriteLine($"World.RemoveMobile {(int)m.Serial} ({m})");
			m_Mobiles.Remove(m.Serial);
			lock (m_RemovedMobiles)
				m_RemovedMobiles.Enqueue(m);
		}

		public static void RemoveItem(Item item)
		{
			Debug.WriteLine($"World.RemoveItem {(int)item.Serial} ({item})");
			m_Items.Remove(item.Serial);
			lock (m_RemovedItems)
				m_RemovedItems.Enqueue(item);
		}
	}
}