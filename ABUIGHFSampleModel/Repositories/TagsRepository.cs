using AB.Data.Model;
#if NETFRAMEWORK
using AB.UIGHFSample.Model.Entity;
#else
using AB.UIGHFSample.Model.Entity.Models;
#endif

namespace AB.UIGHFSample.Model
{
    public class TagsRepository : GenericDataRepository<tags, ABUIGHFSampleModel>
    {
        public TagsRepository() : base() { }
    }
}
