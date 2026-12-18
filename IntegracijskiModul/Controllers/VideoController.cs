using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace IntegracijskiModul.Controllers
{
    [Route("api/videos")]
    [ApiController]
    public class VideoController : ControllerBase
    {
        private readonly IVideoRepo _ivr;
        private readonly IGenreRepo _igr;
        private readonly ITagRepo _itr;
        private readonly IImageRepo _imr;
        private readonly IMapper _mpr;
        private readonly ILogger<VideoController> _lgr;

        public const int PAGE = 1;
        public const int PAGE_SIZE = 10;

        public VideoController(IVideoRepo ivr, IGenreRepo igr, ITagRepo itr, IImageRepo imr, ILogger<VideoController> lgr, IMapper mpr)
        {
            _ivr = ivr;
            _igr = igr;
            _itr = itr;
            _imr = imr;
            _lgr = lgr;
            _mpr = mpr;
        }

        // GET bez parametara

        [HttpGet("[action]")]
        public ActionResult<IEnumerable<Video>> GetAllVideos(string name, string sort = "id")
        {
            _lgr.LogInformation($"VideoController GetAllVideos action");

            var blv = _ivr.GetAllVideos();

            var v = _mpr.Map<IEnumerable<Video>>(blv);

            var q = v.AsQueryable(); // IEnumerable -> Queryable

            if (!string.IsNullOrEmpty(name))
            {
                q = q.Where(v => v.Name.Contains(name)); // filter
            }

            switch (sort) // sortiranje
            {
                case "name":
                    q = q.OrderBy(v => v.Name); // po imenu
                    break;

                case "totaltime":
                    q = q.OrderBy(v => v.TotalSeconds); // po vremenu
                    break;

                default:
                    q = q.OrderBy(v => v.Id); // zadano po id-u
                    break;
            }

            q = q.Skip((PAGE - 1) * PAGE_SIZE).Take(PAGE_SIZE); // paging

            try
            {
                v = q.ToList(); // u listu

                return Ok(v);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET sa id

        [HttpGet("[action]/{id}")]
        public ActionResult<Video> GetVideoById(int idVideo)
        {
            _lgr.LogInformation($"VideoController GetVideoById action za id {idVideo}");

            var blv = _ivr.GetVideoById(idVideo);

            if (blv == null)
            {
                return NotFound($"Ne postoji Video id:{idVideo}");
            }

            var v = _mpr.Map<Video>(blv);

            try
            {
                return Ok(v);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET traži

        [HttpGet("[action]")]
        public ActionResult<IEnumerable<Video>> SearchForVideo(string search)
        {
            _lgr.LogInformation($"VideoController SearchForVideo action sa {search}");

            var dbv = _ivr.GetAllVideos().Where(x => x.Name.ToLower().Contains(search.ToLower()));

            var v = _mpr.Map<IEnumerable<Video>>(dbv);

            try
            {
                return Ok(v);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // PUT Video

        [HttpPut("[action]/{id}")]
        public ActionResult<Video> 
            EditVideo(
            int idVideo, 
            [FromQuery] string name, 
            [FromQuery] string description, 
            [FromQuery] int genreId, 
            [FromQuery] int totalSeconds, 
            [FromQuery] string streamingUrl, 
            [FromQuery] int imageId, 
            [FromQuery] List<int> tagIds)
        {
            _lgr.LogInformation($"VideoController EditVideo action za {idVideo}|{name}|{description}|{genreId}|{totalSeconds}|{streamingUrl}|{imageId}|{tagIds}");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var v = _ivr.GetVideoById(idVideo);

            if (v == null)
            {
                return NotFound($"Ne postoji Video id:{idVideo}");
            }

            // setiranje
            v.Name = name;
            v.Description = description;
            v.GenreId = genreId;
            v.TotalSeconds = totalSeconds;
            v.StreamingUrl = streamingUrl;
            v.ImageId = imageId;
            v.VideoTags = new List<BLVideoTag>();

            // tagovi
            if (tagIds != null && tagIds.Any())
            {
                foreach (var tagId in tagIds)
                {
                    var videoTag = new BLVideoTag
                    {
                        VideoId = v.Id,
                        TagId = tagId
                    };

                    v.VideoTags.Add(videoTag);
                }
            }

            // update videa
            try
            {
                var video = _mpr.Map<Video>(_ivr.EditVideo(idVideo, _mpr.Map<BLVideo>(v)));

                return Ok(video);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška ažuriranja podatka: {exc}");
            }
        }

        // POST Video

        [HttpPost("[action]")]
        public ActionResult<Video> CreateVideo(
            [FromQuery] string name, 
            [FromQuery] string description, 
            [FromQuery] int genreId, 
            [FromQuery] int totalSeconds, 
            [FromQuery] string streamingUrl, 
            [FromQuery] int imageId, 
            [FromQuery] List<int> tagIds)
        {
            _lgr.LogInformation($"VideoController CreateVideo action za {name}|{description}|{genreId}|{totalSeconds}|{streamingUrl}|{imageId}|{tagIds}");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // setiranje
            var v = new BLVideo
            {
                CreatedAt = DateTime.Now,
                Name = name,
                Description = description,
                GenreId = genreId,
                TotalSeconds = totalSeconds,
                StreamingUrl = streamingUrl,
                ImageId = imageId,
                Genre = null,
                Image = null,
                VideoTags = new List<BLVideoTag>()
            };

            // tagovi
            if (tagIds != null && tagIds.Any())
            {
                foreach (var tagId in tagIds)
                {
                    var videoTag = new BLVideoTag
                    {
                        VideoId = v.Id,
                        TagId = tagId
                    };

                    v.VideoTags.Add(videoTag);
                }
            }

            try
            {
                // Spremanje videa
                var video = _mpr.Map<Video>(_ivr.AddVideo(_mpr.Map<BLVideo>(v)));

                return Ok(video);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška izrade podatka: {exc}");
            }
        }

        // DELETE za id

        [HttpDelete("[action]/{id}")]
        public ActionResult<Video> DeleteVideo(int idVideo)
        {
            _lgr.LogInformation($"VideoController DeleteVideo action za id {idVideo}");

            var blv = _ivr.GetVideoById(idVideo);

            if (blv == null)
            {
                return NotFound($"Ne postoji Video id:{idVideo}");
            }

            try
            {
                _ivr.DeleteVideo(idVideo);

                return Ok(blv);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška brisanja podatka: {exc}");
            }
        }
    }
}
