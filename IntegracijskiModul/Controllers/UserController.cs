using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;
using IntegracijskiModul.Repozitoriji;
using IntegracijskiModul.RequsetModeli;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntegracijskiModul.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepo _ur;
        private readonly ICountryRepo _cr;
        private readonly IMapper _mpr;
        private readonly ILogger<UserController> _lgr;

        public UserController(IUserRepo ur, ICountryRepo cr, IMapper mpr, ILogger<UserController> lgr)
        {
            _ur = ur;
            _cr = cr;
            _mpr = mpr;
            _lgr = lgr;
        }

        // GET bez parametra

        [HttpGet("[action]")]
        public IActionResult GetAllUsers()
        {
            _lgr.LogInformation($"UserController GetAllUsers action");

            var blu = _ur.GetAllUsers();

            var users = _mpr.Map<IEnumerable<User>>(blu);

            try
            {
                return Ok(users);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET sa id

        [HttpGet("[action]/{id}")]
        public IActionResult GetUserById(int idUser)
        {
            _lgr.LogInformation($"UserController GetUserById action za id {idUser}");

            var blu = _ur.GetUserById(idUser);

            if (blu == null)
            {
                return NotFound($"Ne postoji korisnik id:{idUser}");
            }

            var u = _mpr.Map<User>(blu);

            try
            {
                return Ok(u);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // PUT za korisnika

        [HttpPut("[action]/{id}")]
        public IActionResult EditUser(int idUser, [FromQuery] string firstName, [FromQuery] string lastName, [FromQuery] string email, [FromQuery] string phone, [FromQuery] int countryId)
        {
            _lgr.LogInformation($"UserController EditUser action za: {idUser}|{firstName}|{lastName}|{email}|{phone}|{countryId}");

            var blu = _ur.GetUserById(idUser);

            if (blu == null)
            {
                return NotFound($"Ne postoji korisnik id:{idUser}");
            }

            // setiranje

            blu.FirstName = firstName;
            blu.LastName = lastName;
            blu.Email = email;
            blu.Phone = phone;
            blu.CountryOfResidenceId = countryId;

            try
            {
                _ur.EditUser(blu.Id, blu);

                return Ok(blu);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška ažuriranja podatka: {exc}");
            }
        }

        // POST korisnik

        [HttpPost("[action]")]
        public IActionResult CreateUser(RequestUserCreate req)
        {
            _lgr.LogInformation($"UserController CreateUser action za {req}");

            var c = _cr.GetCountryById(req.CountryId);

            if (c == null)
            {
                return BadRequest($"Ne postoji država id:{req.CountryId}");
            }

            var blu = _ur.CreateUser(req.UserName, req.FirstName, req.LastName, req.Email, req.Pwd, req.CountryId);

            var u = _mpr.Map<User>(blu);

            // JWT token

            try
            {              
                var jwtToken = _ur.GenerateJwtToken(u.Email);

                return Ok(u);
            }
            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška izrade podatka: {exc}");
            }
        }

        // DELETE za id

        [HttpDelete("[action]/{id}")]
        public IActionResult DeleteUser(int idUser)
        {
            _lgr.LogInformation($"UserController DeleteUser action za id {idUser}");

            var blu = _ur.GetUserById(idUser);

            if (blu == null)
            {
                return NotFound($"Ne postoji korisnik id:{idUser}");
            }

            try
            {
                _ur.DeleteUser(blu.Id);

                return Ok(blu);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška brisanja podatka: {exc}");
            }
        }

    }
}
