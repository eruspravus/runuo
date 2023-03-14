using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Server;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
	[Flipable( 0x1E5E, 0x1E5F )]
	public class BountyBoard : BaseBulletinBoard
	{
		[Constructable]
		public BountyBoard() : base( 0x1E5E )
		{
			this.BoardName = "bounty board";
		}

		public BountyBoard( Serial serial ) : base( serial )
		{
		}
		public override void OnSingleClick(Mobile from)
		{
			LabelTo(from,
				string.Format("a bounty board with {0} posted bount{1}", PlayerBounty.AllBounties.Count, PlayerBounty.AllBounties.Count == 1 ? "y" : "ies"));
		}

		public override void GetProperties(ObjectPropertyList list)
		{
			list.Add("Bounty Board");
			list.Add("{0} posted bount{1}", PlayerBounty.AllBounties.Count, PlayerBounty.AllBounties.Count == 1 ? "y" : "ies");
		}	

		public override void OnDoubleClick(Mobile from)
		{
			if (CheckRange(from))
			{
				Cleanup();

				var state = from.NetState;

				state.Send(new BBDisplayBoard(this));
				if (state.ContainerGridLines)
					state.Send(new ContainerContent6017(from, this));
				else
					state.Send(new ContainerContent(from, this));

				//state.Send(new BBDisplayBoard(this));
				//if (state.ContainerGridLines)
				//	state.Send(new BountyPackets.BBContent6017(from, this));
				//else
				//	state.Send(new BountyPackets.BBContent(from, this));
			}
			else
			{
				from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
			}
		}

		public override void Cleanup()
		{
			this.Items.Clear();
			this.Items.AddRange(PlayerBounty.AllBounties);
			foreach (var bounty in this.Items)
			{
				bounty.Map = this.Map;
				bounty.Parent = this;
			}

			//base.Cleanup();
		}
		public override void OnItemAdded(Item item)
		{
			if (!(item is PlayerBounty))
			{
				var bm = item as BulletinMessage;
				if (bm != null && bm.Poster != null)
					bm.Poster.SendMessage("This board is for bounty messages only.");
				item.Delete();
			}
		}
		public override void OnItemRemoved(Item item)
		{
			//base.OnItemRemoved(item);
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( (int) 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
		}
	}
}
