using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;

namespace IntegracijskiModul.Repozitoriji
{

    public class TagRepo : ITagRepo
    {
        private readonly DatabaseContext _dbc;
        private readonly IMapper _mpr;

        public TagRepo(DatabaseContext dbc, IMapper mpr)
        {
            _dbc = dbc;
            _mpr = mpr;
        }

        // Dohvati oznaku po id-u
        public BLTag GetTagById(int idTag)
        {
            var t = _dbc.Tags.FirstOrDefault(x => x.Id == idTag);

            if (t == null)
            {
                throw new InvalidOperationException($"Nije pronađena oznaka za id:{idTag}");
            }

            var bln = _mpr.Map<BLTag>(t);

            //var bln = NotificationMapper.FromModelToBLModel((IEnumerable<Notification>)dbn);

            //return (BLNotification)bln;

            return bln;
        }

        // Dohvati sve oznake
        public IEnumerable<BLTag> GetAllTags()
        {
            var t = _dbc.Tags;
            var blt = _mpr.Map<IEnumerable<BLTag>>(t);

            return blt;
        }

        // Dodaj novu oznaku
        public BLTag AddTag(BLTag t)
        {
            //var dbt= TagMapper.FromBLModelToModel((IEnumerable<BLTag>)tag);

            var dbt = _mpr.Map<Tag>(t);

            _dbc.Tags.Add(dbt);

            _dbc.SaveChanges();

            var blt = _mpr.Map<BLTag>(dbt);

            return blt;
        }

        // Uredi oznaku
        public BLTag EditTag(int idTag, BLTag blt)
        {
            var dbt = _dbc.Tags.FirstOrDefault(x => x.Id == idTag);

            if (dbt == null)
            {
                throw new InvalidOperationException($"Nije pronađena oznaka za id:{idTag}");
            }

            //t.Name = tag.Name;

            _mpr.Map(blt, dbt);

            _dbc.SaveChanges();

            var bltg = _mpr.Map<BLTag>(dbt);

            return bltg;
        }

        // Obriši
        public void DeleteTag(int idTag)
        {
            var t = _dbc.Tags.FirstOrDefault(x => x.Id == idTag);

            if (t == null)
            {
                throw new InvalidOperationException($"Nije pronađena notifikacija za id:{idTag}");
            }

            _dbc.Tags.Remove(t);

            _dbc.SaveChanges();
        }
    }
}
