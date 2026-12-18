using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class CountryMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLCountry> FromVMModelToBLModel(IEnumerable<VMCountry> mCountry)
            => (IEnumerable<BLCountry>)mCountry.Select(m => FromVMModelToBLModel(m));

        private static object FromVMModelToBLModel(VMCountry m)
        {
            return new BLCountry
            {
                Id = m.Id,
                Name = m.Name,
                Code = m.Code
            };
        }

        // obrnuto
        public static IEnumerable<VMCountry> FromBLModelToVMModel(IEnumerable<BLCountry> blCountry)
            => (IEnumerable<VMCountry>)blCountry.Select(c => FromBLModelToVMModel(c));

        private static object FromBLModelToVMModel(BLCountry c)
        {
            return new VMCountry
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code      
            };
        }
    }
}
