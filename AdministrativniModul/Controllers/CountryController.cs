using IntegracijskiModul.Modeli;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AdministrativniModul.ViewModeli;
using IntegracijskiModul.BLModels;

namespace AdministrativniModul.Controllers
{
    public class CountryController : Controller
    {
        private readonly ILogger<CountryController> _logger;
        private readonly ICountryRepo _countryRepo;
        private readonly IMapper _mapper;

        public CountryController(ILogger<CountryController> logger, ICountryRepo countryRepo, IMapper mapper)
        {
            _logger = logger;
            _countryRepo = countryRepo;
            _mapper = mapper;
        }

        public IActionResult Country(int page = 1)
        {
            int pageSize = 9;

            var allCountries = _countryRepo.GetAllCountries();
            var mappedCountries = _mapper.Map<IEnumerable<VMCountry>>(allCountries);

            var pagedCountries = GetPagedCountries(mappedCountries, page, pageSize);

            ViewBag.TotalPages = GetTotalPages(mappedCountries.Count(), pageSize);
            ViewBag.CurrentPage = page;

            return View(pagedCountries);
        }

        private IEnumerable<VMCountry> GetPagedCountries(IEnumerable<VMCountry> countries, int page, int pageSize)
        {
            return countries.Skip((page - 1) * pageSize).Take(pageSize);
        }

        private int GetTotalPages(int totalCountries, int pageSize)
        {
            return (int)Math.Ceiling((double)totalCountries / pageSize);
        }

        public IActionResult Details(int id)
        {
            var blCountry = _countryRepo.GetCountryById(id);

            if (blCountry == null)
            {
                return NotFound();
            }
            var vmCountry = _mapper.Map<VMCountry>(blCountry);
            return View(vmCountry);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(VMCountry country)
        {
            try
            {
                var newCountry = _countryRepo.AddCountry(_mapper.Map<BLCountry>(country));
                var vmCountry = _mapper.Map<VMCountry>(newCountry);

                return RedirectToAction(nameof(Country));
            }
            catch (Exception)
            {
                return View(country);
            }
        }

        public IActionResult Edit(int id)
        {
            var blCountry = _countryRepo.GetCountryById(id);
            if (blCountry == null)
            {
                return NotFound();
            }
            var vmCountry = _mapper.Map<VMCountry>(blCountry);

            return View(vmCountry);
        }

        [HttpPost]
        public IActionResult Edit(int id, VMCountry country)
        {
            try
            {
                _countryRepo.UpdateCountry(id, _mapper.Map<BLCountry>(country));
                return RedirectToAction(nameof(Country));
            }
            catch (Exception)
            {
                return View(country);
            }
        }

        public IActionResult Delete(int id)
        {
            var blCountry = _countryRepo.GetCountryById(id);
            if (blCountry == null)
            {
                return NotFound();
            }
            var vmCountry = _mapper.Map<VMCountry>(blCountry);
            return View(vmCountry);
        }

        [HttpPost]
        public IActionResult Delete(int id, VMCountry country)
        {
            var blCountry = _countryRepo.GetCountryById(id);
            if (blCountry == null)
            {
                return NotFound();
            }
            _countryRepo.DeleteCountry(id);
            return RedirectToAction("Country");
        }
    }
}
    

