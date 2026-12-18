using IntegracijskiModul.BLModels;

namespace IntegracijskiModul.Repozitoriji
{
    public interface ITagRepo
    {
        IEnumerable<BLTag> GetAllTags();
        BLTag GetTagById(int id);
        BLTag AddTag(BLTag tag);
        BLTag EditTag(int idTag, BLTag tag);
        void DeleteTag(int idTag);
    }
}
