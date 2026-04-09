using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class SMSMessage
    {
        public string PhoneNumber { get; set; }
        public string Body { get; set; }
    }
}
