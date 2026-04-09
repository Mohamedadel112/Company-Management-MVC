using DAL.Entities;
using Twilio.Rest.Api.V2010.Account;

namespace Presentation_Layer.Setting
{
    public interface ISMS
    {
        public MessageResource SendSms(SMSMessage sms);
    }
}
