using HelloApi.Models;

namespace HelloApi.Data
{
    public static class FakeUserRepo
    {
        public static List<User> Users = new()
        {
            // user: admin, password: MD5("admin") = 123
            new User { IdUser = 1, UserName = "admin", Password = "123" }
        };
    }
}
