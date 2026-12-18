using IntegracijskiModul.BLModels;
using IntegracijskiModul.Modeli;

namespace IntegracijskiModul.Mapper
{
    public static class TagMapper
    {
        // Iz modela u BL model
        public static IEnumerable<BLTag> FromModelToBLModel(IEnumerable<Tag> mt)
            => mt.Select(t => FromModelToBLModel(t));

        private static BLTag FromModelToBLModel(Tag t)
        {
            return new BLTag
            {
                Id = t.Id,
                Name = t.Name
            };
        }

        // obrnuto
        public static IEnumerable<Tag> FromBLModelToModel(IEnumerable<BLTag> blt)
            => blt.Select(t => FromBLModelToModel(t));

        private static Tag FromBLModelToModel(BLTag t)
        {
            return new Tag
            {
                Id = t.Id,
                Name = t.Name
            };
        }
    }
}
