using PasswordManager.Domain.Entities;

namespace PasswordManager.Services
{
    public interface IUserService : IService<User>
    {
        User FindByLoginName(string loginName);
    }
}