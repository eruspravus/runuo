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

	public class PlayerShopkeeper : BaseVendor, ISpawnable
	{
		private ShopkeepPack pack;
		public ShopkeepPack ShopkeepPack { get { return pack; } set { pack = value; } }


		private List<SBInfo> sbInfos = new List<SBInfo>();
		protected override List<SBInfo> SBInfos { get { return sbInfos; } }

		public PlayerShopkeeper(Mobile creator, ShopkeepPack shopkeepPack) : base("the Shopkeeper")
		{
			pack = shopkeepPack;

			InitStats(100, 100, 25);
			InitBody();
			InitOutfit();

			Container oldBuyPack = this.BuyPack;
			RemoveItem(oldBuyPack);
			oldBuyPack.Delete();

			pack.Layer = Layer.ShopBuy;
			pack.Movable = false;
			pack.Visible = true;
			AddItem(pack);
		}
		public PlayerShopkeeper(Serial serial) : base(serial)
		{
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);

			writer.Write((int)0); // version

			writer.Write(pack);
		}
		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);

			int version = reader.ReadInt();
			switch (version)
			{
				case 0:
					{
						pack = reader.ReadItem() as ShopkeepPack;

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

			Container cont = this.ShopkeepPack;
			List<Item> vendorItems = cont.Items;

			List<ObjectPropertyList> opls = null;
			List<BuyItemState> list = new List<BuyItemState>(vendorItems.Count);

			for (int i = 0; i < vendorItems.Count; ++i)
			{
				Type itemType = vendorItems[i].GetType();
				Item[] items = pack.FindItemsByType(itemType);
				int totalAmount = items.Sum(item => item.Amount);

				ItemShopkeepInfo itemShopkeepInfo;
				this.ShopkeepPack.ItemSettings.TryGetValue(itemType, out itemShopkeepInfo);
				if (itemShopkeepInfo != null && list.Count < 250)
				{
					if (itemShopkeepInfo.KeepOne)
						totalAmount--;
					if (totalAmount <= 0)
						continue;

					list.Add(new BuyItemState(itemShopkeepInfo.Name, cont.Serial, items[0].Serial, itemShopkeepInfo.BuyPrice, totalAmount > 9999 ? 9999 : totalAmount, items[0].ItemID, items[0].Hue));

					if (opls == null)
					{
						opls = new List<ObjectPropertyList>();
					}

					opls.Add(items[0].PropertyList);
				}
			}

			if (list.Count > 0)
			{
				list.Sort(new BuyItemStateComparer());

				NetState ns = from.NetState;
				if (ns == null)
					return;

				from.Send(new EquipUpdate(this.BuyPack));

				if (ns.ContainerGridLines)
					from.Send(new VendorBuyContent6017(list));
				else
					from.Send(new VendorBuyContent(list));

				from.Send(new VendorBuyList(this, list, this.ShopkeepPack));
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

		public override void VendorSell(Mobile from)
		{
			if (!IsActiveBuyer)
				return;

			if (!from.CheckAlive())
				return;

			if (!CheckVendorAccess(from))
			{
				Say(501522); // I shall not treat with scum like thee!
				return;
			}

			Container fromPack = from.Backpack;

			if (fromPack != null)
			{
				List<SellItemState> table = new List<SellItemState>();
				foreach (var keyPair in pack.ItemSettings)
				{
					Type itemType = keyPair.Key;
					ItemShopkeepInfo shopkeepInfo = keyPair.Value;
					if (shopkeepInfo.SellPrice <= 0)
						continue;

					int count = 0;
					Item[] vendorItems = pack.FindItemsByType(itemType);
					count = vendorItems.Sum(i => i.Amount);

					if (shopkeepInfo.SellLimit < count)
						continue;

					Item[] fromItems = fromPack.FindItemsByType(itemType);
					foreach (Item item in fromItems)
					{
						if (item is Container && ((Container)item).Items.Count != 0)
							continue;

						LockableContainer parentcon = item.Parent as LockableContainer;
						if (parentcon != null && parentcon.Locked)
							continue;


						table.Add(new SellItemState(item, shopkeepInfo.SellPrice, shopkeepInfo.Name));
					}
				}

				if (table.Count > 0)
				{
					//SendPacksTo(from);

					from.Send(new VendorSellList(this, table));
				}
				else
				{
					Say(true, "You have nothing I would be interested in.");
				}
			}
		}
		public override bool OnSellItems(Mobile seller, List<SellItemResponse> list)
		{
			return base.OnSellItems(seller, list);
		}


		public override void OnDoubleClick(Mobile from)
		{
			if (from == pack.Owner)
			{
				pack.DisplayTo(from);
			}
			else
				base.OnDoubleClick(from);
		}
	}

	public class ItemShopkeepInfo
	{
		private Item item;
		private int sellPrice = 100, buyPrice = 100, sellLimit = 1000;
		private bool keepOne = false;

		public Item Item { get { return item; } set { item = value; } }

		public int BuyPrice { get { return buyPrice; } set { buyPrice = value; } }

		public int SellPrice { get { return sellPrice; } set { sellPrice = value; } }
		public int SellLimit { get { return sellLimit; } set { sellLimit = value; } }
		public bool KeepOne { get { return keepOne; } set { keepOne = value; } }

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
