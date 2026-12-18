using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class GenreMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLGenre> FromVMModelToBLModel(IEnumerable<VMGenre> mGenre)
            => (IEnumerable<BLGenre>)mGenre.Select(g => FromVMModelToBLModel(g));

        private static object FromVMModelToBLModel(VMGenre g)
        {
            return new BLGenre
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description
            };
        }

        // obrnuto
        public static IEnumerable<VMGenre> FromBLModelToVMModel(IEnumerable<BLGenre> blGenre)
            => (IEnumerable<VMGenre>)blGenre.Select(g => FromBLModelToVMModel(g));

        private static object FromBLModelToVMModel(BLGenre g)
        {
            return new VMGenre
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description
            };
        }
    }
}
