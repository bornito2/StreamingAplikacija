using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;

namespace IntegracijskiModul.Repozitoriji
{
    public class CountryRepo : ICountryRepo
    {
        private readonly DatabaseContext _dbc;

        public CountryRepo(DatabaseContext dbc)
        {
            _dbc = dbc;
        }

        public BLCountry AddCountry(BLCountry country)
        {
            var blc = CountryMapper.FromBLModelToModel((IEnumerable<BLCountry>)country);

            _dbc.Countries.Add((Country)blc);

            _dbc.SaveChanges();

            return country;
        }

        public void DeleteCountry(int idCountry)
        {
            var dbc = _dbc.Countries.FirstOrDefault(c => c.Id == idCountry);

            if (dbc == null)
            {
                throw new InvalidOperationException($"Nema države za id:{idCountry}");
            }

            _dbc.Countries.Remove(dbc);

            _dbc.SaveChanges();
        }

        public BLCountry UpdateCountry(int idCountry, BLCountry country)
        {
            var dbc = _dbc.Countries.FirstOrDefault(c => c.Id == idCountry);

            if (dbc == null)
            {
                throw new InvalidOperationException($"Nema države za id:{idCountry}");
            }

            dbc.Code = country.Code;
            dbc.Name = country.Name;

            _dbc.Update(dbc); // update
            _dbc.SaveChanges();

            var blc = CountryMapper.FromModelToBLModel((IEnumerable<Country>)dbc);

            return (BLCountry)blc;
        }

        IEnumerable<BLCountry> ICountryRepo.GetAllCountries()
        {
            var dbc = _dbc.Countries;

            if (dbc == null)
            {
                throw new InvalidOperationException($"Nema unešenih država!");
            }

            return CountryMapper.FromModelToBLModel(dbc);
        }

        BLCountry ICountryRepo.GetCountryById(int idCountry)
        {
            var dbc = _dbc.Countries.FirstOrDefault(c => c.Id == idCountry);

            if (dbc == null)
            {
                throw new InvalidOperationException($"Nema države za id:{idCountry}");
            }

            var blc = CountryMapper.FromModelToBLModel((IEnumerable<Country>)dbc);

            return (BLCountry)blc;
        }


    }
}
