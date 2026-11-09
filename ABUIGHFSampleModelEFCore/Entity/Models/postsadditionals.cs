using System;
using System.Collections.Generic;

#nullable disable

namespace AB.UIGHFSample.Model.Entity.Models
{
    public partial class postsadditionals
    {
        public int posts_id { get; set; }
        public string postsadditionals_note { get; set; }

        public virtual posts posts { get; set; }
    }
}
