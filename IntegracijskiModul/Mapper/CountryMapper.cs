using IntegracijskiModul.BLModels;
using IntegracijskiModul.Modeli;

namespace IntegracijskiModul.Mapper
{
    public static class CountryMapper
    {
        // Iz modela u BL model
        public static IEnumerable<BLCountry> FromModelToBLModel(IEnumerable<Country> mCountry)
            => mCountry.Select(m => FromModelToBLModel(m));

        private static BLCountry FromModelToBLModel(Country m)
        {
            return new BLCountry
            {
                Id = m.Id,
                Name = m.Name,
                Code = m.Code
            };
        }

        // obrnuto
        public static IEnumerable<Country> FromBLModelToModel(IEnumerable<BLCountry> blCountry)
            => blCountry.Select(c => FromBLModelToModel(c));

        private static Country FromBLModelToModel(BLCountry c)
        {
            return new Country
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code      
            };
        }
    }
}
