using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;

namespace IntegracijskiModul.Repozitoriji
{
    public class VideoRepo : IVideoRepo
    {
        private readonly DatabaseContext _dbc;
        private readonly IMapper _mpr;

        public VideoRepo(DatabaseContext dbc, IMapper mpr)
        {
            _dbc = dbc;
            _mpr = mpr;
        }

        // Dohvati po id-u
        public BLVideo GetVideoById(int idVideo)
        {
            var dbv = _dbc.Videos.FirstOrDefault(v => v.Id == idVideo);

            if (dbv == null)
            {
                throw new InvalidOperationException("Video nije pronađen!");
            }

            var blv = VideoMapper.FromModelToBLModel((IEnumerable<Video>)dbv);

            return (BLVideo)blv;
        }

        // Dohvati sve
        public IEnumerable<BLVideo> GetAllVideos()
        {
            var dbv = _dbc.Videos;

            //var blv = VideoMapper.FromModelToBLModel(dbv);

            var blv = _mpr.Map<IEnumerable<BLVideo>>(dbv);

            return blv;
        }

        // Broj
        public int GetVideoCount()
        {
            var n = _dbc.Videos.Count();

            return n;
        }

        // Isfiltrirano
        public IEnumerable<BLVideo> GetFilteredData(string filter)
        {

            var dbv = _dbc.Videos.Where(v => v.Name.Contains(filter));

            var blv = _mpr.Map<IEnumerable<BLVideo>>(dbv);

            return blv;
        }

        // Filtriraj videe prema nazivu, opisu i žanrovima
        public IEnumerable<BLVideo> GetFilteredDataNameAndGenre(string name, string genre)
        {
            // https://learn.microsoft.com/en-us/ef/core/querying/

            var dbv = _dbc.Videos.AsQueryable();

            if (!string.IsNullOrEmpty(name)) // naziv ili opis
            {
                dbv = dbv.Where(x => x.Name.Contains(name) || x.Description.Contains(name));
            }

            if (!string.IsNullOrEmpty(genre)) // žanr
            {
                var genreIds = _dbc.Genres
                    .Where(x => x.Name.Contains(genre))
                    .Select(x => x.Id);

                dbv = dbv.Where(x => genreIds.Contains(x.GenreId));
            }

            var blv = _mpr.Map<IEnumerable<BLVideo>>(dbv);

            return blv;
        }

        // Javni 
        // https://pastebin.com/DHZA21uT

        public IEnumerable<BLVideo> GetPagedDataJavni(int page, int size, string orderBy, string direction)
        {
            // Fetch + convert u Enumerable
            IEnumerable<Video> dbv = _dbc.Videos.AsEnumerable();

            // oredr by id + naziv + opis

            if (string.Compare(orderBy, "id", true) == 0)
            {
                dbv = dbv.OrderBy(x => x.Id);
            }

            else if (string.Compare(orderBy, "name", true) == 0)
            {
                dbv = dbv.OrderBy(x => x.Name);
            }

            else if (string.Compare(orderBy, "description", true) == 0)
            {
                dbv = dbv.OrderBy(x => x.Description);
            }

            else
            {
                dbv = dbv.OrderBy(x => x.Id); // default
            }

            if (string.Compare(direction, "desc", true) == 0)
            {
                dbv = dbv.Reverse(); // desc
            }

            // preskoči prvi size i idi na slijedeći

            dbv = dbv.Skip(page * size).Take(size);

            var blv = _mpr.Map<IEnumerable<BLVideo>>(dbv);

            return blv;
        }

        // Admin
        // https://pastebin.com/DHZA21uT
        public IEnumerable<BLVideo> GetPagedDataAdministrator(int page, int size, string orderBy, string direction, IEnumerable<BLVideo> filteredVideos)
        {
            // napravi riječnik i mapiraj za -> id + name + desc

            var propertyMapping = new Dictionary<string, Func<BLVideo, object>>(StringComparer.OrdinalIgnoreCase)
            {
             { "id", v => v.Id },{ "name", v => v.Name },{ "description", v => v.Description } // nadodaj
            };

            if (propertyMapping.TryGetValue(orderBy, out var propertySelector)) // funkcija za order by
            {
                filteredVideos = filteredVideos.OrderBy(propertySelector); // filtriraj 
            }

            else
            {
                filteredVideos = filteredVideos.OrderBy(v => v.Id);  // default: order by Id
            }

            if (string.Compare(direction, "desc", true) == 0)
            {
                filteredVideos = filteredVideos.Reverse(); // desc
            }

            // preskoči prvi size i idi na slijedeći

            filteredVideos = filteredVideos.Skip(page * size).Take(size);

            var blv = _mpr.Map<IEnumerable<BLVideo>>(filteredVideos);

            return blv;
        }

        // Dohvati oznake po id-u
        public IEnumerable<string> GetVideoTagsByVideoId(int videoId)
        {
            var tags = (from videoTag in _dbc.VideoTags
                        join tag in _dbc.Tags on videoTag.TagId equals tag.Id // LINQ join
                        where videoTag.VideoId == videoId
                        select tag.Name).ToList();

            return tags ?? Enumerable.Empty<string>();
        }

        // Broj filtriranja
        public int GetTotalFilteredCount(string videoName, string videoGenre)
        {
            // naziv videa + žanr

            var n = _dbc.Videos.Where(v => (string.IsNullOrEmpty(videoName)
            ||
            v.Name.Contains(videoName))
            &&
            (string.IsNullOrEmpty(videoGenre)
            ||
            v.Genre.Name.Contains(videoGenre))).Count(); // broj

            return n;
        }

        // Dodaj novi video
        public BLVideo AddVideo(BLVideo video)
        {
            var dbv = _mpr.Map<Video>(video);

            _dbc.Videos.Add(dbv);

            _dbc.SaveChanges();

            var blv = _mpr.Map<BLVideo>(dbv);

            return blv;
        }

        // Uredi video
        public BLVideo EditVideo(int idVideo, BLVideo video)
        {
            var dbv = _dbc.Videos.FirstOrDefault(s => s.Id == idVideo);

            if (dbv == null)
            {
                throw new InvalidOperationException("Video nije pronađen!");
            }

            // setiranje property-a

            dbv.Name = video.Name;
            dbv.Description = video.Description;
            dbv.StreamingUrl = video.StreamingUrl;
            dbv.GenreId = video.GenreId;
            dbv.ImageId = video.ImageId;
            dbv.TotalSeconds = video.TotalSeconds;

            // Dodaj oznake

            foreach (var tag in video.VideoTags)
            {
                var dbTag = _dbc.Tags.FirstOrDefault(t => t.Id == tag.TagId);

                if (dbTag != null)
                {
                    dbv.VideoTags.Add(new VideoTag
                    {
                        TagId = dbv.Id,
                        VideoId = dbv.Id
                    });
                }
            }

            _dbc.SaveChanges();

            var blv = _mpr.Map<BLVideo>(dbv);

            return blv;
        }

        // Obriši video
        public void DeleteVideo(int idVideo)
        {
            var t = _dbc.Videos.FirstOrDefault(x => x.Id == idVideo);
            if (t != null)
            {
                _dbc.Remove(t);
                _dbc.SaveChanges();
            }
        }
    }
}



