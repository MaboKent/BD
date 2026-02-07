using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD.Models
{
    public class User
    {
        public int user_id { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string imia { get; set; }
        public string familia { get; set; }

        public string otchestvo { get; set; }

        public string phone { get; set; }

        public string registration_date { get; set; }

        public int role_id { get; set; }  // Вместо UserType
    }
}