namespace Server.Mobiles
{
	public class Slaver : Brigand
	{
		[Constructable]
		public Slaver() : base()
		{			
			Title = "the slaver";
		}

		public Slaver( Serial serial ) : base( serial )
		{

		}
	}
}
