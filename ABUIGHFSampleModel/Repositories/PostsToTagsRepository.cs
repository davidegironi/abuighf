using System.Linq;
using System.Collections.Generic;
using AB.Data.Model;
using AB.UIGHFSample.Model.Entity;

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
                    if (List(r => r.posts_id == item.posts_id && r.tags_id == item.tags_id).Count() > 0)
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
