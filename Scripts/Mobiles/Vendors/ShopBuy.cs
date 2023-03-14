using System;
using System.Collections.Generic;
using System.Linq;
using Server;
using Server.Items;
using Server.Network;

namespace Server.Mobiles
{
	public class ShopSellInfo : IShopSellInfo
	{
		private Type[] types;
		private Dictionary<Type, SellSetting> sellSettings = new Dictionary<Type, SellSetting>();

		public Type[] Types { get { return sellSettings.Keys.ToArray(); } }

		public int GetBuyPriceFor(Item item)
		{
			throw new NotImplementedException();
		}

		public string GetNameFor(Item item)
		{
			throw new NotImplementedException();
		}

		public int GetSellPriceFor(Item item)
		{
			throw new NotImplementedException();
		}

		public bool IsResellable(Item item)
		{
			throw new NotImplementedException();
		}

		public bool IsSellable(Item item)
		{
			throw new NotImplementedException();
		}

		private class SellSetting
		{
			public bool Purchase { get; set; }
			public int PurchaseIfCountLess { get; set; }
				public int Price { get; set; }
		}
	}
	public class ShopBuyInfo : GenericBuyInfo
	{
		Item item;

		public override int Amount
		{
			get { return item.Amount; }
			set { if (value <= 0) item.Delete(); else item.Amount = value; }
		}
		public override int MaxAmount
		{
			get { return Amount; }
			set { }
		}

		public ShopBuyInfo(Item entity, int price, int amount, int itemID, int hue) : this(null, entity, price, amount, itemID, hue, null)
		{
		}
		public ShopBuyInfo(string name, Item entity, int price, int amount, int itemID, int hue) : this(name, entity, price, amount, itemID, hue, null)
		{
		}
		public ShopBuyInfo(Item entity, int price, int amount, int itemID, int hue, object[] args) : this(null, entity, price, amount, itemID, hue, args)
		{
		}
		public ShopBuyInfo(string name, Item entity, int price, int amount, int itemID, int hue, object[] args) : base(name, entity.GetType(), price, amount, itemID, hue, args)
		{
			item = entity;
		}
		//public override IEntity GetEntity()
		//{
		//	return item;
		//}

		//Attempt to restock with item, (return true if restock sucessful)
		public new bool Restock(Item item, int amount)
		{
			return true;
		}
		public new void OnRestock()
		{

		}
	}
}
