using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntegracijskiModul.Controllers
{
    // Osigurajte dobro korisničko iskustvo bez prikaza neulovljenih iznimki.

    [Route("api/genres")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        //private readonly DatabaseContext _dbc;

        private readonly ILogger<GenreController> _lgr;
        private readonly IGenreRepo _igr;
        private readonly IMapper _mpr;

        public GenreController(IGenreRepo igr, IMapper mpr, ILogger<GenreController> lgr)
        {
            _igr = igr;
            _mpr = mpr;
            _lgr = lgr;
        }

        // GET bez parametara

        [HttpGet("[action]")]
        public ActionResult<IEnumerable<Genre>> GetAllGenres()
        {
            _lgr.LogInformation("GenreController GetAllGenres action");

            try
            {
                return Ok(_mpr.Map<IEnumerable<Genre>>(_igr.GetAllGenres()));
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET sa id

        [HttpGet("[action]/{id}")]
        public ActionResult<Genre> GetGenreById(int idGenre)
        {
            _lgr.LogInformation($"GenreController GetGenreById action id {idGenre}");

            var blg = _igr.GetGenreById(idGenre);

            if (blg == null)
            {
                return NotFound($"Nema žanra za id: {idGenre}");
            }

            try
            {
                return Ok(_mpr.Map<Genre>(blg));
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET traži

        [HttpGet("[action]")]
        public ActionResult<IEnumerable<Genre>> SearchForGenre(string search)
        {
            _lgr.LogInformation($"GenreController SearchForGenre action traženo {search}");

            try
            {
                return Ok(_mpr.Map<IEnumerable<Genre>>(
                    _igr.GetAllGenres().Where(x => x.Name.ToLower().Contains(search.ToLower()))
                ));
            }
            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška pronalaženja podatka: {exc}");
            }
        }

        // POST žanr

        [HttpPost("[action]")]
        public ActionResult<Genre> CreateGenre([FromQuery] string name, [FromQuery] string description)
        {
            _lgr.LogInformation($"GenreController CreateGenre action naziv:{name} i opis:{description}");

            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Unos naziva obavezan!");
            }

            var genre = new Genre
            {
                Name = name,
                Description = description
            };

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdGenre = _mpr.Map<Genre>(_igr.AddGenre(_mpr.Map<BLGenre>(genre)));
                return Ok(createdGenre);
            }
            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška stvaranja podatka: {exc}");
            }
        }

        // PUT id + ime + opis

        [HttpPut("[action]/{id}")]
        public ActionResult<Genre> EditGenre(int idGenre, [FromQuery] string name, [FromQuery] string description)
        {
            _lgr.LogInformation($"GenreController UpdateGenre action za id:{idGenre}, naziv:{name} i opis:{description}");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var blg = _igr.GetGenreById(idGenre);

            if (blg == null)
            {
                return NotFound($"Nema žanra za id: {idGenre}");
            }

            blg.Name = name;
            blg.Description = description;

            try
            {
                var modifiedGenre = _mpr.Map<Genre>(_igr.EditGenre(idGenre, blg));
                return Ok(modifiedGenre);
            }
            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška ažuriranja podatka: {exc}");
            }
        }

        // DELETE sa id

        [HttpDelete("[action]/{id}")]
        public ActionResult<Genre> DeleteGenre(int idGenre)
        {
            _lgr.LogInformation($"GenreController DeleteGenre action za id:{idGenre}");

            try
            {
                var blg = _igr.GetGenreById(idGenre);

                if (blg == null)
                {
                    return NotFound($"Nema žanra za id: {idGenre}");
                }

                _igr.DeleteGenre(idGenre);

                return Ok(blg);
            }
            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška brisanja podatka: {exc}");
            }
        }

    }
}


