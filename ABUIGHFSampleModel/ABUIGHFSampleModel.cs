#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AB.Data.Model;
using AB.UIGHFSample.Model.Entity;

namespace AB.UIGHFSample.Model
{
    public class ABUIGHFSampleModel : GenericDataLoggedModel
    {
        // Logged Repositories
        public BlogsRepository Blogs { get; private set; }

        // Repositories
        public CommentsRepository Comments { get; private set; }
        public CommentsUsefulRepository CommentsUseful { get; private set; }
        public PostsRepository Posts { get; private set; }
        public PostsAdditionalsRepository PostsAdditionals { get; private set; }
        public PostsToTagsRepository PostsToTags { get; private set; }
        public TagsRepository Tags { get; private set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="exprirationdays"></param>
        /// <param name="loggedrecordsexpiresonremove"></param>
        public ABUIGHFSampleModel(bool loadExtCalls, bool loggerEnabled, string loggerSQLConnectionString, string username, string application, string module, Nullable<int> exprirationdays, bool loggedrecordsexpiresonremove)
            : base()
        {
            Type contextType = typeof(abuighftestEntities);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters, loggerEnabled, loggerSQLConnectionString, username, application, module, exprirationdays, loggedrecordsexpiresonremove);
        }
    }
}
