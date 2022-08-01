using Server.Items;
using Server.Multis;
using Server.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Mobiles
{
	public class ShopkeepChest : Item
	{
		private ShopkeepStrongbox strongbox;
		public ShopkeepStrongbox Strongbox { get { return strongbox; } set { strongbox = value; } }

		public ShopkeepChest(ShopkeepStrongbox shopkeepStrongbox) : base(0x9AB)
		{
			strongbox = shopkeepStrongbox;
		}

		public ShopkeepChest(Serial serial) : base(serial)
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
		public override bool IsAccessibleTo(Mobile m)
		{
			if (strongbox.Owner == null || strongbox.Owner.Deleted || m.AccessLevel >= AccessLevel.GameMaster)
				return true;

			return m == strongbox.Owner && base.IsAccessibleTo(m); //&& m_House.IsCoOwner(m)
		}
		public override void OnDoubleClick(Mobile from)
		{
			if (from == strongbox.Owner)
				strongbox.DisplayTo(from);
		}
	}

	public class PlayerShopkeeper : BaseVendor, ISpawnable
	{
		private ShopkeepStrongbox strongbox;
		public ShopkeepStrongbox Strongbox { get { return strongbox; } set { strongbox = value; } }


		private List<SBInfo> sbInfos = new List<SBInfo>();
		protected override List<SBInfo> SBInfos { get { return sbInfos; } }

		public PlayerShopkeeper(Mobile creator, ShopkeepStrongbox shopkeepStrongbox) : base("the Shopkeeper")
		{
			strongbox = shopkeepStrongbox;

			Container oldBuyPack = this.BuyPack;
			RemoveItem(oldBuyPack);
			oldBuyPack.Delete();

			strongbox.Layer = Layer.ShopBuy;
			strongbox.Movable = false;
			strongbox.Visible = true;
			AddItem(strongbox);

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
		}

		public override void VendorBuy(Mobile from)
		{
			if (!IsActiveSeller)
				return;

			if (!from.CheckAlive())
				return;

			if (!CheckVendorAccess(from))
			{
				Say(501522); // I shall not treat with scum like thee!
				return;
			}

			Container cont = this.Strongbox;
			List<Item> vendorItems = cont.Items;

			List<ObjectPropertyList> opls = null;
			List<BuyItemState> list = new List<BuyItemState>(vendorItems.Count);

			for (int i = 0; i < vendorItems.Count; ++i)
			{
				Item item = vendorItems[i];
				Type itemType = item.GetType();
				ItemShopkeepInfo itemShopkeepInfo;
				this.Strongbox.ItemSettings.TryGetValue(itemType, out itemShopkeepInfo);

				if (itemShopkeepInfo != null && list.Count < 250)
				{
					list.Add(new BuyItemState(itemShopkeepInfo.Name, cont.Serial, item.Serial, itemShopkeepInfo.BuyPrice, item.Amount, item.ItemID, item.Hue));

					if (opls == null)
					{
						opls = new List<ObjectPropertyList>();
					}

					opls.Add(item.PropertyList);
				}
			}
			//foreach (var keyPair in Strongbox.ItemSettings)
			//{
			//	ItemShopkeepInfo itemShopkeepInfo = keyPair.Value;
			//	Item buyItem = itemShopkeepInfo.Item;

			//	if (buyItem.Amount <= 0 || itemShopkeepInfo.BuyPrice <= 0)
			//		continue;

			//	//buyItem.Name
			//	list.Add(new BuyItemState("Test", Strongbox.Serial, buyItem.Serial, itemShopkeepInfo.BuyPrice, buyItem.Amount, buyItem.ItemID, buyItem.Hue));

			//	if (opls == null)
			//		opls = new List<ObjectPropertyList>();

			//	opls.Add(buyItem.PropertyList);
			//}



			if (list.Count > 0)
			{
				list.Sort(new BuyItemStateComparer());

				//SendPacksTo(from);
				from.Send(new EquipUpdate(this.BuyPack));

				NetState ns = from.NetState;

				if (ns == null)
					return;

				if (ns.ContainerGridLines)
					from.Send(new VendorBuyContent6017(list));
				else
					from.Send(new VendorBuyContent(list));

				from.Send(new VendorBuyList(this, list, this.Strongbox));
				from.Send(new DisplayBuyListHS(this));

				from.Send(new MobileStatusExtended(from));//make sure their gold amount is sent

				if (opls != null)
				{
					for (int i = 0; i < opls.Count; ++i)
					{
						from.Send(opls[i]);
					}
				}

				SayTo(from, 500186); // Greetings.  Have a look around.
			}
			else
				SayTo(from, "I have nothing to sell");


		}
		public override bool OnBuyItems(Mobile buyer, List<BuyItemResponse> list)
		{
			if (!IsActiveSeller)
				return false;

			if (!buyer.CheckAlive())
				return false;

			if (!CheckVendorAccess(buyer))
			{
				Say(501522); // I shall not treat with scum like thee!
				return false;
			}

			//return base.OnBuyItems(buyer, list);
			return true;
		}
		protected override void OnPurchase(int totalCost)
		{
			//base.OnPurchase(totalCost);
		}

		public override void VendorSell(Mobile from)
		{
		}

		public override void OnDoubleClick(Mobile from)
		{
			if (from == strongbox.Owner)
			{
				strongbox.DisplayTo(from);
			}
			else
				base.OnDoubleClick(from);
		}
	}

	//public class SBPlayerShopkeeper : SBInfo
	//{
	//	private PlayerShopkeeper shopkeeper;

	//	public SBPlayerShopkeeper(PlayerShopkeeper playerShopkeeper)
	//	{
	//		shopkeeper = playerShopkeeper;
	//	}

	//	public override IShopSellInfo SellInfo { get { return new InternalSellInfo(shopkeeper); } }
	//	public override List<IBuyItemInfo> BuyInfo
	//	{
	//		get { return new InternalBuyInfo(shopkeeper); }
	//	}
	//	public class InternalBuyInfo : List<IBuyItemInfo>
	//	{
	//		private PlayerShopkeeper playerShopkeeper;
	//		new public IBuyItemInfo this[int index]
	//		{
	//			get
	//			{
	//				if (playerShopkeeper == null)
	//					return null;
	//				if (playerShopkeeper.Strongbox == null)
	//					return null;
	//				if (index > playerShopkeeper.Strongbox.ItemSettings.Count)
	//					return null;

	//				var infoArray = playerShopkeeper.Strongbox.ItemSettings.Values.Where(ii => ii.BuyPrice > 0 && ii.Item.Amount > 0).ToArray();
	//				return new VendorBuyItemInfo(infoArray[index].Item, infoArray[index].BuyPrice);
	//			}
	//		}
	//		public InternalBuyInfo(PlayerShopkeeper shopkeeper)
	//		{
	//			playerShopkeeper = shopkeeper;
	//		}

	//		new public int Count { get { return playerShopkeeper.Strongbox.ItemSettings.Count; } }
	//	}
	//	public class VendorBuyItemInfo : IBuyItemInfo
	//	{
	//		private Item item;
	//		private int price;

	//		public int ControlSlots { get { return 0; } }

	//		public int PriceScalar { get { return price; } set { } }

	//		public int Price
	//		{
	//			get { return price; }
	//		}

	//		public string Name
	//		{
	//			get { return item.Name; }
	//		}

	//		public int Hue
	//		{
	//			get { return item.Hue; }
	//		}

	//		public int ItemID
	//		{
	//			get { return item.ItemID; }
	//		}

	//		public int Amount { get { return item.Amount; } set { item.Amount = value; } }

	//		public int MaxAmount { get { return item.Amount; } set { item.Amount = value; } }

	//		public VendorBuyItemInfo(Item itemForSale, int priceToBuy)
	//		{
	//			price = priceToBuy;
	//			item = itemForSale;
	//		}

	//		public IEntity GetEntity()
	//		{
	//			if (item.Stackable)
	//			{
	//				if (item.Amount > 1)
	//				{
	//					return (Item)Activator.CreateInstance(item.GetType());
	//				}
	//			}

	//			return item;
	//		}

	//		public void OnRestock()
	//		{
	//		}

	//		public bool Restock(Item item, int amount)
	//		{
	//			return true;
	//		}

	//		public IEntity GetDisplayEntity()
	//		{
	//			return item;
	//		}
	//	}
	//	public class InternalSellInfo : IShopSellInfo
	//	{
	//		private PlayerShopkeeper playerShopkeeper;

	//		public Type[] Types
	//		{
	//			get
	//			{
	//				return playerShopkeeper.Strongbox.ItemSettings.Keys.ToArray();
	//			}
	//		}
	//		public InternalSellInfo(PlayerShopkeeper shopkeeper)
	//		{
	//			playerShopkeeper = shopkeeper;
	//		}

	//		public int GetBuyPriceFor(Item item)
	//		{
	//			ItemShopkeepInfo itemInfo;
	//			playerShopkeeper.Strongbox.ItemSettings.TryGetValue(item.GetType(), out itemInfo);
	//			if (itemInfo == null)
	//				return 0;

	//			return itemInfo.BuyPrice;
	//		}

	//		public string GetNameFor(Item item)
	//		{
	//			if (item.Name != null)
	//				return item.Name;
	//			else
	//				return item.LabelNumber.ToString();
	//		}

	//		public int GetSellPriceFor(Item item)
	//		{
	//			ItemShopkeepInfo itemInfo;
	//			playerShopkeeper.Strongbox.ItemSettings.TryGetValue(item.GetType(), out itemInfo);
	//			if (itemInfo == null)
	//				return 0;

	//			return itemInfo.SellPrice;
	//		}

	//		public bool IsResellable(Item item)
	//		{
	//			return true;
	//		}

	//		public bool IsSellable(Item item)
	//		{
	//			//ItemShopkeepInfo itemInfo;
	//			//playerShopkeeper.Strongbox.ItemSettings.TryGetValue(item.GetType(), out itemInfo);
	//			//if (itemInfo == null)
	//			//	return false;

	//			//int strongBoxAmount = 0;
	//			//Item[] strongBoxItems = playerShopkeeper.Strongbox.FindItemsByType(item.GetType());
	//			//foreach (Item strongBoxItem in strongBoxItems)
	//			//	strongBoxAmount += strongBoxItem.Amount;

	//			//if (itemInfo.SellLimit <= strongBoxAmount)
	//			//	return false;

	//			return true;
	//		}
	//	}
	//}

	public class ItemShopkeepInfo
	{
		private Item item;
		private int sellPrice = 100, buyPrice = 100, sellLimit = 1000;

		public Item Item { get { return item; } set { item = value; } }

		public int BuyPrice { get { return buyPrice; } set { buyPrice = value; } }

		public int SellPrice { get { return sellPrice; } set { sellPrice = value; } }
		public int SellLimit { get { return sellLimit; } set { sellLimit = value; } }

		public string Name
		{
			get
			{
				if (item == null)
					return "Error";

				if (item.Name != null)
					return item.Name;
				else
					return item.LabelNumber.ToString();
			}
		}
	}
}
