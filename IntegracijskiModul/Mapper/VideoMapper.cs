using IntegracijskiModul.BLModels;
using IntegracijskiModul.Modeli;

namespace IntegracijskiModul.Mapper
{
    public static class VideoMapper
    {
        // Iz modela u BL model
        public static IEnumerable<BLVideo> FromModelToBLModel(IEnumerable<Video> mv)
            => mv.Select(v => FromModelToBLModel(v));

        private static BLVideo FromModelToBLModel(Video v)
        {
            if (v == null)
            {
                throw new ArgumentNullException("Video nije pronađen!");
            }
            else
            {
                try
                {
                    return new BLVideo // tagovi + image + genre
                    {
                        Id = v.Id,
                        Name = v.Name,
                        Description = v.Description,
                        ImageId = v.ImageId,
                        TotalSeconds = v.TotalSeconds,
                        StreamingUrl = v.StreamingUrl,
                        GenreId = v.GenreId,
                        CreatedAt = v.CreatedAt
                    };
                }
                catch
                {
                    throw new ArgumentNullException("Video nije pronađen!");
                }

            }
        }

        // obrnuto
        public static IEnumerable<Video> FromBLModelToModel(IEnumerable<BLVideo> blv)
            => blv.Select(v => FromBLModelToModel(v));

        private static Video FromBLModelToModel(BLVideo v)
        {
            if (v == null)
            {
                throw new ArgumentNullException("Video nije pronađen!");
            }
            else
            {
                return new Video // tagovi + image + genre
                {
                    Id = v.Id,
                    Name = v.Name,
                    Description = v.Description,
                    ImageId = v.ImageId,
                    TotalSeconds = v.TotalSeconds,
                    StreamingUrl = v.StreamingUrl,
                    GenreId = v.GenreId,
                    CreatedAt = v.CreatedAt
                };
            }
        }
    }
}
