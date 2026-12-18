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
    [Route("api/tag")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagRepo _itr;
        private readonly IMapper _mpr;
        private readonly ILogger<TagController> _lgr;

        public TagController(ITagRepo itr, IMapper mpr, ILogger<TagController> lgr)
        {
            _itr = itr;
            _mpr = mpr;
            _lgr = lgr;
        }

        // GET bez parametra

        [HttpGet("[action]")]
        public ActionResult<IEnumerable<Tag>> GetAllTags()
        {
            _lgr.LogInformation($"TagController GetAllTags action");

            var blt = _itr.GetAllTags();

            var tags = _mpr.Map<IEnumerable<Tag>>(blt);

            try
            {
                return Ok(tags);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET za id

        [HttpGet("[action]/{id}")]
        public ActionResult<Tag> GetTagById(int idTag)
        {
            _lgr.LogInformation($"TagController GetTagById action za id {idTag}");

            var blt = _itr.GetTagById(idTag);

            if (blt == null)
            {
                return NotFound($"Ne postoji oznaka id:{idTag}");
            }

            var t = _mpr.Map<Tag>(blt);

            try
            {
                return Ok(t);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // PUT za id

        [HttpPut("[action]/{id}")]
        public ActionResult<Tag> EditTag(int idTag, [FromQuery] string name)
        {
            _lgr.LogInformation($"TagController EditTag action za id {idTag} i naziv {name}");

            var blt = _itr.GetTagById(idTag);

            if (blt == null)
            {
                return NotFound($"Ne postoji oznaka id:{idTag}");
            }

            blt.Name = name; // setiranje

            try
            {
                var tag = _mpr.Map<Tag>(_itr.EditTag(blt.Id, blt));

                return Ok(tag);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška uređivanja podatka: {exc}");
            }
        }

        // POST oznaka

        [HttpPost("[action]")]
        public ActionResult<Tag> CreateTag(Tag tag)
        {
            _lgr.LogInformation($"TagController CreateTag action za oznaku {tag}");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var blt = _mpr.Map<BLTag>(tag);

            try
            {
                var t = _mpr.Map<Tag>(_itr.AddTag(blt));

                return Ok(t);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška unosa podatka: {exc}");
            }
        }

        // DELETE za id

        [HttpDelete("[action]/{id}")]
        public ActionResult<Tag> DeleteTag(int idTag)
        {
            _lgr.LogInformation($"TagController EditTag action za id {idTag}");

            var blt = _itr.GetTagById(idTag);

            if (blt == null)
            {
                return NotFound($"Ne postoji oznaka id:{idTag}");
            }

            try
            {
                _itr.DeleteTag(idTag);

                return Ok(blt);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška brisanja podatka: {exc}");
            }
        }
    }
}
