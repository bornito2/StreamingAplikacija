using IntegracijskiModul.BLModels;
using JavniModul.ViewModel;

namespace IntegracijskiModul.Mapper
{
    public static class ImageMapper
    {
        // Iz VMmodela u BL model
        public static IEnumerable<BLImage> FromVMModelToBLModel(IEnumerable<VMImage> mImage)
            => (IEnumerable<BLImage>)mImage.Select(i => FromVMModelToBLModel(i));

        public static BLImage FromVMModelToBLModel(VMImage mImage)
        {
            return new BLImage
            {
                Id = mImage.Id,
                Content = mImage.Content
            };
        }

        // obrnuto
        public static IEnumerable<VMImage> FromBLModelToVMModel(IEnumerable<BLImage> blImage)
            => (IEnumerable<VMImage>)blImage.Select(i => FromBLModelToVMModel(i));

        public static VMImage FromBLModelToVMModel(BLImage blImage)
        {
            return new VMImage
            {
                Id = blImage.Id,
                Content = blImage.Content
            };
        }
    }
}
