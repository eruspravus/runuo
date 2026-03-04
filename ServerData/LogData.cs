namespace ServerData
{
	public class LogData
	{
        public int Id { get; set; }
		public int From { get; set; }
		public int? To { get; set; }
		public DateTime At { get; set; } = DateTime.Now;
		public int LogType { get; set; }
	}
}