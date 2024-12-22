using Server.Gumps;
using Server.Mobiles;
using Server.Multis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Items
{
	public class ShopkeepChest : Item
	{
		private ShopkeepPack pack;
		public ShopkeepPack Strongbox { get { return pack; } set { pack = value; } }

		private Spawner spawner;

		public ShopkeepChest(ShopkeepPack shopkeepStrongbox) : base(0x9AB)
		{
			pack = shopkeepStrongbox;
			spawner = new Spawner(1, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(8), 0, 5, new List<string>() { "PlayerShopkeeper" });
			spawner.UsesSpawnerHome = true;
			spawner.OnSpawn += spawnerOnSpawn;
		}

		public ShopkeepChest(Serial serial) : base(serial)
		{
		}

		private void spawnerOnSpawn(ISpawnable spawned)
		{
			if (spawned == null)
				return;

			if (!spawned.Serial.IsMobile)
				return;

			Mobile mob = World.FindMobile(spawned.Serial);
			if (mob == null)
				return;

			PlayerShopkeeper shopkeep = mob as PlayerShopkeeper;
			if (shopkeep == null)
				return;

			shopkeep.SetBuyPack(pack);
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)1); // version

			writer.Write(pack);

			writer.WriteItem(spawner);
		}
		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
			switch (version)
			{
				case 0:
					{
						pack = reader.ReadItem<ShopkeepPack>();

						break;
					}
				case 1:
					{
						pack = reader.ReadItem<ShopkeepPack>();
						spawner = reader.ReadItem<Spawner>();
						if (spawner != null)
							spawner.OnSpawn += spawnerOnSpawn;

						break;
					}
			}
		}
		public override bool IsAccessibleTo(Mobile m)
		{
			if (pack == null)
				return true;

			if (pack.Owner == null || pack.Owner.Deleted || m.AccessLevel >= AccessLevel.GameMaster)
				return true;

			return m == pack.Owner && base.IsAccessibleTo(m); //&& m_House.IsCoOwner(m)
		}
		public override void OnDoubleClick(Mobile from)
		{
			if (spawner.Count == 0)
				spawner.Spawn();

			if (from == pack.Owner)
				pack.DisplayTo(from);
		}

		public override void OnLocationChange(Point3D oldLocation)
		{
			base.OnLocationChange(oldLocation);
			spawner.SpawnArea = new Rectangle2D(this.Location.X, this.Location.Y, 1, 1);
			spawner.Location = this.Location;
			//spawner.MoveToWorld(this.Location, this.Map);
		}
		public override void OnMapChange()
		{
			base.OnMapChange();
			spawner.Map = this.Map;
		}
	}

	public class ShopkeepSpawner : Spawner
	{
		public ShopkeepSpawner() : base(1, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(8), 0, 5, new List<string>() { "PlayerShopkeeper" })
		{
		}

		public ShopkeepSpawner(Serial serial) : base(serial)
		{
		}
		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
		}
		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
		}
	}
	public class ShopkeepPack : MetalChest
	{
		private Mobile vendorOwner;
		private Dictionary<Type, ItemShopkeepInfo> itemSettings;
		private int gold;
		public override int DefaultMaxWeight { get { return 0; } }
		public Dictionary<Type, ItemShopkeepInfo> ItemSettings { get { return itemSettings; } }

		public Mobile Owner { get { return vendorOwner; } }
		public int Gold { get { return gold; } set { gold = value; } }

		public ShopkeepPack(Mobile owner) : base()
		{
			vendorOwner = owner;
			itemSettings = new Dictionary<Type, ItemShopkeepInfo>();
		}
		public ShopkeepPack(Serial serial) : base(serial)
		{
		}
		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)1); // version

			writer.WriteMobile(vendorOwner);

			writer.Write((int)ItemSettings.Count);
			foreach (ItemShopkeepInfo vi in ItemSettings.Values)
			{
				writer.Write((Item)vi.Item);
				writer.Write((int)vi.BuyPrice);
				writer.Write((int)vi.SellPrice);
				writer.Write((int)vi.SellLimit);
				writer.Write((bool)vi.KeepOne);
			}

			writer.Write((int)gold);
		}
		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();

			vendorOwner = reader.ReadMobile();

			int count = reader.ReadInt();
			itemSettings = new Dictionary<Type, ItemShopkeepInfo>(count);
			for (int i = 0; i < count; i++)
			{
				Item item = reader.ReadItem();
				int buyPrice = reader.ReadInt();
				int sellPrice = reader.ReadInt();
				int sellLimit = reader.ReadInt();
				bool keepOne = false;
				if (version >= 1)
					keepOne = reader.ReadBool();

				itemSettings.Add(item.GetType(), new ItemShopkeepInfo() { Item = item, BuyPrice = buyPrice, SellPrice = sellPrice, SellLimit = sellLimit, KeepOne = keepOne });
			}

			gold = reader.ReadInt();
		}

		private void AddItemInfo(Mobile from, Item item)
		{
			if (ItemSettings.ContainsKey(item.GetType()))
				return;

			ItemShopkeepInfo itemShopkeepInfo = new ItemShopkeepInfo() { Item = item };
			itemSettings.Add(item.GetType(), itemShopkeepInfo);
			from.CloseGump(typeof(ItemSettingsVendorGump));
			from.SendGump(new ItemSettingsVendorGump(this, from, itemShopkeepInfo));
		}
		private void RemoveItemInfo(Item item)
		{
			Type itemType = item.GetType();
			if (!ItemSettings.ContainsKey(itemType))
				return;

			if (!this.Items.Any(i => i.GetType() == itemType))
				ItemSettings.Remove(itemType);
		}

		public override void OnItemAdded(Item item)
		{
			AddItemInfo(vendorOwner, item);
			base.OnItemAdded(item);
		}
		public override void OnItemRemoved(Item item)
		{
			RemoveItemInfo(item);
			base.OnItemRemoved(item);
		}

		public override void OnDoubleClick(Mobile from)
		{
			if (from == vendorOwner || from.AccessLevel > AccessLevel.Player)
				base.OnDoubleClick(from);
		}

		public int GetCountOfItemType(Type itemType)
		{
			int count = 0;

			Item[] vendorItems = this.FindItemsByType(itemType);
			foreach (var item in vendorItems)
			{
				count += item.Amount;
			}

			return count;
		}
	}
}
