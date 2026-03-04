namespace ServerData;

public class ItemType : IEntityType
{
    public int Id { get; set; }
	public int IndexRef { get; set; }


	public string Name { get; set; }
}