namespace securityExampleUser_api.Auth.Service
{
    public interface IRolePermissionResolver
    {
        IReadOnlyCollection<string> GetPermissions(string role);
    }
}
