using AdministrativniModul.ViewModeli;
using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Repozitoriji;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdministrativniModul.Controllers
{
    public class VideoController : Controller
    {
        private readonly ILogger<VideoController> _logger;
        private readonly IVideoRepo _videoRepo;
        private readonly IGenreRepo _genreRepo;
        private readonly IImageRepo _imageRepo;
        private readonly ITagRepo _tagRepo;
        private readonly IMapper _mapper;

        public VideoController(ILogger<VideoController> logger, IVideoRepo videoRepo, IGenreRepo genreRepo, IImageRepo imageRepo, ITagRepo tagRepo, IMapper mapper)
        {
            _logger = logger;
            _videoRepo = videoRepo;
            _genreRepo = genreRepo;
            _imageRepo = imageRepo;
            _tagRepo = tagRepo;
            _mapper = mapper;
        }

        public IActionResult Video(int page = 1, int size = 3, string orderBy = "", string direction = "", string videoName = "")
        {
            var cookieVideoName = Request.Cookies["videoName"];
            var cookieVideoGenre = Request.Cookies["videoGenre"];

            var blVideo = GetVideos(page, size, orderBy, direction, cookieVideoName, cookieVideoGenre);
            var vmVideo = _mapper.Map<IEnumerable<VMVideo>>(blVideo);

            UpdateVideoDetails(vmVideo);

            SetViewData(page, size, orderBy, direction, cookieVideoName, cookieVideoGenre, vmVideo.Count());

            return View(vmVideo);
        }

        public IActionResult FilterVideos(string videoName, string videoGenre)
        {
            var blVideos = _videoRepo.GetFilteredDataNameAndGenre(videoName, videoGenre);
            var vmVideos = _mapper.Map<IEnumerable<VMVideo>>(blVideos);

            UpdateVideoDetails(vmVideos);

            return PartialView("VideoTableBodyPartial", vmVideos);
        }

        public IActionResult VideoTableBodyPartial(int page = 1, int size = 3, string orderBy = "", string direction = "", string videoName = "")
        {
            var blVideo = _videoRepo.GetPagedDataJavni(page, size, orderBy, direction);
            var vmVideo = _mapper.Map<IEnumerable<VMVideo>>(blVideo);

            UpdateVideoDetails(vmVideo);

            SetViewData(page, size, orderBy, direction, videoName, "", vmVideo.Count());

            return PartialView("VideoTableBodyPartial", vmVideo);
        }

        public IActionResult GetVideo(string video, string genre)
        {
            var filteredGenres = _videoRepo.GetFilteredDataNameAndGenre(video, genre);
            var labeledValues = filteredGenres.Select(x => new { value = x.Id, label = x.Name });

            return Json(labeledValues);
        }

        private IEnumerable<BLVideo> GetVideos(int page, int size, string orderBy, string direction, string videoName, string videoGenre)
        {
            return !string.IsNullOrEmpty(videoName) || !string.IsNullOrEmpty(videoGenre)
                ? _videoRepo.GetFilteredDataNameAndGenre(videoName, videoGenre)
                : _videoRepo.GetPagedDataJavni(page, size, orderBy, direction);
        }

        private void UpdateVideoDetails(IEnumerable<VMVideo> videos)
        {
            foreach (var video in videos)
            {
                var blGenre = _genreRepo.GetGenreById(video.GenreId);
                video.GenreName = blGenre?.Name;

                var blImage = _imageRepo.GetImageById(video.ImageId);
                video.ImageContent = blImage?.Content;
            }
        }

        private void SetViewData(int page, int size, string orderBy, string direction, string videoName, string videoGenre, int totalVideos)
        {
            ViewData["page"] = page;
            ViewData["size"] = size;
            ViewData["orderBy"] = orderBy;
            ViewData["direction"] = direction;
            ViewData["totalPages"] = totalVideos / size;
            ViewData["VideoName"] = videoName;
            ViewData["VideoGenre"] = videoGenre;
        }
        public IActionResult Details(int id)
        {
            var vmVideo = GetVideo(id);
            if (vmVideo == null)
            {
                return NotFound();
            }

            var genre = _genreRepo.GetGenreById(vmVideo.GenreId);
            var image = _imageRepo.GetImageById(vmVideo.ImageId);

            ViewBag.GenreName = genre?.Name;
            ViewBag.ImageName = image?.Content;

            var videoTags = _videoRepo.GetVideoTagsByVideoId(id);
            ViewBag.VideoTags = videoTags.ToList();

            return View(vmVideo);
        }

        public IActionResult Create()
        {
            SetViewBagGenresImagesTags();
            return View();
        }

        [HttpPost]
        public IActionResult Create(VMVideo video, List<int> selectedTagIds)
        {
            if (!ModelState.IsValid)
            {
                SetViewBagGenresImagesTags();
                return View(video);
            }

            try
            {
                var blVideo = _mapper.Map<BLVideo>(video);

                // Check and save tags
                if (selectedTagIds != null && selectedTagIds.Any())
                {
                    blVideo.VideoTags = selectedTagIds.Select(tagId => new BLVideoTag
                    {
                        VideoId = blVideo.Id,
                        TagId = tagId
                    }).ToList();
                }

                var newVideo = _videoRepo.AddVideo(blVideo);
                var vmVideo = _mapper.Map<VMVideo>(newVideo);

                return RedirectToAction("Video");
            }
            catch (Exception)
            {
                SetViewBagGenresImagesTags();
                return View(video);
            }
        }

        private VMVideo GetVideo(int id)
        {
            var blVideo = _videoRepo.GetVideoById(id);
            return blVideo != null ? _mapper.Map<VMVideo>(blVideo) : null;
        }

        private void SetViewBagGenresImagesTags()
        {
            var blGenres = _genreRepo.GetAllGenres();
            var vmGenres = _mapper.Map<IEnumerable<VMGenre>>(blGenres);
            ViewBag.Genres = new SelectList(vmGenres, "Id", "Name");

            var blImages = _imageRepo.GetAllImages();
            var vmImages = _mapper.Map<IEnumerable<VMImage>>(blImages);
            ViewBag.Images = new SelectList(vmImages, "Id", "Content");

            var blTags = _tagRepo.GetAllTags();
            var vmTags = _mapper.Map<IEnumerable<VMTag>>(blTags);
            ViewBag.Tags = new MultiSelectList(vmTags, "Id", "Name");
        }

        public IActionResult Edit(int id)
        {
            var vmVideo = GetVideo(id);
            if (vmVideo == null)
            {
                return NotFound();
            }

            SetViewBagGenresImagesTags(vmVideo.SelectedTagIds);
            return View(vmVideo);
        }

        [HttpPost]
        public IActionResult Edit(VMVideo video, List<int> selectedTagIds)
        {
            if (!ModelState.IsValid)
            {
                SetViewBagGenresImagesTags(selectedTagIds);
                return View(video);
            }

            try
            {
                var existingVideo = _videoRepo.GetVideoById(video.Id);
                if (existingVideo == null)
                {
                    return NotFound();
                }

                // Update video data
                UpdateVideoData(existingVideo, video);

                // Update tag list
                UpdateVideoTags(existingVideo, selectedTagIds);

                _videoRepo.EditVideo(existingVideo.Id, existingVideo);

                return RedirectToAction("Video");
            }
            catch (Exception)
            {
                SetViewBagGenresImagesTags(selectedTagIds);
                return View(video);
            }
        }

        private void SetViewBagGenresImagesTags(List<int> selectedTagIds)
        {
            var blGenres = _genreRepo.GetAllGenres();
            var vmGenres = _mapper.Map<IEnumerable<VMGenre>>(blGenres);
            ViewBag.Genres = new SelectList(vmGenres, "Id", "Name");

            var blTags = _tagRepo.GetAllTags();
            var vmTags = _mapper.Map<IEnumerable<VMTag>>(blTags);
            ViewBag.Tags = new MultiSelectList(vmTags, "Id", "Name", selectedTagIds);

            var blImages = _imageRepo.GetAllImages();
            var vmImages = _mapper.Map<IEnumerable<VMImage>>(blImages);
            ViewBag.Images = new SelectList(vmImages, "Id", "Content");
        }

        private void UpdateVideoData(BLVideo existingVideo, VMVideo video)
        {
            existingVideo.Name = video.Name;
            existingVideo.Description = video.Description;
            existingVideo.GenreId = video.GenreId;
            existingVideo.TotalSeconds = video.TotalSeconds;
            existingVideo.StreamingUrl = video.StreamingUrl;
            existingVideo.ImageId = video.ImageId;
        }

        private void UpdateVideoTags(BLVideo existingVideo, List<int> selectedTagIds)
        {
            existingVideo.VideoTags.Clear();
            if (selectedTagIds != null && selectedTagIds.Any())
            {
                foreach (var tagId in selectedTagIds)
                {
                    var videoTag = new BLVideoTag
                    {
                        VideoId = existingVideo.Id,
                        TagId = tagId
                    };

                    existingVideo.VideoTags.Add(videoTag);
                }
            }
        }

        public IActionResult Delete(int idVideo)
        {
            var blv = _videoRepo.GetVideoById(idVideo);

            if (blv == null)
            {
                return NotFound();
            }
            var vmVideo = _mapper.Map<VMVideo>(blv);

            return View(vmVideo);
        }

        [HttpPost]
        public IActionResult Delete(int idVideo, VMVideo video)
        {
            var blv = _videoRepo.GetVideoById(idVideo);

            if (blv == null)
            {
                return NotFound();
            }
            _videoRepo.DeleteVideo(idVideo);

            return RedirectToAction("Video");
        }

    }
}
