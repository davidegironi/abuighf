using System.Linq;
using System.Collections.Generic;
using AB.Data.Model;
using AB.UIGHFSample.Model.Entity;
using System;

namespace AB.UIGHFSample.Model
{
    public class BlogsRepository : GenericDataLoggedRepository<blogs, ABUIGHFSampleModel>
    {
        public BlogsRepository() : base() { }

        public override bool CanAdd(ref string[] errors, params blogs[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (blogs item in items)
            {
                if(String.IsNullOrEmpty(item.blogs_title))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Blog title can not be null or empty." }).ToArray();
                }

                if (ret)
                {
                    if (List(r => r.blogs_title == item.blogs_title).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Blog already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }

        public override bool CanUpdate(ref string[] errors, params blogs[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (blogs item in items)
            {
                if (String.IsNullOrEmpty(item.blogs_title))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Blog title can not be null or empty." }).ToArray();
                }

                ////disable to test stacktracer
                //if (ret)
                //{
                //    if (List(r => r.blogs_id != item.blogs_id && r.blogs_title == item.blogs_title).Count() > 0)
                //    {
                //        ret = false;
                //        errors = errors.Concat(new string[] { "Blog already inserted." }).ToArray();
                //    }
                //}

                if (!ret)
                    break;
            }

            return ret;
        }
    }
}
