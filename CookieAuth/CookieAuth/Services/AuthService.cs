namespace CookieAuth.Services
{
    public class AuthService
    {
        // В реальном проекте — инжектите DbContext
        public Task<AuthResult> ValidateUser(string username, string password)
        {
            // Заглушка — замените на реальную проверку из БД
            if (username == "admin" && password == "password123")
            {
                return Task.FromResult(new AuthResult
                {
                    Success = true,
                    UserId = 1,
                    Role = "Admin"
                });
            }

            if (username == "user" && password == "password123")
            {
                return Task.FromResult(new AuthResult
                {
                    Success = true,
                    UserId = 2,
                    Role = "User"
                });
            }

            return Task.FromResult(new AuthResult { Success = false });
        }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
