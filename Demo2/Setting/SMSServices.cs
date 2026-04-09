using DAL.Entities;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Rest.Lookups.V1;
using Twilio.Rest.Messaging.V1;
using Twilio.TwiML.Messaging;

namespace Presentation_Layer.Setting
{
    public class SMSServices(IOptions<TwiloSetting> options) : ISMS
    {
        public MessageResource SendSms(SMSMessage sms)
        {


            if (string.IsNullOrEmpty(options.Value.AccountsId) || string.IsNullOrEmpty(options.Value.AuthToken) || string.IsNullOrEmpty(options.Value.TwilioPhonNumber))
            {
                throw new Exception("Twilio Configuration Missing. Please Check appsettings.json");
            }

            TwilioClient.Init(options.Value.AccountsId, options.Value.AuthToken);
            var result = MessageResource.Create(
                body: sms.Body,
                from: new Twilio.Types.PhoneNumber(options.Value.TwilioPhonNumber),
                to: sms.PhoneNumber);
            return result;

        }
    }
}
