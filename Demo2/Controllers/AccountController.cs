using Azure.Identity;
using BLL.Services.EmailSetting;
using DAL.Entities;
using DAL.Entities.Identity;
using Demo2.Controllers;
using Humanizer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.ObjectModelRemoting;
using Microsoft.VisualBasic;
using Presentation_Layer.Setting;
using Presentation_Layer.View_Models.Identity;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Presentation_Layer.Controllers
{
    public class AccountController(UserManager<ApplicationUser> userManager,ISMS sms,
        SignInManager<ApplicationUser> signInManager , IEmailSetting emailSetting) : Controller
    {
        private readonly  UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager=signInManager;
        private readonly IEmailSetting _emailSetting = emailSetting;
        private readonly ISMS _sms = sms;


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(registerVM);
            }

            var user = new ApplicationUser()
            {
                UserName = registerVM.Email.Split('@')[0],
                Email = registerVM.Email,
                Fname = registerVM.Fname,
                Lname = registerVM.Lname,
                IsAgree = registerVM.IsAgree
            };

            // إنشاء المستخدم بكلمة المرور
            var result = await _userManager.CreateAsync(user, registerVM.Password);

            if (result.Succeeded)
            {
                // تسجيل المستخدم تلقائيًا بعد التسجيل (اختياري)
                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Login");
            }

            // عرض الأخطاء في الصفحة
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(registerVM);
        }



        [HttpGet]
        public IActionResult Login()
        {

            //if (User.Identity.IsAuthenticated)
            //{
            //    return RedirectToAction("Index", "Home");
            //}
            //else
            //{
            //    return RedirectToAction(nameof(Login),nameof(AccountController));
            //}
            return View(); 
            
        }



        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginVm)
        {
            if (ModelState.IsValid)
            {
                var user =await _userManager.FindByEmailAsync(loginVm.Email);
                if(user is not null)
                {
                    var flag =await _userManager.CheckPasswordAsync(user, loginVm.Password);
                    if (flag)
                    {
                        var result = await _signInManager.PasswordSignInAsync(user, loginVm.Password, loginVm.RememberMe, false);

                        if (result.Succeeded)
                        {
                           return RedirectToAction("Index", "Home");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "The Password Incorrect");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The Email Is Not Found");
                }
            }
            return View(loginVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignOut()
        {
            // تسجيل الخروج من حساب Google
            var googleLogoutUrl = "https://accounts.google.com/Logout";

            // تسجيل الخروج من المصادقة المحلية (مثل Cookies)
            await _signInManager.SignOutAsync();

            // إعادة توجيه المستخدم إلى صفحة تسجيل الدخول في تطبيقك
            return RedirectToAction(nameof(Login), "Account");
        }




        [HttpGet]
        public IActionResult ForgetPassword()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendResetPasswordUrl(ForgetPasswordVm forgetPasswordVm)
        {
            if (ModelState.IsValid)
            {

                var user = await _userManager.FindByEmailAsync(forgetPasswordVm.Email);

                if(user is not null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var url = Url.Action("ResetyourPassword", "Account", new { email = forgetPasswordVm.Email ,Token =token}, Request.Scheme);
                    var email = new Email()
                    {
                        To = forgetPasswordVm.Email,
                        Subject = "Reset your Password",
                        Body = url
                    };

                   _emailSetting.SendEmail(email);
                    return RedirectToAction("CheckYourInBox");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid Operation , Please Try Again!! ");
                }
            }
       
            return View(forgetPasswordVm); 
           
            
        }

        //

        [HttpGet]
        public IActionResult CheckYourInBox()
        {
            return View();
        }


        [HttpGet]
        public IActionResult ResetyourPassword(string email , string token)
        {
            TempData["Email"] = email;
            TempData["token"] = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetyourPassword(ResetPasswordVm reset)
        {
            if (ModelState.IsValid)
            {
                var email = TempData["email"] as string ;
                var token = TempData["token"] as string ;

                var user =await _userManager.FindByEmailAsync(email);

                if(user is not null)
                {
                     var result = await _userManager.ResetPasswordAsync(user,token,reset.Password);

                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Login));
                    }
                }

            }
            ModelState.AddModelError(string.Empty, "Invalid Operation , Please Try Again");
            return View(reset);
        }



        [HttpGet]

        public async Task<IActionResult> SendSms()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> SendSms(ForgetPasswordVm model)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = await userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    if (string.IsNullOrEmpty(user.PhoneNumber))
                    {
                        ModelState.AddModelError(string.Empty, "The user does not have a phone number.");
                        return View(model);
                    }

                    var token = await userManager.GeneratePasswordResetTokenAsync(user);
                    var url = Url.Action("ResetyourPassword", "Account", new { email = model.Email, Token = token }, Request.Scheme);

                    SMSMessage sms = new SMSMessage()
                    {
                        PhoneNumber = user.PhoneNumber,
                        Body = url
                    };

                    _sms.SendSms(sms);

                    TempData["Message"] = "Check Your Phone Sms";
                    return RedirectToAction("ForgotPasswordConfirmation", "Account");
                }

                ModelState.AddModelError(string.Empty, "There is no account with this email");
            }

            return View(model);
        }


        [HttpPost]
        public IActionResult GoogleLogin()
        {
            // إذا كان المستخدم قد سجل الدخول مسبقًا، لا نقوم بتوجيهه إلى صفحة Google
            //if (User.Identity.IsAuthenticated)
            //{
            //    // يمكن توجيه المستخدم إلى الصفحة الرئيسية مباشرة أو إلى أي مكان آخر في التطبيق
            //    return RedirectToAction("Index", "Home");
            //}

            var prop = new AuthenticationProperties()
            {
                RedirectUri = Url.Action(nameof(GoogleResponse))
            };

            prop.Items["prompt"] = "select_account";
            return Challenge(prop, GoogleDefaults.AuthenticationScheme);
        }


        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            if (result.Succeeded)
            {
                var claims = result.Principal.Identities.FirstOrDefault().Claims.Select(claim => new
                {
                    claim.Type,
                    claim.Value,
                    claim.Issuer,
                    claim.OriginalIssuer,
                });

                // إعادة التوجيه إلى الصفحة الرئيسية بعد المصادقة الناجحة
                return RedirectToAction(nameof(Index), "Home");
            }
            else
            {
                // في حالة فشل المصادقة
                return RedirectToAction("Login", "Account");
            }
        }


        [HttpPost]
        public IActionResult FacebookLogin()
        {
            var prop = new AuthenticationProperties()
            {

                RedirectUri = Url.Action(nameof(FacebookResponse))

            };
            return Challenge(prop, FacebookDefaults.AuthenticationScheme);
        }


        public async Task<IActionResult> FacebookResponse()
        {
            var result = await HttpContext.AuthenticateAsync(FacebookDefaults.AuthenticationScheme);
            var cliams = result.Principal.Identities.FirstOrDefault().Claims.Select(cliams => new
            {
                cliams.Type,
                cliams.Value,
                cliams.Issuer,
                cliams.OriginalIssuer,
            });

            return RedirectToAction(nameof(Index), nameof(HomeController));
        }



    }
}
