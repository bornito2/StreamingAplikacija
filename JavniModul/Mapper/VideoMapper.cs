using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class VideoMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLVideo> FromVMModelToBLModel(IEnumerable<VMVideo> mv)
            => (IEnumerable<BLVideo>)mv.Select(v => FromVMModelToBLModel(v));

        private static object FromVMModelToBLModel(VMVideo v)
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
        public static IEnumerable<VMVideo> FromVMModelToBLModel(IEnumerable<BLVideo> blv)
            => (IEnumerable<VMVideo>)blv.Select(v => FromVMModelToBLModel(v));

        private static object FromVMModelToBLModel(BLVideo v)
        {
            if (v == null)
            {
                throw new ArgumentNullException("Video nije pronađen!");
            }
            else
            {
                return new VMVideo // tagovi + image + genre
                {
                    Id = v.Id,
                    Name = v.Name,
                    Description = v.Description,
                    ImageId = (int)v.ImageId,
                    TotalSeconds = v.TotalSeconds,
                    StreamingUrl = v.StreamingUrl,
                    GenreId = v.GenreId,
                    CreatedAt = v.CreatedAt
                };
            }
        }
    }
}
