using SCT.Alianza.Models;

namespace SCT.Alianza.Contracts
{
    public interface IJWTManagerRepository
    {
        Token Authenticate(User users);
    }
}
