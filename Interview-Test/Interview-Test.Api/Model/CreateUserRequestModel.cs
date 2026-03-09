namespace Interview_Test.Model
{
    public class CreateUserRequest
    {
        public string UserId { get; set; }
        public string Username { get; set; }

        public UserProfileRequest UserProfile { get; set; }

        public List<UserRoleRequest> UserRoleMappings { get; set; }
    }

    public class UserProfileRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
    }

    public class UserRoleRequest
    {
        public int RoleId { get; set; }
    }
}
