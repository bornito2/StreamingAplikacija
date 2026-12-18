using AutoMapper;
using IntegracijskiModul.Repozitoriji;
using JavniModul.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace JavniModul.Controllers
{
    public class VideoController : Controller
    {
        private readonly IVideoRepo _ivr;
        private readonly IGenreRepo _igr;
        private readonly IImageRepo _iir;
        private readonly IMapper _mpr;
        private readonly ILogger<VideoController> _lgr;

        public VideoController(IVideoRepo ivr, IGenreRepo igr, IImageRepo iir, IMapper mpr, ILogger<VideoController> lgr)
        {
            _ivr = ivr;
            _igr = igr;
            _iir = iir;
            _mpr = mpr;
            _lgr = lgr;
        }

        public IActionResult Video(int page, int size, string orderBy, string direction, string videoName)
        {
            _lgr.LogInformation($"VideoController Video za {videoName}");

            var vmv = GetVideoData(page, size, orderBy, direction);

            ViewData["page"] = page;
            ViewData["size"] = size;
            ViewData["orderBy"] = orderBy;
            ViewData["direction"] = direction;

            ViewData["totalPages"] = _ivr.GetVideoCount() / size;

            return View(vmv);
        }

        public IActionResult VideoTableBodyPartial(int page, int size, string orderBy, string direction, string videoName)
        {
            _lgr.LogInformation($"VideoController VideoTableBodyPartial za {videoName}");

            var vmv = GetVideoData(page, size, orderBy, direction);

            ViewData["page"] = page;
            ViewData["size"] = size;
            ViewData["orderBy"] = orderBy;
            ViewData["direction"] = direction;

            ViewData["totalPages"] = _ivr.GetVideoCount() / size;

            return PartialView("VideoTableBodyPartial", vmv);
        }

        private IEnumerable<VMVideo> GetVideoData(int page, int size, string orderBy, string direction)
        {
            // nešto zadano da ima
            if (size == 0)
            {
                size = 3;
            }

            var blv = _ivr.GetPagedDataJavni(page, size, orderBy, direction);

            var vmv = _mpr.Map<IEnumerable<VMVideo>>(blv);

            foreach (var video in vmv)
            {
                var blg = _igr.GetGenreById(video.GenreId);
                video.GenreName = blg?.Name;

                var bli = _iir.GetImageById(video.ImageId);
                video.ImageContent = bli?.Content;
            }

            return vmv;
        }

        public IActionResult GetVideoData(string filter)
        {
            _lgr.LogInformation($"VideoController GetVideoData za {filter}");

            var labeledValues = GetFilteredGenres(filter);
            return Json(labeledValues);
        }

        public IActionResult FilterVideos(string vName)
        {
            var vmv = GetFilteredVideos(vName);

            ViewData["page"] = 0;

            if (ViewData.ContainsKey("size"))
            {
                // spremi page size
                ViewData["size"] = (int)ViewData["size"]; 
            }

            // spremi sorting order
            ViewData["orderBy"] = (string)ViewData["orderBy"];

            // spremi sorting direction
            ViewData["direction"] = (string)ViewData["direction"]; 

            if (ViewData.ContainsKey("size"))
            {
                int size = (int)ViewData["size"];

                ViewData["totalPages"] = _ivr.GetVideoCount() / size;
            }

            return PartialView("VideoTableBodyPartial", vmv);
        }

        private IEnumerable<dynamic> GetFilteredGenres(string filter)
        {
            var filteredGenres = _ivr.GetFilteredData(filter);

            return filteredGenres.Select(x => new { value = x.Id, label = x.Name });
        }

        private IEnumerable<VMVideo> GetFilteredVideos(string videoName)
        {
            _lgr.LogInformation($"VideoController GetFilteredVideos za {videoName}");

            var blv = _ivr.GetFilteredData(videoName);

            var vmv = _mpr.Map<IEnumerable<VMVideo>>(blv);

            foreach (var video in vmv)
            {
                var blg = _igr.GetGenreById(video.GenreId);
                video.GenreName = blg?.Name;

                var bli = _iir.GetImageById(video.ImageId);
                video.ImageContent = bli?.Content;
            }

            return vmv;
        }

        public IActionResult Details(int idVideo)
        {
            _lgr.LogInformation($"VideoController Details id {idVideo}");

            var blv = _ivr.GetVideoById(idVideo);

            if (blv == null)
            {
                return NotFound($"Nema videa za id: {idVideo}");
            }

            var vmv = _mpr.Map<VMVideo>(blv);

            PopulateViewBag(vmv);

            return View(vmv);
        }

        private void PopulateViewBag(VMVideo vmv)
        {
            ViewBag.GenreName = _igr.GetGenreById(vmv.GenreId)?.Name;
            ViewBag.ImageName = _iir.GetImageById(vmv.ImageId)?.Content;
            ViewBag.VideoTags = _ivr.GetVideoTagsByVideoId(vmv.Id).ToList();
        }


    }
}
