using System;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Network;

namespace Server.Mobiles
{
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
			set {  }
		}

		public ShopBuyInfo(Item entity, int price, int amount, int itemID, int hue ) : this( null, entity, price, amount, itemID, hue, null )
		{
		}

		public ShopBuyInfo( string name, Item entity, int price, int amount, int itemID, int hue ) : this( name, entity, price, amount, itemID, hue, null )
		{
		}

		public ShopBuyInfo(Item entity, int price, int amount, int itemID, int hue, object[] args ) : this( null, entity, price, amount, itemID, hue, args )
		{
		}

		public ShopBuyInfo( string name, Item entity, int price, int amount, int itemID, int hue, object[] args ) : base(name, entity.GetType(), price, amount, itemID, hue, args)
		{
			item = entity;
		}
		//public override IEntity GetEntity()
		//{
		//	return item;
		//}

		//Attempt to restock with item, (return true if restock sucessful)
		public new bool Restock( Item item, int amount )
		{
			return true;
		}

		public new void OnRestock()
		{

		}
	}
}
