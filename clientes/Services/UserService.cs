using clientes.Models;
using clientes.Repository;
using Microsoft.EntityFrameworkCore;

namespace clientes.Services
{
    public class UserService
    {
        private readonly Data _data;
     
        public UserService(Data data) {
            this._data = data;
        }

        public List<User> getAllUsers()
        {
            return this._data.Users.ToList();
        }

    }
}
