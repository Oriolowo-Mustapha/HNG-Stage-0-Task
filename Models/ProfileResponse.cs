namespace HNG_Stage_Zero_Task.Models
{
	public class ProfileResponse
	{
		public string status { get; set; } = "success";
		public User user { get; set; }
		public string timestamp { get; set; }
		public string fact { get; set; }
	}
}
