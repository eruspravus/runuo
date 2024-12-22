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

		[Constructable]
		public PlayerShopkeeper() : base("the Shopkeeper")
		{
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
			if (cont == null)
				return;
			List<Item> vendorItems = cont.Items;

			//List<ObjectPropertyList> opls = null;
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

					//Not sending the itemProps remove the count in front of name in shop-list.
					//if (opls == null)
					//{
					//	opls = new List<ObjectPropertyList>();
					//}

					//opls.Add(items[0].PropertyList);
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

				//Not sending the itemProps remove the count in front of name in shop-list.
				//if (opls != null)
				//{
				//	for (int i = 0; i < opls.Count; ++i)
				//	{
				//		from.Send(opls[i]);
				//	}
				//}

				SayTo(from, 500186); // Greetings.  Have a look around.
			}
			else
				SayTo(from, "I have nothing to sell");
		}

		internal void SetBuyPack(ShopkeepPack shopkeepPack)
		{
			Container oldBuyPack = this.BuyPack;
			RemoveItem(oldBuyPack);
			oldBuyPack.Delete();

			shopkeepPack.Layer = Layer.ShopBuy;
			shopkeepPack.Visible = true;
			AddItem(shopkeepPack);
			pack = shopkeepPack;
			shopkeepPack.Movable = false;
		}

		public virtual bool CheckNonlocalDrop(Mobile from, Item item, Item target)
		{
			if (item is ShopkeepPack shopkeepPack && shopkeepPack.Owner == from)
				return true; 

			return base.CheckNonlocalDrop(from, item, target);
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

			int totalCost = 0;
			bool fromBank = false;
			bool fullPurchase = true;
			List<BuyItemResponse> validBuy = new List<BuyItemResponse>(list.Count);
			Container cont;
			bool bought = false;

			foreach (BuyItemResponse buy in list)
			{
				Serial ser = buy.Serial;
				int amount = buy.Amount;

				if (ser.IsItem)
				{
					Item item = World.FindItem(ser);

					if (item == null)
						continue;

					if (amount > item.Amount)
						amount = item.Amount;

					ItemShopkeepInfo itemShopkeepInfo;
					if (this.ShopkeepPack.ItemSettings.TryGetValue(item.GetType(), out itemShopkeepInfo))
					{
						totalCost += itemShopkeepInfo.SellPrice * amount;
						validBuy.Add(buy);
					}
				}
			}

			if (fullPurchase && validBuy.Count == 0)
				SayTo(buyer, 500190); // Thou hast bought nothing!
			else if (validBuy.Count == 0)
				SayTo(buyer, 500187); // Your order cannot be fulfilled, please try again.

			if (validBuy.Count == 0)
				return false;

			bought = (buyer.AccessLevel >= AccessLevel.GameMaster);

			cont = buyer.Backpack;
			if (!bought && cont != null)
			{
				if (cont.ConsumeTotal(typeof(Gold), totalCost))
					bought = true;
				else if (totalCost < 2000)
					SayTo(buyer, 500192); // Begging thy pardon, but thou canst not afford that.
			}

			if (!bought && totalCost >= 2000)
			{
				cont = buyer.FindBankNoCreate();
				if (cont != null && cont.ConsumeTotal(typeof(Gold), totalCost))
				{
					bought = true;
					fromBank = true;
				}
				else
				{
					SayTo(buyer, 500191); //Begging thy pardon, but thy bank account lacks these funds.
				}
			}

			if (!bought)
				return false;
			else
				buyer.PlaySound(0x32);

			pack.Gold += totalCost;
			cont = buyer.Backpack;
			if (cont == null)
				cont = buyer.BankBox;

			foreach (BuyItemResponse buy in validBuy)
			{
				Serial ser = buy.Serial;
				int amount = buy.Amount;

				if (amount < 1)
					continue;

				if (ser.IsItem)
				{
					Item item = World.FindItem(ser);

					if (item == null)
						continue;

					Item buyItem;
					if (amount >= item.Amount)
					{
						buyItem = item;
					}
					else
					{
						buyItem = Mobile.LiftItemDupe(item, item.Amount - amount);

						if (buyItem == null)
							buyItem = item;
					}

					if (cont == null || !cont.TryDropItem(buyer, buyItem, false))
						buyItem.MoveToWorld(buyer.Location, buyer.Map);
				}
			}

			if (fullPurchase)
			{
				if (fromBank)
					SayTo(buyer, 1151638, totalCost.ToString());//The total of your purchase is ~1_val~ gold, which has been drawn from your bank account.  My thanks for the patronage.
				else
					SayTo(buyer, 1151639, totalCost.ToString());//The total of your purchase is ~1_val~ gold.  My thanks for the patronage.
			}
			else
			{
				if (fromBank)
					SayTo(buyer, true, "The total of thy purchase is {0} gold, which has been withdrawn from your bank account.  My thanks for the patronage.  Unfortunately, I could not sell you all the goods you requested.", totalCost);
				else
					SayTo(buyer, true, "The total of thy purchase is {0} gold.  My thanks for the patronage.  Unfortunately, I could not sell you all the goods you requested.", totalCost);
			}

			return true;
		}

		public override void VendorSell(Mobile from)
		{
			if (!IsActiveBuyer)
				return;

			if (!from.CheckAlive())
				return;

			if (pack.ItemSettings.Count == 0)
				return;

			if (!CheckVendorAccess(from))
			{
				Say(501522); // I shall not treat with scum like thee!
				return;
			}

			if (pack.Gold <= 0)
			{
				Say("I have no gold to trade with.");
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

					int count = pack.GetCountOfItemType(itemType);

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
			if (!IsActiveBuyer)
				return false;

			if (!seller.CheckAlive())
				return false;

			if (!CheckVendorAccess(seller))
			{
				Say(501522); // I shall not treat with scum like thee!
				return false;
			}

			if (pack.Gold <= 0)
			{
				Say("I have no gold to trade with.");
				return false;
			}

			bool allSold = true;
			int giveGold = 0;
			int sold = 0;

			foreach (SellItemResponse resp in list)
			{
				if (resp.Item.RootParent != seller || resp.Amount <= 0 || !resp.Item.Movable || (resp.Item is Container && ((Container)resp.Item).Items.Count != 0))
					continue;

				if (giveGold >= pack.Gold)
					continue;

				ItemShopkeepInfo shopkeepInfo;
				Type itemType = resp.Item.GetType();
				if (pack.ItemSettings.TryGetValue(itemType, out shopkeepInfo))
				{
					int vendorCount = pack.GetCountOfItemType(itemType);
					if (shopkeepInfo.SellPrice > 0 && vendorCount < shopkeepInfo.SellLimit)
					{
						int amount = resp.Amount;

						if (amount > resp.Item.Amount)
							amount = resp.Item.Amount;
						if (amount + vendorCount > shopkeepInfo.SellLimit)
							amount = shopkeepInfo.SellLimit - vendorCount;

						int goldCost = amount * shopkeepInfo.SellPrice;
						if (giveGold + goldCost > pack.Gold)
						{
							amount = (pack.Gold - giveGold) / shopkeepInfo.SellPrice;
							goldCost = amount * shopkeepInfo.SellPrice;
							allSold = false;
						}

						if (amount < resp.Item.Amount)
						{
							Item item = Mobile.LiftItemDupe(resp.Item, resp.Item.Amount - amount);

							if (item != null)
							{
								item.SetLastMoved();
								pack.TryDropItem(seller, item, false);
							}
							else
							{
								resp.Item.SetLastMoved();
								pack.TryDropItem(seller, resp.Item, false);
							}
						}
						else
						{
							resp.Item.SetLastMoved();
							pack.TryDropItem(seller, resp.Item, false);
						}

						giveGold += amount * shopkeepInfo.SellPrice;
						sold++;
					}
				}
			}

			if (sold > MaxSell)
			{
				SayTo(seller, true, "You may only sell {0} items at a time!", MaxSell);
				return false;
			}
			else if (sold == 0)
			{
				return true;
			}

			if (!allSold)
			{
				SayTo(seller, true, "Sorry, I can not afford to complete your request.");
			}

			if (giveGold > 0)
			{
				pack.Gold -= giveGold;
				while (giveGold > 60000)
				{
					seller.AddToBackpack(new Gold(60000));
					giveGold -= 60000;
				}

				seller.AddToBackpack(new Gold(giveGold));

				seller.PlaySound(0x0037);//Gold dropping sound
			}

			return true;
		}
		public override void OnDoubleClick(Mobile from)
		{
			if (from == pack?.Owner)
			{
				pack.DisplayTo(from);
			}
			else
				base.OnDoubleClick(from);
		}
		public override bool OnDragDrop(Mobile from, Item item)
		{
			if (from != pack.Owner)
			{
				SayTo(from, 503209); // I can only take item from the shop owner.
				return false;
			}

			if (item is Gold)
			{
				if (pack.Gold < 999999999)
				{
					SayTo(from, 503210); // I'll take that to fund my services.

					pack.Gold += item.Amount;
					item.Delete();

					return true;
				}
				else
				{
					from.SendLocalizedMessage(1062493); // Your vendor has sufficient funds for operation and cannot accept this gold.

					return false;
				}
			}
			else
			{
				if (pack != null && pack.TryDropItem(from, item, false))
				{
					return true;
				}
				else
				{
					SayTo(from, 503211); // I can't carry any more.
					return false;
				}
			}
		}
		public override bool IsSnoop(Mobile from)
		{
			return false;
		}

		public override void OnSpeech(SpeechEventArgs e)
		{
			Mobile from = e.Mobile;

			if (e.Handled || !from.Alive || from.GetDistanceToSqrt(this) > 3)
				return;

			if (e.HasKeyword(0x3F) || (e.HasKeyword(0x174) && WasNamed(e.Speech))) // vendor status, *status
			{
				if (from == pack.Owner)
				{
					SayTo(from, "Gold: " + pack.Gold);

					e.Handled = true;
				}
				else
				{
					SayTo(from, 503226); // What do you care? You don't run this shop.	
				}
			}
		}
		public override bool OnBeforeDeath()
		{
			return base.OnBeforeDeath();


		}
		public bool WasNamed(string speech)
		{
			return this.Name != null && Insensitive.StartsWith(speech, this.Name);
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

				if (!string.IsNullOrEmpty(item.Name))
					return item.Name;
				else if (!string.IsNullOrEmpty(item.DefaultName))
					return item.DefaultName;
				else
					return item.LabelNumber.ToString();
			}
		}
	}
}
