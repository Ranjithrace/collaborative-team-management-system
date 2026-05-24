namespace CollaborativeSWManagementSystem.Models
{
    public class MessageActionResult
    {
        public bool Success { get; set; }

        public int? ChannelId { get; set; }

        public string Message { get; set; } = string.Empty;

        public static MessageActionResult Ok(int channelId, string message)
        {
            return new MessageActionResult
            {
                Success = true,
                ChannelId = channelId,
                Message = message
            };
        }

        public static MessageActionResult Fail(int? channelId, string message)
        {
            return new MessageActionResult
            {
                Success = false,
                ChannelId = channelId,
                Message = message
            };
        }
    }
}