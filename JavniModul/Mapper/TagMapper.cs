using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class TagMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLTag> FromVMModelToBLModel(IEnumerable<VMTag> mt)
            => (IEnumerable<BLTag>)mt.Select(t => FromVMModelToBLModel(t));

        private static object FromVMModelToBLModel(VMTag t)
        {
            return new BLTag
            {
                Id = t.Id,
                Name = t.Name
            };
        }

        // obrnuto
        public static IEnumerable<VMTag> FromBLModelToVMModel(IEnumerable<BLTag> blt)
            => (IEnumerable<VMTag>)blt.Select(t => FromBLModelToVMModel(t));

        private static object FromBLModelToVMModel(BLTag t)
        {
            return new VMTag
            {
                Id = t.Id,
                Name = t.Name
            };
        }
    }
}
