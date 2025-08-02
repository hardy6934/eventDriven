namespace UserService.Models.RequestModels
{
    public class UserRequestModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string? FullName { get; set; }
        public string? Age { get; set; }
        public int AccountId { get; set; }
    }
}
