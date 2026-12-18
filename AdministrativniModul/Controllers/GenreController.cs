using AdministrativniModul.ViewModeli;
using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Models;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Mvc;

namespace AdministrativniModul.Controllers
{
    public class GenreController : Controller
    {
        private readonly ILogger<GenreController> _logger;
        private readonly IGenreRepo _genreRepo;
        private readonly IMapper _mapper;

        public GenreController(ILogger<GenreController> logger, IGenreRepo genreRepo, IMapper mapper)
        {
            _logger = logger;
            _genreRepo = genreRepo;
            _mapper = mapper;
        }

        public IActionResult Genre(int page = 1, int size = 4, string orderBy = "", string direction = "")
        {
            var genres = GetGenres(page, size, orderBy, direction);
            SetViewData(page, size, orderBy, direction, genres.Count());

            return View(genres);
        }

        public IActionResult GenrePartial(int page = 1, int size = 4, string orderBy = "", string direction = "")
        {
            var genres = GetGenres(page, size, orderBy, direction);
            SetViewData(page, size, orderBy, direction, genres.Count());

            return PartialView("_GenrePartial", genres);
        }

        private IEnumerable<VMGenre> GetGenres(int page, int size, string orderBy, string direction)
        {
            var blGenres = _genreRepo.GetPagedData(page, size, orderBy, direction);
            return _mapper.Map<IEnumerable<VMGenre>>(blGenres);
        }

        private void SetViewData(int page, int size, string orderBy, string direction, int totalGenres)
        {
            ViewData["page"] = page;
            ViewData["size"] = size;
            ViewData["orderBy"] = orderBy;
            ViewData["direction"] = direction;
            ViewData["Totalpages"] = totalGenres / size;
        }

        public IActionResult GetGenreData(string term)
        {
            var filteredGenres = _genreRepo.GetFilteredData(term);
            var labeledValues = filteredGenres.Select(x => new { value = x.Id, label = x.Name });

            return Json(labeledValues);
        }

        public IActionResult Details(int id) => View(GetGenre(id));

        public IActionResult Add() => View();

        [HttpPost]
        public IActionResult Add(VMGenre genre) => HandleGenreOperation(genre, _genreRepo.AddGenre);

        public IActionResult Edit(int id) => View(GetGenre(id));

        [HttpPost]
        public IActionResult Edit(int id, VMGenre genre) => HandleGenreOperation(genre, g => { _genreRepo.EditGenre(id, g); return g; });

        private IActionResult HandleGenreOperation(VMGenre genre, Func<BLGenre, BLGenre> operation)
        {
            try
            {
                var blGenre = operation(_mapper.Map<BLGenre>(genre));
                var vmGenre = _mapper.Map<VMGenre>(blGenre);
                return RedirectToAction(nameof(Genre));
            }
            catch (Exception)
            {
                return View(genre);
            }
        }

        private VMGenre GetGenre(int id)
        {
            var blGenre = _genreRepo.GetGenreById(id);  

            return _mapper.Map<VMGenre>(blGenre);
        }

        public IActionResult Delete(int id)
        {
            var blGenre = _genreRepo.GetGenreById(id);

            if (blGenre == null)
            {
                return NotFound();
            }
            var vmGenre = _mapper.Map<VMGenre>(blGenre);
            return View(vmGenre);
        }

        [HttpPost]
        public IActionResult Delete(int id, VMGenre genre)
        {
            var blGenre = _genreRepo.GetGenreById(id);

            if (blGenre == null)
            {
                return NotFound();
            }
            _genreRepo.DeleteGenre(id);

            return RedirectToAction(nameof(Genre));
        }

        [HttpGet]
        public IActionResult GetAllGenres()
        {
            var blGenres = _genreRepo.GetAllGenres();

            var vmGenres = _mapper.Map<IEnumerable<VMGenre>>(blGenres);

            return Json(vmGenres);
        }
    }
}



