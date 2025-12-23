namespace Jwt.Models
{
    public class ApiUserList
    {
        public static List<ApiUser> users = new List<ApiUser> {
        new ApiUser{Id = 1, Username = "John", Password = "Doe", Role = "Admin"},
        new ApiUser{Id = 2, Username = "Emrecan", Password = "Yılmaz", Role="User" } };
    }
}
