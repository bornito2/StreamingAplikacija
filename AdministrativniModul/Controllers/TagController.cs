using AdministrativniModul.ViewModeli;
using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Models;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Mvc;

namespace AdministrativniModul.Controllers
{
    public class TagController : Controller
    {
        private readonly ILogger<TagController> _logger;
        private readonly ITagRepo _tagRepo;
        private readonly IMapper _mapper;

        public TagController(ILogger<TagController> logger, ITagRepo tagRepo, IMapper mapper)
        {
            _logger = logger;
            _tagRepo = tagRepo;
            _mapper = mapper;
        }

        public IActionResult Tag() => View(GetAllTags());

        public IActionResult Details(int id) => View(GetTag(id));

        public IActionResult Add() => View();

        [HttpPost]
        public IActionResult Add(VMTag tag) => HandleTagOperation(tag, _tagRepo.AddTag);

        public IActionResult Edit(int id) => View(GetTag(id));

        [HttpPost]
        public IActionResult Edit(int id, VMTag tag) => HandleTagOperation(tag, t => { _tagRepo.EditTag(id, t); return t; });

        public IActionResult Delete(int id) => View(GetTag(id));

        [HttpPost]
        public IActionResult Delete(int id, VMTag tag)
        {
            var blTag = _tagRepo.GetTagById(id);
            if (blTag == null)
            {
                return NotFound();
            }
            _tagRepo.DeleteTag(id);
            return RedirectToAction(nameof(Tag));
        }

        private IEnumerable<VMTag> GetAllTags()
        {
            var blTags = _tagRepo.GetAllTags();
            return _mapper.Map<IEnumerable<VMTag>>(blTags);
        }

        private VMTag GetTag(int id)
        {
            var blTag = _tagRepo.GetTagById(id);
  
            return _mapper.Map<VMTag>(blTag);
        }

        private IActionResult HandleTagOperation(VMTag tag, Func<BLTag, BLTag> operation)
        {
            try
            {
                var newTag = operation(_mapper.Map<BLTag>(tag));
                var vmTag = _mapper.Map<VMTag>(newTag);
                return RedirectToAction(nameof(Tag));
            }
            catch (Exception)
            {
                return View(tag);
            }
        }
    }
}
