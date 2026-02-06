using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDPract.Models
{
    class AppOrder
    {
        public string OrderNum { get; set; }
        public string ManagerFIO { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string ClientFIO { get; set; }
        public string MasterFIO { get; set; }
        public string DateCreated { get; set; }
        public string Prepayment { get; set; }
        public Order Order;
    }
}
