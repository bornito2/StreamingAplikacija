using IntegracijskiModul.BLModels;
using IntegracijskiModul.Mapper;
using IntegracijskiModul.Modeli;
using IntegracijskiModul.Models;
using AutoMapper;

namespace IntegracijskiModul.Repozitoriji
{

    public class GenreRepo : IGenreRepo
    {
        private readonly DatabaseContext _dbc;
        private readonly IMapper _mpr; 

        public GenreRepo(DatabaseContext dbc, IMapper mpr)
        {
            _dbc = dbc;
            _mpr = mpr;
        }

        // Dohvati po id-u
        BLGenre IGenreRepo.GetGenreById(int idGenre)
        {
            var dbg = _dbc.Genres.FirstOrDefault(g => g.Id == idGenre);

            var blg = _mpr.Map<BLGenre>(dbg);

            return blg;
        }

        // Dohvati sve
        public IEnumerable<BLGenre> GetAllGenres()
        {
            var dbg = _dbc.Genres;

            //var blg = GenreMapper.FromModelToBLModel(dbg);

            var blg = _mpr.Map<IEnumerable<BLGenre>>(dbg);

            return blg;
        }

        // Dohvati filtrirano

        public IEnumerable<BLGenre> GetFilteredData(string filter)
        {
            var dbg = _dbc.Genres.Where(x => x.Name.Contains(filter));

            var blg = _mpr.Map<IEnumerable<BLGenre>>(dbg);

            return blg;
        }

        // Dohvati broj žanrova
        public int GetTotalCountOfGenre()
        {
            var dbc = _dbc.Genres.Count();

            return dbc;
        }

        // Dodaj žanr

        public BLGenre AddGenre(BLGenre blg)
        {
            //var dbg = GenreMapper.FromBLModelToModel((IEnumerable<BLGenre>)blg);

            //_dbc.Genres.Add((Modeli.Genre)dbg);

            //_dbc.SaveChanges();

            //return g;

            var dbg = _mpr.Map<Genre>(blg);

            _dbc.Genres.Add(dbg);

            _dbc.SaveChanges();

            return _mpr.Map<BLGenre>(dbg);
        }

        // Obriši žanr

        public void DeleteGenre(int idGenre)
        {
            using (var transaction = _dbc.Database.BeginTransaction()) // transakcija zbog dependency-a
            {
                try
                {
                    var dbGenre = _dbc.Genres.FirstOrDefault(s => s.Id == idGenre);

                    if (dbGenre == null)
                    {
                        throw new InvalidOperationException($"Nije pronađen žanr za id:{idGenre}");
                    }

                    var videos = _dbc.Videos.Where(v => v.GenreId == idGenre); // svi videi tog žanra

                    _dbc.Videos.RemoveRange(videos); // obriši ih

                    _dbc.SaveChanges();

                    _dbc.Genres.Remove(dbGenre); // I na kraju obriši taj žanr

                    _dbc.SaveChanges();

                    transaction.Commit(); // commit transakciju
                }
                catch (Exception)
                {
                    transaction.Rollback(); // ako ne uspije rollback

                    throw new InvalidOperationException($"Brisanje neuspješno!");
                }
            }

        }

        // Uredi žanr

        public BLGenre EditGenre(int idGenre, BLGenre blg)
        {
            var dbg = _dbc.Genres.FirstOrDefault(g => g.Id == idGenre);

            if (dbg == null)
            {
                throw new InvalidOperationException($"Nije pronađen žanr za id:{idGenre}");
            }

            //var blg = GenreMapper.FromModelToBLModel((IEnumerable<Genre>)d);

            //try
            //{
            //    d.Name = bg.Name;
            //    d.Description = bg.Description;

            //    _dbc.SaveChanges();

            //    return bg;
            //}
            //catch
            //{
            //    throw new ArgumentNullException("Taj žanr ne postoji!");
            //}

            _mpr.Map(blg, dbg);

            _dbc.SaveChanges();

            var edited = _mpr.Map<BLGenre>(dbg);

            return edited;

        }

        IEnumerable<BLGenre> IGenreRepo.GetPagedData(int page, int size, string orderBy, string direction)
        {
            IEnumerable<Genre> dbg = _dbc.Genres.AsEnumerable(); // cast

            // order id + naziv + desc

            if (string.Compare(orderBy, "id", true) == 0)
            {
                dbg = dbg.OrderBy(x => x.Id);
            }

            else if (string.Compare(orderBy, "name", true) == 0)
            {
                dbg = dbg.OrderBy(x => x.Name); 
            }

            else
            {
                dbg = dbg.OrderBy(x => x.Id); // default order po id-u
            }

            if (string.Compare(direction, "desc", true) == 0) 
            {
                dbg = dbg.Reverse(); // desc
            }

            dbg = dbg.Skip(page * size).Take(size); // paging

            return _mpr.Map<IEnumerable<BLGenre>>(dbg);
        }
    }
}
