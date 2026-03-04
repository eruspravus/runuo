namespace ServerData;

public class Item : Entity
{
    public int Serial { get; set; }
    public int TypeRef { get; set; }
	public byte[] Data { get; set; }
}
