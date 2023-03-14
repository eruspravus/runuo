using System;
using Server;
using Server.Mobiles;
using Server.Multis;

namespace Server.Items
{
	public class ContractOfShopkeeper : Item
	{
		//public override int LabelNumber{ get{ return 1041243; } } // a contract of employment
		public override string DefaultName { get { return "a contract of Shopkeeper-employment"; } }

		[Constructable]
		public ContractOfShopkeeper() : base( 0x14F0 )
		{
			Weight = 1.0;
			Name = "a contract of Shopkeeper-employment";
			//LootType = LootType.Blessed;
		}

		public ContractOfShopkeeper( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( (int)0 ); //version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( !IsChildOf( from.Backpack ) )
			{
				from.SendLocalizedMessage( 1042001 ); // That must be in your pack for you to use it.
			}
			else
			{
				BaseHouse house = BaseHouse.FindHouseAt( from );

				if ( house == null )
				{
					from.SendLocalizedMessage( 503240 ); // Vendors can only be placed in houses.	
				}
				else if (from.AccessLevel >= AccessLevel.GameMaster)
				{
					from.SendLocalizedMessage(503248); // Your godly powers allow you to place this vendor whereever you wish.

					this.PlaceVendor(from, house);
					this.Delete();
				}
				else if ( !BaseHouse.NewVendorSystem && !house.IsFriend( from ) )
				{
					from.SendLocalizedMessage( 503242 ); // You must ask the owner of this building to name you a friend of the household in order to place a vendor here.
				}
				else if ( BaseHouse.NewVendorSystem && !house.IsOwner( from ) )
				{
					from.SendLocalizedMessage( 1062423 ); // Only the house owner can directly place vendors.  Please ask the house owner to offer you a vendor contract so that you may place a vendor in this house.
				}
				else if ( !house.Public || !house.CanPlaceNewVendor() ) 
				{
					from.SendLocalizedMessage( 503241 ); // You cannot place this vendor or barkeep.  Make sure the house is public and has sufficient storage available.
				}
				else
				{
					bool vendor, contract;
					BaseHouse.IsThereVendor( from.Location, from.Map, out vendor, out contract );

					if ( vendor )
					{
						from.SendLocalizedMessage( 1062677 ); // You cannot place a vendor or barkeep at this location.
					}
					else if ( contract )
					{
						from.SendLocalizedMessage( 1062678 ); // You cannot place a vendor or barkeep on top of a rental contract!
					}
					else
					{
						this.PlaceVendor(from, house);
						this.Delete();
					}
				}
			}
		}

		private void PlaceVendor(Mobile from, BaseHouse house)
		{
			ShopkeepPack strongbox = new ShopkeepPack(from);
			strongbox.Movable = false;
			//strongbox.IsLockedDown = false;
			//strongbox.IsSecure = false;
			//house.Secures.Add(new SecureInfo(strongbox, SecureLevel.CoOwners));


			//Spawner shopkeepSpawner = new Spawner(1, TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(10), 0, 5, "PlayerShopkeeper");
			//shopkeepSpawner.WalkingRange = 5;
			ShopkeepChest shopkeepChest = new ShopkeepChest(strongbox);
			shopkeepChest.Movable = false;
			shopkeepChest.MoveToWorld(from.Location, from.Map);


			//Mobile shopkeeper = new PlayerShopkeeper(); // (strongbox);
			//shopkeeper.WalkRegion = house.Region;
			//shopkeeper.Direction = from.Direction & Direction.Mask;
			//shopkeeper.MoveToWorld(from.Location, from.Map);
			//house.AddCoOwner(from, shopkeeper);
			//shopkeeper.SayTo(from, 503246); // Ah! it feels good to be working again.
		}
	}
}
