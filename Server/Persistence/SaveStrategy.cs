/***************************************************************************
 *                             SaveStrategy.cs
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
using System.Reflection;
using Server;
using Server.Guilds;
using static Server.World;

namespace Server
{
	public abstract class SaveStrategy
	{
		private static SaveStrategy saveStrategy = new DatabaseSaveStrategy();
		public static SaveStrategy Acquire()
		{
			return saveStrategy; //new MultipleFilesSaveStrategy();

			if (Core.MultiProcessor)
			{
				int processorCount = Core.ProcessorCount;

				if (processorCount > 2)
				{
					return new DualSaveStrategy(); // return new DynamicSaveStrategy(); (4.0 or return new ParallelSaveStrategy(processorCount); (2.0)
				}
				else
				{
					return new DualSaveStrategy();
				}
			}
			else
			{
				return new StandardSaveStrategy();
			}
		}

		public abstract string Name { get; }
		public abstract void Save();

		public abstract void ProcessDecay();


		public virtual FailReport? Load(EntryCollection entries)
		{
			if (File.Exists(MobileDataPath))
			{
				using (FileStream bin = new FileStream(MobileDataPath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					BinaryFileReader reader = new BinaryFileReader(new BinaryReader(bin));

					for (int i = 0; i < entries.Mobiles.Count; ++i)
					{
						MobileEntry entry = entries.Mobiles[i];
						Mobile m = entry.Mobile;

						if (m != null)
						{
							reader.Seek(entry.Position, SeekOrigin.Begin);

							try
							{
								SetLoadingType(entry.TypeName);
								m.Deserialize(reader);

								if (reader.Position != (entry.Position + entry.Length))
									throw new Exception(String.Format("***** Bad serialize on {0} *****", m.GetType()));
							}
							catch (Exception e)
							{
								entries.Mobiles.RemoveAt(i);
								var report = new FailReport();
								report.Failed = e;
								report.FailedMobiles = true;
								report.FailedType = m.GetType();
								report.FailedTypeID = entry.TypeID;
								report.FailedSerial = m.Serial;

								return report;
							}
						}
					}

					reader.Close();
				}
			}

			if (File.Exists(ItemDataPath))
			{
				using (FileStream bin = new FileStream(ItemDataPath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					BinaryFileReader reader = new BinaryFileReader(new BinaryReader(bin));

					for (int i = 0; i < entries.Items.Count; ++i)
					{
						ItemEntry entry = entries.Items[i];
						Item item = entry.Item;

						if (item != null)
						{
							reader.Seek(entry.Position, SeekOrigin.Begin);

							try
							{
								SetLoadingType(entry.TypeName);
								item.Deserialize(reader);

								if (reader.Position != (entry.Position + entry.Length))
									throw new Exception(String.Format("***** Bad serialize on {0} *****", item.GetType()));
							}
							catch (Exception e)
							{
								entries.Items.RemoveAt(i);

								var report = new FailReport();
								report.Failed = e;
								report.FailedItems = true;
								report.FailedType = item.GetType();
								report.FailedTypeID = entry.TypeID;
								report.FailedSerial = item.Serial;

								return report;
							}
						}
					}

					reader.Close();
				}
			}

			SetLoadingType(null);

			if (File.Exists(GuildDataPath))
			{
				using (FileStream bin = new FileStream(GuildDataPath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					BinaryFileReader reader = new BinaryFileReader(new BinaryReader(bin));

					for (int i = 0; i < entries.Guilds.Count; ++i)
					{
						GuildEntry entry = entries.Guilds[i];
						BaseGuild g = entry.Guild;

						if (g != null)
						{
							reader.Seek(entry.Position, SeekOrigin.Begin);

							try
							{
								g.Deserialize(reader);

								if (reader.Position != (entry.Position + entry.Length))
									throw new Exception(String.Format("***** Bad serialize on Guild {0} *****", g.Id));
							}
							catch (Exception e)
							{
								entries.Guilds.RemoveAt(i);

								var report = new FailReport();
								report.Failed = e;
								report.FailedGuilds = true;
								report.FailedType = typeof(BaseGuild);
								report.FailedTypeID = g.Id;
								report.FailedSerial = g.Id;

								return report;
							}
						}
					}

					reader.Close();
				}
			}

			return null;
		}
		public virtual EntryCollection LoadIndexes()
		{
			int mobileCount = 0, itemCount = 0, guildCount = 0;

			object[] ctorArgs = new object[1];
			EntryCollection entries = new EntryCollection();

			if (File.Exists(MobileIndexPath) && File.Exists(MobileTypesPath))
			{
				using (FileStream idx = new FileStream(MobileIndexPath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					BinaryReader idxReader = new BinaryReader(idx);

					using (FileStream tdb = new FileStream(MobileTypesPath, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						BinaryReader tdbReader = new BinaryReader(tdb);

						List<Tuple<ConstructorInfo, string>> types = ReadTypes(tdbReader);

						mobileCount = idxReader.ReadInt32();

						World.Mobiles = new Dictionary<Serial, Mobile>(mobileCount);

						for (int i = 0; i < mobileCount; ++i)
						{
							int typeID = idxReader.ReadInt32();
							int serial = idxReader.ReadInt32();
							long pos = idxReader.ReadInt64();
							int length = idxReader.ReadInt32();

							Tuple<ConstructorInfo, string> objs = types[typeID];

							if (objs == null)
								continue;

							Mobile m = null;
							ConstructorInfo ctor = objs.Item1;
							string typeName = objs.Item2;

							try
							{
								ctorArgs[0] = (Serial)serial;
								m = (Mobile)(ctor.Invoke(ctorArgs));
							}
							catch
							{
							}

							if (m != null)
							{
								entries.Mobiles.Add(new MobileEntry(m, typeID, typeName, pos, length));
								AddMobile(m);
							}
						}

						tdbReader.Close();
					}

					idxReader.Close();
				}
			}
			else
			{
				World.Mobiles = new Dictionary<Serial, Mobile>();
			}

			if (File.Exists(ItemIndexPath) && File.Exists(ItemTypesPath))
			{
				using (FileStream idx = new FileStream(ItemIndexPath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					BinaryReader idxReader = new BinaryReader(idx);

					using (FileStream tdb = new FileStream(ItemTypesPath, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						BinaryReader tdbReader = new BinaryReader(tdb);

						List<Tuple<ConstructorInfo, string>> types = ReadTypes(tdbReader);

						itemCount = idxReader.ReadInt32();

						World.Items = new Dictionary<Serial, Item>(itemCount);

						for (int i = 0; i < itemCount; ++i)
						{
							int typeID = idxReader.ReadInt32();
							int serial = idxReader.ReadInt32();
							long pos = idxReader.ReadInt64();
							int length = idxReader.ReadInt32();

							Tuple<ConstructorInfo, string> objs = types[typeID];

							if (objs == null)
								continue;

							Item item = null;
							ConstructorInfo ctor = objs.Item1;
							string typeName = objs.Item2;

							try
							{
								ctorArgs[0] = (Serial)serial;
								item = (Item)(ctor.Invoke(ctorArgs));
							}
							catch
							{
							}

							if (item != null)
							{
								entries.Items.Add(new ItemEntry(item, typeID, typeName, pos, length));
								AddItem(item);
							}
						}

						tdbReader.Close();
					}

					idxReader.Close();
				}
			}
			else
			{
				World.Items = new Dictionary<Serial, Item>();
			}

			if (File.Exists(GuildIndexPath))
			{
				using (FileStream idx = new FileStream(GuildIndexPath, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					BinaryReader idxReader = new BinaryReader(idx);

					guildCount = idxReader.ReadInt32();

					CreateGuildEventArgs createEventArgs = new CreateGuildEventArgs(-1);
					for (int i = 0; i < guildCount; ++i)
					{
						idxReader.ReadInt32();//no typeid for guilds
						int id = idxReader.ReadInt32();
						long pos = idxReader.ReadInt64();
						int length = idxReader.ReadInt32();

						createEventArgs.Id = id;
						EventSink.InvokeCreateGuild(createEventArgs);
						BaseGuild guild = createEventArgs.Guild;
						if (guild != null)
							entries.Guilds.Add(new GuildEntry(guild, pos, length));
					}

					idxReader.Close();
				}
			}

			return entries;
		}

		public void SetLoadingType(string typeName)
		{
			World.LoadingType = typeName;
		}

		public class EntryCollection
		{
			List<ItemEntry> items = new List<ItemEntry>();
			List<MobileEntry> mobiles = new List<MobileEntry>();
			List<GuildEntry> guilds = new List<GuildEntry>();

			public List<ItemEntry> Items { get => items; set => items = value; }
			public List<MobileEntry> Mobiles { get => mobiles; set => mobiles = value; }
			public List<GuildEntry> Guilds { get => guilds; set => guilds = value; }
		}
		public class FailReport
		{
			bool failedMobiles = false, failedItems = false, failedGuilds = false;
			Type failedType = null;
			Serial failedSerial = Serial.Zero;
			Exception failed = null;
			int failedTypeID = 0;

			public bool FailedMobiles { get => failedMobiles; set => failedMobiles = value; }
			public bool FailedItems { get => failedItems; set => failedItems = value; }
			public bool FailedGuilds { get => failedGuilds; set => failedGuilds = value; }
			public Exception Failed { get => failed; set => failed = value; }
			public Serial FailedSerial { get => failedSerial; set => failedSerial = value; }
			public Type FailedType { get => failedType; set => failedType = value; }
			public int FailedTypeID { get => failedTypeID; set => failedTypeID = value; }
		}
	}
}