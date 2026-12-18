using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntegracijskiModul.Controllers
{
    // Osigurajte dobro korisničko iskustvo bez prikaza neulovljenih iznimki.

    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ILogger<CountryController> _lgr;
        private readonly ICountryRepo _icr;
        private readonly IMapper _mpr;

        public CountryController(ILogger<CountryController> lgr, ICountryRepo icr, IMapper mpr)
        {
            _lgr = lgr;
            _icr = icr;
            _mpr = mpr;
        }

        // GET bez parametara

        [HttpGet]
        public ActionResult<IEnumerable<BLCountry>> GetCountries()
        {
            _lgr.LogInformation("CountryController GetAllCountries action");

            try
            {
                return Ok(_mpr.Map<IEnumerable<Country>>(_icr.GetAllCountries()));
            }
            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET sa id

        [HttpGet("[action]/{id}")]
        public ActionResult<IEnumerable<BLCountry>> GetCountryById(int idCountry)
        {
            _lgr.LogInformation($"CountryController GetCountryById za id {idCountry} action");

            var blc = _icr.GetCountryById(idCountry);

            if (blc == null)
            {
                return NotFound($"Nema države za id: {idCountry}");
            }

            try
            {
                return Ok(_mpr.Map<Country>(blc));
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // PUT sa id

        [HttpPut("[action]/{id}")]
        public ActionResult<Country> EditCountry(int idCountry, Country country)
        {
            _lgr.LogInformation($"CountryController EditCountry za id {idCountry} action i državu {country}");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                return Ok(_mpr.Map<Country>(_icr.UpdateCountry(idCountry, _mpr.Map<BLCountry>(country))));
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška ažuriranja podatka: {exc}");
            }
        }

        // POST država

        [HttpPost]
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(Country), 201)]
        [ProducesResponseType(typeof(IDictionary<string, string[]>), 400)]
        public ActionResult<Country> CreateCountry([FromQuery] string name, [FromQuery] string code)
        {
            _lgr.LogInformation($"CountryController CreateCountry za naziv {name} i kod {code}");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var c = _icr.AddCountry(new BLCountry { Name = name, Code = code });

                return Ok(_mpr.Map<Country>(c));
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dodavanja podatka: {exc}");
            }
        }

        // DELETE sa id

        [HttpDelete("[action]/{id}")]
        public ActionResult<Country> DeleteCountry(int idCountry)
        {
            _lgr.LogInformation($"CountryController DeleteCountry za id {idCountry} action");

            var blc = _icr.GetCountryById(idCountry);

            if (blc == null)
            {
                return NotFound($"Nema države za id: {idCountry}");
            }

            try
            {
                _icr.DeleteCountry(idCountry);

                return Ok(blc);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška brisanja podatka: {exc}");
            }
        }
    }
}
