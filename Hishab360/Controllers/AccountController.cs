using Hishab360.DAL.Interface;
using Hishab360.DTO.Entity;
using Hishab360.Web.Data;
using Hishab360.Web.Models;
using MailKit.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hishab360.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly ApplicationDbContext _context;
        public AccountController(IUserRepository userRepository, ApplicationDbContext context)
        {
            _userRepository = userRepository;
            _context = context;
        }

        public IActionResult Index()
        {
            var companyinfo = _context.Company.FirstOrDefault();
            ViewBag.company = companyinfo.bangla_name;
            return View();
        }

        [AllowAnonymous]
        public IActionResult Login(string returnUrl = "/")
        {
            
            var companyinfo = _context.Company.FirstOrDefault();
            ViewBag.company = companyinfo.bangla_name;
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            var companyinfo = _context.Company.FirstOrDefault();
            ViewBag.company = companyinfo.bangla_name;
            if (ModelState.IsValid)
            {
                var user = _userRepository.GetByUsernameAndPassword(model.Username, model.Password);
                if (user == null)
                {
                    Unauthorized();
                    ModelState.AddModelError(string.Empty, "Username or password is incorrect.");
                    return View(model);
                }

                var claims = new List<Claim>() {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Name),
                new Claim("Organization",user.Organization),
                new Claim(ClaimTypes.Role,user.Role),
                new Claim("PBSName", user.PbsName)
            };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(new[] { identity });

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = model.RememberLogin });

               

                switch (user.Role)
                {
                    //case "PowerDiv":
                    //    return RedirectToAction("PowerDivIndex", "Dashboard");
                    //case "Utility":
                    //    return RedirectToAction("Index", "OrgChart");
                    //case "Finance":
                    //    return RedirectToAction("Finance_Admin_Dashboard", "PowerDivChart");
                    //case "IIMP":
                    //    var logId = await _userRepository.InsertUserLogHistory(user.UserName, DateTime.Today, DateTime.Now);
                    //    HttpContext.Session.SetString("LogID", logId.ToString());

                    //    //Integrated Information and Management Platform 
                    //    return RedirectToAction("IntegratedInfoIndex", "Dashboard");
                    default:
                        return RedirectToAction("Index", "Home");
                }

            }


            return LocalRedirect(model.ReturnUrl);
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public IActionResult IntegratedInfoLogin(string returnUrl = "/")
        {
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [Obsolete("Method is Deprecated, now used Login method for post.")]
        public async Task<IActionResult> IntegratedInfoLogin(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userRepository.GetByUsernameAndPassword(model.Username, model.Password);
                if (user == null)
                {
                    Unauthorized();
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View();
                }

                var claims = new List<Claim>() {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Name),
                new Claim("Organization",user.Organization),
                new Claim(ClaimTypes.Role,user.Role),
                new Claim("PBSName", user.PbsName)
            };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(new[] { identity });

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = model.RememberLogin });

                if (user.Organization == "Power Division")
                {

                    if (user.Name == "Addl_Secy_Power")
                    {
                        return RedirectToAction("IntegratedInfoIndex", "Dashboard");
                    }
                    return RedirectToAction("PowerDivIndex", "Dashboard");
                }
                else
                {
                    return RedirectToAction("OrgIndex", "Dashboard");
                }
            }


            return LocalRedirect(model.ReturnUrl);

        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(LoginModel model)
        {
            if (string.IsNullOrEmpty(model.Username))
            {
                TempData["Success"] = "Username cannot be empty.";
                return RedirectToAction("Login");
            }

            try
            {
                var user = await _context.User.FirstOrDefaultAsync(u => u.UserName == model.Username);
                if (user != null)
                {
                    var newPassword = GenerateRandomPassword();
                    var name = user.Name;

                    user.Password = newPassword; // (Hash in production)
                    _context.Update(user);
                    await _context.SaveChangesAsync();

                    string adminEmail = "admin@bmsfarukul.top";
                    SendUserDetailsEmail(adminEmail, model.Username, name, newPassword);

                    TempData["Success"] = "New password has been sent to the admin email.";
                }
                else
                {
                    TempData["Success"] = "User not found. Please contact the admin.";
                }
            }
            catch (Exception ex)
            {
                TempData["Success"] = "Error occurred. Contact system administrator.";
                // Optionally log ex
            }

            return RedirectToAction("Login");
        }


        public IActionResult SendUserDetailsEmail(string recipientEmail, string userName, string name, string password)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Agent Banking", "noreply@bmsfarukul.top"));
                message.To.Add(MailboxAddress.Parse(recipientEmail));
                message.Subject = "New Password";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                <p>Hi {name},</p>
                <p>Your credentials have been reset:</p>
                <ul>
                    <li><strong>Username:</strong> {userName}</li>
                    <li><strong>New Password:</strong> {password}</li>
                </ul>
                <p>Please login and change your password immediately.</p>"
                };

                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new MailKit.Net.Smtp.SmtpClient())
                {
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    client.Connect("mail.bmsfarukul.top", 587, SecureSocketOptions.StartTls);
                    client.Authenticate("noreply@bmsfarukul.top", "Z9*v646sw");
                    client.Send(message);
                    client.Disconnect(true);
                }



                return Ok(new { message = "Email sent successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { message = "Email sending failed." });
            }
        }

        public string GenerateRandomPassword(int length = 6)
        {
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();

            for (int i = 0; i < length; i++)
            {
                res.Append(valid[rnd.Next(valid.Length)]);
            }

            return res.ToString();
        }
        //public async Task<IActionResult> IntegratedInfoLogOut()
        //{
        //    await _userRepository.UpdateUserLogHistory(Convert.ToInt32(HttpContext.Session.GetString("LogID")), DateTime.Now);
        //    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        //    return RedirectToAction("IntegratedInfoLogin", "Account");
        //}
    }
}
