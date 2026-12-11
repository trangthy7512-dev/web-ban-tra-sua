using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using RotTra.Models;
using RotTra.Services;

namespace RotTra.Controllers
{
    public sealed class LoginForm
    {
        [Required, EmailAddress, StringLength(160)]
        public string Email { get; set; }
        [Required, StringLength(128, MinimumLength = 8)]
        public string Password { get; set; }
        public string ReturnUrl { get; set; }
    }

    public class AccountController : Controller
    {
        public ActionResult Login(string returnUrl) => View(new LoginForm { ReturnUrl = returnUrl });

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Login(LoginForm form, string mode)
        {
            if (!ModelState.IsValid)
                return View(form);

            var email = form.Email.Trim().ToLowerInvariant();
            using (var store = new Store())
            {
                var customer = store.Customers.SingleOrDefault(c => c.Email == email);
                if (mode == "register")
                {
                    if (customer != null)
                    {
                        ModelState.AddModelError("", "Email này đã được đăng ký.");
                        return View(form);
                    }

                    var salt = PasswordVerifier.NewSalt();
                    customer = new Customer { Email = email, Salt = salt, PasswordHash = PasswordVerifier.Hash(form.Password, salt) };
                    store.Customers.Add(customer);
                    try { store.SaveChanges(); }
                    catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException sql && (sql.Number == 2601 || sql.Number == 2627))
                    {
                        ModelState.AddModelError("", "Email này đã được đăng ký.");
                        return View(form);
                    }
                }
                else if (customer == null || !PasswordVerifier.Matches(form.Password, customer.Salt, customer.PasswordHash))
                {
                    ModelState.AddModelError("", "Email hoặc mật khẩu chưa đúng.");
                    return View(form);
                }
                FormsAuthentication.SetAuthCookie(customer.Email, false);
            }

            return Redirect(Url.IsLocalUrl(form.ReturnUrl) ? form.ReturnUrl : Url.Action("Index", "Home"));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}