using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AB.Data.Model.Helpers;
using AB.UI.GHF;
using AB.UIGHFSample.Model;
using AB.UIGHFSample.Model.Entity;
using AB.UIGHFSample.Objects.View;

namespace AB.UIGHFSample
{
    public partial class FormBlogs : ABUIGHFForm
    {
        private ABUIGHFSampleModel samplemodel = null;

        private TabElement tabElement_tabBlogs = new TabElement();
        private TabElement tabElement_tabPostslist = new TabElement();
        private TabElement tabElement_tabPostslist_tabPosts = new TabElement(ABUIGHFApplication.ABUIGHFApplicationConfig.PermissionsLevel.FormTabButton);
        private TabElement tabElement_tabPostslist_tabCommentslist = new TabElement();
        private TabElement tabElement_tabPostslist_tabCommentslist_tabComments = new TabElement();
        private TabElement tabElement_tabPostslist_tabCommentslist_tabCommentsuseful = new TabElement();

        public FormBlogs()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;

            samplemodel = new ABUIGHFSampleModel(
                true,
                Program.uighfApplication.IsLoggerSQLEnabled,
                Program.uighfApplication.LoggerSQLConnectionString,
                Program.uighfApplication.UserLogin.Username,
                Program.uighfApplication.AppName,
                this.GetType().Name,
                Program.uighfApplication.LoggerSQLExpirationDays,
                Program.uighfApplication.LoggerSQLRecordsExpiresOnRemove);
            samplemodel.LanguageHelper.LoadFromFile(Program.uighfApplication.LanguageFilename);
        }

