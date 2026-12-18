using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Repozitoriji
{
    public interface IGenreRepo
    {
        IEnumerable<BLGenre> GetAllGenres();
        BLGenre GetGenreById(int idGebre);
        BLGenre AddGenre(BLGenre genre);
        BLGenre EditGenre(int idGenre, BLGenre blg);
        void DeleteGenre(int idGenre);
        int GetTotalCountOfGenre();
        IEnumerable<BLGenre> GetPagedData(int page, int size, string orderBy, string direction);
        IEnumerable<BLGenre> GetFilteredData(string filter);
    }
}
