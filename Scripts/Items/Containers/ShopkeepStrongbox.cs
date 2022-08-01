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
	public class ShopkeepStrongbox : MetalChest
	{
		private Mobile vendorOwner;
		private Dictionary<Type, ItemShopkeepInfo> itemSettings;
		public override int DefaultMaxWeight { get { return 0; } }
		public Dictionary<Type, ItemShopkeepInfo> ItemSettings { get { return itemSettings; } }

		public Mobile Owner { get { return vendorOwner; } }

		public ShopkeepStrongbox(Mobile owner) : base()
		{
			vendorOwner = owner;
			itemSettings = new Dictionary<Type, ItemShopkeepInfo>();
		}
		public ShopkeepStrongbox(Serial serial) : base(serial)
		{
		}
		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0); // version

			writer.WriteMobile(vendorOwner);

			writer.Write((int)ItemSettings.Count);
			foreach (ItemShopkeepInfo vi in ItemSettings.Values)
			{
				writer.Write((Item)vi.Item);
				writer.Write((int)vi.BuyPrice);
				writer.Write((int)vi.SellPrice);
				writer.Write((int)vi.SellLimit);
			}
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

				itemSettings.Add(item.GetType(), new ItemShopkeepInfo() { Item = item, BuyPrice = buyPrice, SellPrice = sellPrice, SellLimit = sellLimit });
			}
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
			if (from == vendorOwner)
				base.OnDoubleClick(from);
		}
	}
}
