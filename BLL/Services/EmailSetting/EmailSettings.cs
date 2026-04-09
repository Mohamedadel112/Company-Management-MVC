using DAL.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.EmailSetting
{
    public class EmailSettings : IEmailSetting
    {
        public void SendEmail(Email email)
        {
            var client = new SmtpClient("smtp.gmail.com",587);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential("programertest257@gmail.com", "ctlwexbyawejthnb");
            client.Send("programertest257@gmail.com",email.To,email.Subject,email.Body);
        }
    }
}
