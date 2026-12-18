using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Repozitoriji
{
    public interface IVideoRepo
    {
        BLVideo GetVideoById(int id);
        IEnumerable<BLVideo> GetAllVideos();
        int GetVideoCount();
        IEnumerable<BLVideo> GetFilteredData(string term);
        IEnumerable<BLVideo> GetFilteredDataNameAndGenre(string name, string genre);
        IEnumerable<BLVideo> GetPagedDataJavni(int page, int size, string orderBy, string direction);
        IEnumerable<BLVideo> GetPagedDataAdministrator(int page, int size, string orderBy, string direction, IEnumerable<BLVideo> filteredVideos);
        public IEnumerable<string> GetVideoTagsByVideoId(int videoId);
        int GetTotalFilteredCount(string videoName, string videoGenre);

        BLVideo AddVideo(BLVideo video);
        BLVideo EditVideo(int idVideo, BLVideo video);
        void DeleteVideo(int idVideo);
    }
}
