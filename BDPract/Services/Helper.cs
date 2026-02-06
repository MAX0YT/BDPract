using BDPract.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDPract.Services
{
    public class Helper
    {
        private static JawPractContext _db;
        public static JawPractContext GetContext()
        {
            if (_db == null)
            {
                _db = new JawPractContext();
            }
            return _db;
        }
    }
}
