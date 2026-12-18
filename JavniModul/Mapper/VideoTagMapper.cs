using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class VideoTagMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLVideoTag> FromVMModelToBLModel(IEnumerable<VMVideoTag> mvt)
            => (IEnumerable<BLVideoTag>)mvt.Select(v => FromVMModelToBLModel(v));

        private static object FromVMModelToBLModel(VMVideoTag v)
        {
            return new BLVideoTag
            {
                Id = v.Id,
                TagId = v.TagId,
                VideoId = v.VideoId
            };
        }

        // obrnuto
        public static IEnumerable<VMVideoTag> FromVMModelToBLModel(IEnumerable<BLVideoTag> blvt)
            => (IEnumerable<VMVideoTag>)blvt.Select(v => FromVMModelToBLModel(v));

        private static object FromVMModelToBLModel(BLVideoTag v)
        {
            return new VMVideoTag
            {
                Id = v.Id,
                TagId = v.TagId,
                VideoId = v.VideoId
            };
        }
    }
}
