using AdministrativniModul.ViewModeli;
using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdministrativniModul.Controllers
{
    public class UserController : Controller
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserRepo _userRepo;
        private readonly ICountryRepo _countryRepo;
        private readonly IMapper _mapper;

        public UserController(ILogger<UserController> logger, IUserRepo userRepo, ICountryRepo countryRepo, IMapper mapper)
        {
            _logger = logger;
            _userRepo = userRepo;
            _mapper = mapper;
            _countryRepo = countryRepo;
        }

        public IActionResult Index(string firstName, string lastName, string username, int countryId)
        {
            var blUsers = _userRepo.GetAllUsers();

            firstName = GetCookieValue("firstName", firstName);
            lastName = GetCookieValue("lastName", lastName);
            username = GetCookieValue("username", username);
            //countryId = GetCookieValue("countryId", countryId);

            blUsers = ApplyUserFilters(blUsers, firstName, lastName, username, countryId);

            var vmUsers = _mapper.Map<IEnumerable<VMUser>>(blUsers);

            UpdateUserCountryNames(vmUsers);

            var blCountry = _countryRepo.GetAllCountries();
            var vmCountry = _mapper.Map<IEnumerable<VMCountry>>(blCountry);
            ViewBag.Country = new SelectList(vmCountry, "Id", "Name");

            return View(vmUsers);
        }

        private string GetCookieValue(string cookieName, string defaultValue)
        {
            return !string.IsNullOrEmpty(Request.Cookies[cookieName]) ? Request.Cookies[cookieName] : defaultValue;
        }

        private IEnumerable<BLUser> ApplyUserFilters(IEnumerable<BLUser> users, string firstName, string lastName, string username, int countryId)
        {
            if (!string.IsNullOrEmpty(firstName))
            {
                users = users.Where(u => u.FirstName.Contains(firstName));
            }

            if (!string.IsNullOrEmpty(lastName))
            {
                users = users.Where(u => u.LastName.Contains(lastName));
            }

            if (!string.IsNullOrEmpty(username))
            {
                users = users.Where(u => u.Username.Contains(username));
            }

            if (countryId > 0)
            {
                users = users.Where(u => u.CountryOfResidenceId == countryId);
            }

            return users;
        }

        private void UpdateUserCountryNames(IEnumerable<VMUser> users)
        {
            var countryIds = users.Select(u => u.CountryOfResidenceId).Distinct();
            var countryNames = _countryRepo.GetAllCountries()
                .Where(c => countryIds.Contains(c.Id))
                .ToDictionary(c => c.Id, c => c.Name);

            foreach (var user in users)
            {
                if (countryNames.TryGetValue(user.CountryOfResidenceId, out string countryName))
                {
                    if (user.Country == null)
                    {
                        user.Country = new VMCountry();
                    }

                    user.Country.Name = countryName;
                }
            }
        }

        public IActionResult Details(int id)
        {
            var blUser = _userRepo.GetUserById(id);
            if (blUser == null)
            {
                return NotFound();
            }
            var vmUser = _mapper.Map<VMUser>(blUser);

            var country = _countryRepo.GetCountryById(vmUser.CountryOfResidenceId);

            ViewBag.CountryName = country?.Name;

            return View(vmUser);
        }

        public IActionResult Add()
        {
            var blCountry = _countryRepo.GetAllCountries();
            var vmCountry = _mapper.Map<IEnumerable<VMCountry>>(blCountry);
            ViewBag.Country = new SelectList(vmCountry, "Id", "Name");

            return View();
        }

        [HttpPost]
        public IActionResult Add(VMRegistration register)
        {
            if (!ModelState.IsValid)
                return View(register);

            var user = CreateUser(register);
            return RedirectToAction("Index");
        }

        private BLUser CreateUser(VMRegistration register)
        {
            return _userRepo.CreateUser(
                register.Username,
                register.FirstName,
                register.LastName,
                register.Email,
                register.Password,
                register.CountryOfResidenceId);
        }

        public IActionResult Edit(int id)
        {
            var vmUser = GetUser(id);
            if (vmUser == null)
            {
                return NotFound();
            }

            SetViewBagCountry(vmUser.CountryOfResidenceId);
            return View(vmUser);
        }

        [HttpPost]
        public IActionResult Edit(VMUser user)
        {
            if (!ModelState.IsValid)
            {
                SetViewBagCountry(user.CountryOfResidenceId);
                return View(user);
            }

            _userRepo.EditUser(user.Id, _mapper.Map<BLUser>(user));
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var vmUser = GetUser(id);
            if (vmUser == null)
            {
                return NotFound();
            }

            return View(vmUser);
        }

        [HttpPost]
        public IActionResult Delete(int id, VMUser user)
        {
            var blUser = _userRepo.GetUserById(id);
            if (blUser == null)
            {
                return NotFound();
            }

            _userRepo.SoftDeleteUser(blUser.Id);
            return RedirectToAction("Index");
        }

        private VMUser GetUser(int id)
        {
            var blUser = _userRepo.GetUserById(id);
            return blUser != null ? _mapper.Map<VMUser>(blUser) : null;
        }

        private void SetViewBagCountry(int countryId)
        {
            var blCountry = _countryRepo.GetAllCountries();
            var vmCountry = _mapper.Map<IEnumerable<VMCountry>>(blCountry);
            ViewBag.Country = new SelectList(vmCountry, "Id", "Name", countryId);
        }
    }    
}
