using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;

namespace IntegracijskiModul.Repozitoriji
{
    public class ImageRepo : IImageRepo
    {
        private readonly DatabaseContext _dbc;
        private readonly IMapper _mpr;

        public ImageRepo(DatabaseContext dbc, IMapper mpr)
        {
            _dbc = dbc;
            _mpr = mpr;
        }

        // Dohvati po id-u
        public BLImage GetImageById(int idImage)
        {
            var dbi = _dbc.Images.FirstOrDefault(i => i.Id == idImage);

            if (dbi == null)
            {
                throw new InvalidOperationException($"Nije pronađena slika za id:{idImage}!");
            }

            //var bli = ImageMapper.FromModelToBLModel(dbi);

            var bli = _mpr.Map<BLImage>(dbi);

            return bli;
        }

        // Dohvati sve
        public IEnumerable<BLImage> GetAllImages()
        {
            var dbi = _dbc.Images;

            //var bli = ImageMapper.FromModelToBLModel(dbi);

            var bli = _mpr.Map<IEnumerable<BLImage>>(dbi);

            return bli;
        }

        // Dodaj novu sliku
        public BLImage AddImage(BLImage img)
        {
            //var dbn = ImageMapper.FromBLModelToModel((IEnumerable<BLImage>)image);

            var dbi = _mpr.Map<Image>(img);

            _dbc.Images.Add(dbi);

            _dbc.SaveChanges();

            return _mpr.Map<BLImage>(dbi);
        }

        // Uredi 
        public BLImage EditImage(int idImage, BLImage img)
        {
            var dbi = _dbc.Images.FirstOrDefault(n => n.Id == idImage);

            if (dbi == null)
            {
                throw new InvalidOperationException($"Nije pronađena slika za id:{idImage}!");
            }

            dbi.Content = img.Content;

            _dbc.SaveChanges();

            //var bli = ImageMapper.FromModelToBLModel((IEnumerable<Image>)dbn);

            return _mpr.Map<BLImage>(dbi);
        }

        // Obriši sliku
        public void DeleteImage(int idImage)
        {
            var t = _dbc.Images.FirstOrDefault(n => n.Id == idImage);
            if (t != null)
            {
                _dbc.Remove(t);
                _dbc.SaveChanges();
            }
            else
            {
                throw new InvalidOperationException($"Nije pronađena slika za id:{idImage}!");
            }
        }

    }
}
