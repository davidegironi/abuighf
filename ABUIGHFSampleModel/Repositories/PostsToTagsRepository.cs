using AB.Data.Model;
using System.Linq;
#if NETFRAMEWORK
using AB.UIGHFSample.Model.Entity;
#else
using AB.UIGHFSample.Model.Entity.Models;
#endif

namespace AB.UIGHFSample.Model
{
    public class PostsToTagsRepository : GenericDataRepository<poststotags, ABUIGHFSampleModel>
    {
        public PostsToTagsRepository() : base() { }

        public override bool CanAdd(ref string[] errors, params poststotags[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (poststotags item in items)
            {
                if (ret)
                {
                    if (Any(r => r.posts_id == item.posts_id && r.tags_id == item.tags_id))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Tag already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }
    }
}
