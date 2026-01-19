using clientes.dtos;
using clientes.Models;
using clientes.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Security.Cryptography;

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

        public userCreatedDTO createAnUser(userCreatedDTO user)
        {
            User userWrapper = new User();
            userWrapper.Id = Random.Shared.Next(1, 1000001);
            userWrapper.Name = user.NameUser;
            userWrapper.First_name = user.FirstName;
            userWrapper.Last_name = user.LastName;

            EntityEntry<User> userCreated = this._data.Users.Add(userWrapper);
            int status = this._data.SaveChanges();

            Console.WriteLine($"status {status}");

            User userEntity = userCreated.Entity;

            return new userCreatedDTO(userEntity.Name, userEntity.First_name, userEntity.Last_name);
        }


    }
}
