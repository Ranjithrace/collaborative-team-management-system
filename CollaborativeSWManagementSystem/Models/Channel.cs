namespace CollaborativeSWManagementSystem.Models
{
    public class Channel
    {
        public int Id { get; set; }

        public int WorkspaceId { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}