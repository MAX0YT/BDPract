using BDPract.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDPract.Services
{
    public class AuthoService
    {
        private JawPractContext _db;
        public AuthoService()
        {
            _db = Helper.GetContext();
        }
        public bool TryAutho(string login, string password, out User? user)
        {
            user = _db.Users.Include(s => s.Role).FirstOrDefault(s => s.Login == login && s.Password == password);
            return user != null;
        }
    }
}
