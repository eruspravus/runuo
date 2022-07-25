using Server.Items;
using Server.Multis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Mobiles
{
	public class PlayerShopkeeper : BaseVendor
	{
		private ShopkeepStrongbox strongbox;
		private List<SBInfo> sbInfos = new List<SBInfo>();

		public ShopkeepStrongbox Strongbox { get { return strongbox; } set { strongbox = value; } }
		protected override List<SBInfo> SBInfos { get { return sbInfos; } }

		public PlayerShopkeeper(ShopkeepStrongbox shopkeepStrongbox) : base("the Shopkeeper")
		{
			strongbox = shopkeepStrongbox;

			InitStats(100, 100, 25);
			InitBody();
			InitOutfit();
		}
		public PlayerShopkeeper(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0); // version

			writer.Write(strongbox);
		}
		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
			switch (version)
			{
				case 0:
					{
						strongbox = reader.ReadItem() as ShopkeepStrongbox;

						break;
					}
			}
		}
		public override void InitSBInfo()
		{
			sbInfos.Add(new SBPlayerShopkeeper(this));
		}
	}

	public class SBPlayerShopkeeper : SBInfo
	{
		private PlayerShopkeeper shopkeeper;

		public SBPlayerShopkeeper(PlayerShopkeeper playerShopkeeper)
		{
			shopkeeper = playerShopkeeper;
		}

		public override IShopSellInfo SellInfo { get { return new InternalSellInfo(shopkeeper); } }
		public override List<IBuyItemInfo> BuyInfo
		{
			get { return new InternalBuyInfo(shopkeeper); }
		}
		public class InternalBuyInfo : List<IBuyItemInfo>
		{
			private PlayerShopkeeper playerShopkeeper;
			new public IBuyItemInfo this[int index]
			{
				get
				{
					if (playerShopkeeper == null)
						return null;
					if (playerShopkeeper.Strongbox == null)
						return null;
					if (index > playerShopkeeper.Strongbox.ItemSettings.Count)
						return null;

					var infoArray = playerShopkeeper.Strongbox.ItemSettings.Values.Where(ii => ii.BuyPrice > 0 && ii.Item.Amount > 0).ToArray();
					return new VendorBuyItemInfo(infoArray[index].Item, infoArray[index].BuyPrice);
				}
			}
			public InternalBuyInfo(PlayerShopkeeper shopkeeper)
			{
				playerShopkeeper = shopkeeper;
			}
		}
		public class VendorBuyItemInfo : IBuyItemInfo
		{
			private Item item;
			private int price;

			public int ControlSlots { get { return 0; } }

			public int PriceScalar { get { return price; } set { } }

			public int Price
			{
				get { return price; }
			}

			public string Name
			{
				get { return item.Name; }
			}

			public int Hue
			{
				get { return item.Hue; }
			}

			public int ItemID
			{
				get { return item.ItemID; }
			}

			public int Amount { get { return item.Amount; } set { item.Amount = value; } }

			public int MaxAmount { get { return item.Amount; } set { item.Amount = value; } }

			public VendorBuyItemInfo(Item itemForSale, int priceToBuy)
			{
				price = priceToBuy;
				item = itemForSale;
			}

			public IEntity GetEntity()
			{
				if (item.Stackable)
				{
					if (item.Amount > 1)
					{
						return (Item)Activator.CreateInstance(item.GetType());
					}
				}

				return item;
			}

			public void OnRestock()
			{
			}

			public bool Restock(Item item, int amount)
			{
				return true;
			}
		}
		public class InternalSellInfo : IShopSellInfo
		{
			private PlayerShopkeeper playerShopkeeper;

			public Type[] Types
			{
				get
				{
					return playerShopkeeper.Strongbox.ItemSettings.Keys.ToArray();
				}
			}
			public InternalSellInfo(PlayerShopkeeper shopkeeper)
			{
				playerShopkeeper = shopkeeper;
			}

			public int GetBuyPriceFor(Item item)
			{
				ItemShopkeepInfo itemInfo;
				playerShopkeeper.Strongbox.ItemSettings.TryGetValue(item.GetType(), out itemInfo);
				if (itemInfo == null)
					return 0;

				return itemInfo.BuyPrice;
			}

			public string GetNameFor(Item item)
			{
				if (item.Name != null)
					return item.Name;
				else
					return item.LabelNumber.ToString();
			}

			public int GetSellPriceFor(Item item)
			{
				ItemShopkeepInfo itemInfo;
				playerShopkeeper.Strongbox.ItemSettings.TryGetValue(item.GetType(), out itemInfo);
				if (itemInfo == null)
					return 0;

				return itemInfo.SellPrice;
			}

			public bool IsResellable(Item item)
			{
				return false;
			}

			public bool IsSellable(Item item)
			{
				ItemShopkeepInfo itemInfo;
				playerShopkeeper.Strongbox.ItemSettings.TryGetValue(item.GetType(), out itemInfo);
				if (itemInfo == null)
					return false;

				int strongBoxAmount = 0;
				Item[] strongBoxItems = playerShopkeeper.Strongbox.FindItemsByType(item.GetType());
				foreach (Item strongBoxItem in strongBoxItems)
					strongBoxAmount += strongBoxItem.Amount;

				if (itemInfo.SellLimit <= strongBoxAmount)
					return false;

				return true;
			}
		}
	}

	public class ItemShopkeepInfo
	{
		private Item item;
		private int sellPrice, buyPrice, sellLimit;

		public Item Item { get { return item; } set { item = value; } }

		public int BuyPrice { get { return buyPrice; } set { buyPrice = value; } }

		public int SellPrice { get { return sellPrice; } set { sellPrice = value; } }
		public int SellLimit { get { return sellLimit; } set { sellLimit = value; } }
	}
}
