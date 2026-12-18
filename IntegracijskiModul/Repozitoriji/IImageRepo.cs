using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Repozitoriji
{
    public interface IImageRepo
    {
        IEnumerable<BLImage> GetAllImages();
        BLImage GetImageById(int idImage);
        BLImage AddImage(BLImage image);
        BLImage EditImage(int idImage, BLImage image);
        void DeleteImage(int idImage);
    }
}
