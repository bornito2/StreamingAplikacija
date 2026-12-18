using AutoMapper;
using IntegracijskiModul.Repozitoriji;
using JavniModul.Mapper;
using JavniModul.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace JavniModul.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepo _iur;
        private readonly ICountryRepo _icr;
        private readonly IMapper _mpr;
        private readonly ILogger<UserController> _lgr;

        public UserController(IUserRepo iur, ICountryRepo icr, IMapper mpr, ILogger<UserController> lgr)
        {
            _iur = iur;
            _icr = icr;
            _mpr = mpr;
            _lgr = lgr;
        }

        public IActionResult Index()
        {
            _lgr.LogInformation($"UserController Index");

            var blu = _iur.GetAllUsers();

            var vmu = _mpr.Map<IEnumerable<VMUser>>(blu);

            return View(vmu);
        }

        public IActionResult Details(string userName)
        {
            _lgr.LogInformation($"UserController Details za {userName}");

            var blu = _iur.GetByUsername(userName);

            if (blu == null)
            {
                return NotFound($"Nema korisnika {userName}");
            }

            var vmu = _mpr.Map<VMUser>(blu);

            var c = _icr.GetCountryById(vmu.CountryOfResidenceId);

            ViewBag.CountryName = c?.Name;

            return View(vmu);
        }

        public IActionResult Register()
        {
            _lgr.LogInformation($"UserController register");

            var blc = _icr.GetAllCountries();

            var vmc = _mpr.Map<IEnumerable<VMCountry>>(blc);            

            ViewBag.Country = new SelectList(vmc, "Id", "Name");

            return View();
        }

        [HttpPost]
        public IActionResult Register(VMRegistration reg)
        {
            _lgr.LogInformation($"UserController register za {reg}");

            if (!ModelState.IsValid)
            {
                ViewBag.Country = new SelectList(_mpr.Map<IEnumerable<VMCountry>>(_icr.GetAllCountries()), "Id", "Name");

                return View(reg);
            }

            try
            {
                _iur.CreateUser(
                    reg.Username,
                    reg.FirstName,
                    reg.LastName,
                    reg.Email,
                    reg.Password,
                    reg.CountryOfResidenceId
                    );
            }

            catch (Exception exc)
            {
                ModelState.AddModelError(string.Empty, exc.Message);

                ViewBag.Country = new SelectList(_mpr.Map<IEnumerable<VMCountry>>(_icr.GetAllCountries()), "Id", "Name");

                return View(reg);
            }

            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            _lgr.LogInformation($"UserController Login");

            return View();
        }

        [HttpPost]
        public IActionResult Login(VMLogin login, bool staySignedIn)
        {
            _lgr.LogInformation($"UserController Login za {login}");

            if (ModelState.IsValid)
            {
                try
                {
                    var user = _iur.GetConfirmedUser(login.Username, login.Password);

                    if (user != null)
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                        var authenticationProperties = new AuthenticationProperties
                        {
                            ExpiresUtc = staySignedIn ? DateTimeOffset.UtcNow.AddDays(30) : (DateTimeOffset?)null
                        };

                        HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity),
                            authenticationProperties).Wait();

                        return RedirectToAction("Video", "Video");
                    }
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(login);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            _lgr.LogInformation($"UserController Logout");

            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();

            return RedirectToAction("Home");
        }

        public IActionResult Home()
        {
            _lgr.LogInformation($"UserController Home");

            return View();
        }

        public IActionResult ValidateEmail(VMEmailValidation vm)
        {
            _lgr.LogInformation($"UserController ValidateEmail za {vm}");

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            _iur.ConfirmEmail(
                vm.Email,
                vm.SecurityToken);

            return RedirectToAction("Video", "Video");
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(VMPasswordChanging cng)
        {
            _lgr.LogInformation($"UserController ChangePassword za {cng}");

            ChangeUserPassword(cng);

            return RedirectToAction("Video", "Video");
        }

        private void ChangeUserPassword(VMPasswordChanging cng)
        {
            _iur.ChangePassword(
                cng.Username,
                cng.NewPassword);
        }

        private string GenerateActivationCode()
        {
            _lgr.LogInformation($"UserController GenerateActivationCode");

            return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        }

    }
}
