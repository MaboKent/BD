using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace BD.Models
{
    public class Session
    {
        public int session_id { get; set; }
        public int movie_id { get; set; }
        public int hall_id { get; set; }
        public DateTime date { get; set; }
        public TimeSpan start_time { get; set; }
        public TimeSpan end_time { get; set; }
        public decimal base_price { get; set; }
        public string status { get; set; }
        public string movie_title { get; set; }
    }
}