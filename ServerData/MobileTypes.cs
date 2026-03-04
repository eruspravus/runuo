namespace ServerData;

public class MobileType : IEntityType
{
    public int Id { get; set; }
	public int IndexRef { get; set; }

	public string Name { get; set; }
}