        /// <summary>
        /// Initialize TabElements
        /// </summary>
        protected override void InitializeTabElements()
        {
            //set sort on View bindingSource
            vBlogsBindingSource.Sort = "title";
            vPostsBindingSource.Sort = "title";
            vCommentsBindingSource.Sort = "text";
            vCommentsUsefulBindingSource.Sort = "points";

            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));
            
            //set Main BindingSource
            BindingSourceMain = vBlogsBindingSource;
            GetDataSourceMain = GetDataSource_main;

            //set Main TabControl
            TabControlMain = tabControl_main;

            //set Main Panels
            PanelFiltersMain = panel_filters;
            PanelListMain = panel_list;
            PanelsExtraMain = null;

            //commentsuseful Element
            tabElement_tabPostslist_tabCommentslist_tabCommentsuseful.TabPageElement = tabPage_tabPostslist_tabCommentslist_tabCommentsuseful;
            tabElement_tabPostslist_tabCommentslist_tabCommentsuseful.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelFilters = null,
                PanelList = panel_tabPostslist_tabCommentslist_tabCommentsuseful_list,
                
                PanelData = panel_tabPostslist_tabCommentslist_tabCommentsuseful_data,
                PanelActions = panel_tabPostslist_tabCommentslist_tabCommentsuseful_actions,
                PanelUpdates = panel_tabPostslist_tabCommentslist_tabCommentsuseful_updates,

                BindingSourceList = vCommentsUsefulBindingSource,
                GetDataSourceList = GetDataSourceList_tabPostslist_tabCommentsuseful,

                BindingSourceEdit = commentsusefulBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabPostslist_tabCommentslist_tabCommentsuseful,
                AfterSaveAction = AfterSaveAction_tabPostslist_tabCommentslist_tabCommentsuseful,

                AddButton = button_tabPostslist_tabCommentslist_tabCommentsuseful_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabPostslist_tabCommentslist_tabCommentsuseful_edit,
                RemoveButton = button_tabPostslist_tabCommentslist_tabCommentsuseful_delete,
                SaveButton = button_tabPostslist_tabCommentslist_tabCommentsuseful_save,
                CancelButton = button_tabPostslist_tabCommentslist_tabCommentsuseful_cancel,

                Add = Add_tabPostslist_tabCommentslist_tabCommentsuseful,
                Update = Update_tabPostslist_tabCommentslist_tabCommentsuseful,
                Remove = Remove_tabPostslist_tabCommentslist_tabCommentsuseful
            };
            tabElement_tabPostslist_tabCommentslist_tabCommentsuseful.ElementListItem.BindingSourceListChanged += tabPostslist_tabCommentslist_BindingSourceListChanged;
            tabElement_tabPostslist_tabCommentslist_tabCommentsuseful.ElementListItem.BindingSourceEditChanged += tabPostslist_tabCommentslist_BindingSourceEditChanged;

            //comments Element
            tabElement_tabPostslist_tabCommentslist_tabComments.TabPageElement = tabPage_tabPostslist_tabCommentslist_tabComments;
            tabElement_tabPostslist_tabCommentslist_tabComments.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabPostslist_tabCommentslist_tabComments_data,
                PanelActions = panel_tabPostslist_tabCommentslist_tabComments_actions,
                PanelUpdates = panel_tabPostslist_tabCommentslist_tabComments_updates,

                BindingSourceList = vCommentsBindingSource,
                GetDataSourceList = GetDataSourceList_tabPostslist_tabComments,

                BindingSourceEdit = commentsBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabPostslist_tabCommentslist_tabComments,
                AfterSaveAction = AfterSaveAction_tabPostslist_tabCommentslist_tabComments,

                AddButton = button_tabPostslist_tabCommentslist_tabComments_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabPostslist_tabCommentslist_tabComments_edit,
                RemoveButton = button_tabPostslist_tabCommentslist_tabComments_delete,
                SaveButton = button_tabPostslist_tabCommentslist_tabComments_save,
                CancelButton = button_tabPostslist_tabCommentslist_tabComments_cancel,

                Add = Add_tabPostslist_tabCommentslist_tabComments,
                Update = Update_tabPostslist_tabCommentslist_tabComments,
                Remove = Remove_tabPostslist_tabCommentslist_tabComments
            };

            //commentslist Element
            tabElement_tabPostslist_tabCommentslist.TabPageElement = tabPage_tabPostslist_tabCommentslist;
            tabElement_tabPostslist_tabCommentslist.ElementListTabs = new TabElement.TabElementListTabs()
            {
                PanelFilters = null,
                PanelList = panel_tabPostslist_tabCommentslist_list,
                PanelData = panel_tabPostslist_tabCommentslist_data,

                BindingSourceList = vCommentsBindingSource,
                GetDataSourceList = GetDataSourceList_tabPostslist_tabComments,

                TabControlElement = tabControl_tabPostslist_tabCommentslist,
                TabElements = new List<TabElement>()
                {
                    tabElement_tabPostslist_tabCommentslist_tabComments,
                    tabElement_tabPostslist_tabCommentslist_tabCommentsuseful
                }
            };

            //posts Element
            tabElement_tabPostslist_tabPosts.TabPageElement = tabPage_tabPostslist_tabPosts;
            tabElement_tabPostslist_tabPosts.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabPostslist_tabPosts_data,
                PanelActions = panel_tabPostslist_tabPosts_actions,
                PanelUpdates = panel_tabPostslist_tabPosts_updates,
                
                BindingSourceList = vPostsBindingSource,
                GetDataSourceList = GetDataSourceList_tabPosts,

                BindingSourceEdit = postsBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabPostslist_tabPosts,
                AfterSaveAction = AfterSaveAction_tabPostslist_tabPosts,

                AddButton = button_tabPostslist_tabPosts_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabPostslist_tabPosts_edit,
                RemoveButton = button_tabPostslist_tabPosts_delete,
                SaveButton = button_tabPostslist_tabPosts_save,
                CancelButton = button_tabPostslist_tabPosts_cancel,

                Add = Add_tabPostslist_tabPosts,
                Update = Update_tabPostslist_tabPosts,
                Remove = Remove_tabPostslist_tabPosts
            };

            //blogs Element
            tabElement_tabBlogs.TabPageElement = tabPage_tabBlogs;
            tabElement_tabBlogs.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabBlogs_data,
                PanelActions = panel_tabBlogs_actions,
                PanelUpdates = panel_tabBlogs_updates,

                BindingSourceList = vBlogsBindingSource,
                GetDataSourceList = GetDataSource_main,

                BindingSourceEdit = blogsBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabBlogs,
                AfterSaveAction = AfterSaveAction_tabBlogs,

                AddButton = button_tabBlogs_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabBlogs_edit,
                RemoveButton = button_tabBlogs_delete,
                SaveButton = button_tabBlogs_save,
                CancelButton = button_tabBlogs_cancel,

                Add = Add_tabBlogs,
                Update = Update_tabBlogs,
                Remove = Remove_tabBlogs
            };

            //postslist Element
            tabElement_tabPostslist.TabPageElement = tabPage_tabPostslist;
            tabElement_tabPostslist.ElementListTabs = new TabElement.TabElementListTabs()
            {
                PanelFilters = null,
                PanelList = panel_tabPostslist_list,
                PanelData = panel_tabPostslist_data,

                BindingSourceList = vPostsBindingSource,
                GetDataSourceList = GetDataSourceList_tabPosts,

                TabControlElement = tabControl_tabPostslist,
                TabElements = new List<TabElement>()
                {
                    tabElement_tabPostslist_tabPosts,
                    tabElement_tabPostslist_tabCommentslist                
                }
            };

            TabElements.Add(tabElement_tabBlogs);
            TabElements.Add(tabElement_tabPostslist);

            //add custom permissions
            customPermissionsSchema.Add(new AB.Permissions.ABPermissionsClient.PermissionsSchema.Permission(UIGHFApplication.AppName, this.GetType().Name, GetCustomPermissionName("ReloadView", tabElement_tabBlogs), ""));

            //add custom settings
            customSettingsSchema.Add(new AB.Settings.ABSettingsClient.SettingsSchema.Setting(UIGHFApplication.AppName, this.GetType().Name, "LastNote", "Last note inserted", "Change your last note"));
        }

        private void FormBlogs_Load(object sender, EventArgs e)
        {
            ReloadView();

            //load setting
            textBox_lastnote.Text = GetSetting("LastNote", true);
        }

        private void button_reloadview_Click(object sender, EventArgs e)
        {
            if (!CheckPermission(GetCustomPermissionName("ReloadView", tabElement_tabBlogs)))
                return;

            ReloadView();
        }

        private object GetDataSource_main()
        {
            IEnumerable<VBlogs> vBlogs =
                samplemodel.Blogs.List().Select(
                r => new VBlogs
                {
                    blogs_id = r.blogs_id,
                    title = r.blogs_title,
                    date = r.blogs_date
                }).ToList();

            return ABDataTableUtils.ToDataTable<VBlogs>(vBlogs);
        }
        
        private void textBox_lastnote_TextChanged(object sender, EventArgs e)
        {
            SetSetting("LastNote", textBox_lastnote.Text);
        }

        #region tabBlogs

        private object GetDataSourceEdit_tabBlogs()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<blogs, ABUIGHFSampleModel>(samplemodel.Blogs, vBlogsBindingSource, new string[] { "blogs_id" });
        }

        private void AfterSaveAction_tabBlogs(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<blogs, ABUIGHFSampleModel>(samplemodel.Blogs, item, vBlogsBindingSource);
        }

        private void button_tabBlogs_new_Click(object sender, EventArgs e)
        {
            if(!CheckButtonPermission(ButtonPermission.Add, tabElement_tabBlogs))
                return;

            if (AddClick(tabElement_tabBlogs))
            {
                blogs_dateDateTimePicker.Value = DateTime.Now;
            }
        }
        
        private void Add_tabBlogs(object item)
        {
            //also do log
            ABUIGHFData.Add<blogs, ABUIGHFSampleModel>(true, samplemodel.Blogs, item);
        }

        private void Update_tabBlogs(object item)
        {
            ABUIGHFData.Update<blogs, ABUIGHFSampleModel>(samplemodel.Blogs, item);
        }

        private void Remove_tabBlogs(object item)
        {
            ABUIGHFData.Remove<blogs, ABUIGHFSampleModel>(samplemodel.Blogs, item);
        }

        #endregion


        #region tabPosts

        private object GetDataSourceList_tabPosts()
        {
            object ret = null;

            int blogs_id = -1;

            if (vBlogsBindingSource.Current != null)
            {
                blogs_id = (((DataRowView)vBlogsBindingSource.Current).Row).Field<int>("blogs_id");
            }

            IEnumerable<VPosts> vPosts =
            samplemodel.Posts.List(r => r.blogs_id == blogs_id).Select(
            r => new VPosts
            {
                posts_id = r.posts_id,
                title = r.posts_title
            }).ToList();

            ret = ABDataTableUtils.ToDataTable<VPosts>(vPosts);

            return ret;
        }

        private object GetDataSourceEdit_tabPostslist_tabPosts()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<posts, ABUIGHFSampleModel>(samplemodel.Posts, vPostsBindingSource, new string[] { "posts_id" });
        }

        private void AfterSaveAction_tabPostslist_tabPosts(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<posts, ABUIGHFSampleModel>(samplemodel.Posts, item, vPostsBindingSource);
        }
        
        private void button_tabPostslist_tabPosts_new_Click(object sender, EventArgs e)
        {
            if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabPostslist_tabPosts))
                return;

            if (AddClick(tabElement_tabPostslist_tabPosts))
            {
                int blogs_id = (((DataRowView)vBlogsBindingSource.Current).Row).Field<int>("blogs_id");
                ((posts)postsBindingSource.Current).blogs_id = blogs_id;
            }
        }
        
        private void Add_tabPostslist_tabPosts(object item)
        {
            ABUIGHFData.Add<posts, ABUIGHFSampleModel>(samplemodel.Posts, item);
        }

        private void Update_tabPostslist_tabPosts(object item)
        {
            ABUIGHFData.Update<posts, ABUIGHFSampleModel>(samplemodel.Posts, item);
        }

        private void Remove_tabPostslist_tabPosts(object item)
        {
            ABUIGHFData.Remove<posts, ABUIGHFSampleModel>(samplemodel.Posts, item);
        }

        #endregion


        #region tabPosts tabComments

        private object GetDataSourceList_tabPostslist_tabComments()
        {
            object ret = null;

            int posts_id = -1;

            if (vPostsBindingSource.Current != null)
            {
                posts_id = (((DataRowView)vPostsBindingSource.Current).Row).Field<int>("posts_id");
            }

            IEnumerable<VComments> vComments =
            samplemodel.Comments.List(r => r.posts_id == posts_id).Select(
            r => new VComments
            {
                comments_id = r.comments_id,
                text = r.comments_text
            }).ToList();

            ret = ABDataTableUtils.ToDataTable<VComments>(vComments);

            return ret;
        }

        private object GetDataSourceEdit_tabPostslist_tabCommentslist_tabComments()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<comments, ABUIGHFSampleModel>(samplemodel.Comments, vCommentsBindingSource, new string[] { "comments_id" });
        }

        private void AfterSaveAction_tabPostslist_tabCommentslist_tabComments(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<comments, ABUIGHFSampleModel>(samplemodel.Comments, item, vCommentsBindingSource);
        }

        private void button_tabPostslist_tabCommentslist_tabComments_new_Click(object sender, EventArgs e)
        {
            if (vPostsBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabPostslist_tabCommentslist_tabComments))
                    return;

                if (AddClick(tabElement_tabPostslist_tabCommentslist_tabComments))
                {
                    int posts_id = (((DataRowView)vPostsBindingSource.Current).Row).Field<int>("posts_id");
                    ((comments)commentsBindingSource.Current).posts_id = posts_id;
                }
            }
        }

        private void Add_tabPostslist_tabCommentslist_tabComments(object item)
        {
            ABUIGHFData.Add<comments, ABUIGHFSampleModel>(samplemodel.Comments, item);
        }

        private void Update_tabPostslist_tabCommentslist_tabComments(object item)
        {
            ABUIGHFData.Update<comments, ABUIGHFSampleModel>(samplemodel.Comments, item);
        }

        private void Remove_tabPostslist_tabCommentslist_tabComments(object item)
        {
            ABUIGHFData.Remove<comments, ABUIGHFSampleModel>(samplemodel.Comments, item);
        }

        #endregion


        #region tabPosts tabComments tabCommentsuseful

        private object GetDataSourceList_tabPostslist_tabCommentsuseful()
        {
            object ret = null;

            int comments_id = -1;
            if (vCommentsBindingSource.Current != null)
            {
                comments_id = (((DataRowView)vCommentsBindingSource.Current).Row).Field<int>("comments_id");
            }

            IEnumerable<VCommentsUseful> vCommentsUseful =
            samplemodel.CommentsUseful.List(r => r.comments_id == comments_id).Select(
            r => new VCommentsUseful
            {
                commentsuseful_id = r.commentsuseful_id,
                comments_id = r.comments_id,
                points = r.commentsuseful_points
            }).ToList();

            ret = ABDataTableUtils.ToDataTable<VCommentsUseful>(vCommentsUseful);

            return ret;
        }

        private object GetDataSourceEdit_tabPostslist_tabCommentslist_tabCommentsuseful()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<commentsuseful, ABUIGHFSampleModel>(samplemodel.CommentsUseful, vCommentsUsefulBindingSource, new string[] { "commentsuseful_id" });
        }

        private void AfterSaveAction_tabPostslist_tabCommentslist_tabCommentsuseful(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<commentsuseful, ABUIGHFSampleModel>(samplemodel.CommentsUseful, item, vCommentsUsefulBindingSource);
        }

        private void button_tabPostslist_tabCommentslist_tabCommentsuseful_new_Click(object sender, EventArgs e)
        {
            if (vCommentsBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabPostslist_tabCommentslist_tabCommentsuseful))
                    return;

                if (AddClick(tabElement_tabPostslist_tabCommentslist_tabCommentsuseful))
                {
                    int comments_id = (((DataRowView)vCommentsBindingSource.Current).Row).Field<int>("comments_id");
                    ((commentsuseful)commentsusefulBindingSource.Current).comments_id = comments_id;
                }
            }
        }
        
        private void Add_tabPostslist_tabCommentslist_tabCommentsuseful(object item)
        {
            ABUIGHFData.Add<commentsuseful, ABUIGHFSampleModel>(samplemodel.CommentsUseful, item);
        }

        private void Update_tabPostslist_tabCommentslist_tabCommentsuseful(object item)
        {
            ABUIGHFData.Update<commentsuseful, ABUIGHFSampleModel>(samplemodel.CommentsUseful, item);
        }

        private void Remove_tabPostslist_tabCommentslist_tabCommentsuseful(object item)
        {
            ABUIGHFData.Remove<commentsuseful, ABUIGHFSampleModel>(samplemodel.CommentsUseful, item);
        }

        void tabPostslist_tabCommentslist_BindingSourceListChanged(object sender, EventArgs e)
        {
            vCommentsUsefulBindingSource_CurrentChanged(sender, e);
        }

        void tabPostslist_tabCommentslist_BindingSourceEditChanged(object sender, EventArgs e)
        {
            commentsusefulBindingSource_CurrentChanged(sender, e);
        }

        private void vCommentsUsefulBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            Console.WriteLine("vCommentsUsefulBindingSource changed");
        }

        private void commentsusefulBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            Console.WriteLine("commentsusefulBindingSource changed");
        }

        #endregion
        
    }
}
