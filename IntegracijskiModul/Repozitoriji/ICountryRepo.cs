using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Repozitoriji
{
    public interface ICountryRepo
    {
        IEnumerable<BLCountry> GetAllCountries();
        BLCountry GetCountryById(int id);
        BLCountry AddCountry(BLCountry country);
        BLCountry UpdateCountry(int id, BLCountry country);
        void DeleteCountry(int id);
    }
}
