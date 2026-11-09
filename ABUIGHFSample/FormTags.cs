using AB.Data.Model.Helpers;
using AB.UI.GHF;
using AB.UIGHFSample.Model;
#if NETFRAMEWORK
using AB.UIGHFSample.Model.Entity;
#else
using AB.UIGHFSample.Model.Entity.Models;
using AB.UIGHFSample.Model.Entity.Context;
#endif
using AB.UIGHFSample.Objects.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AB.UIGHFSample
{
    public partial class FormTags : ABUIGHFForm
    {
        private ABUIGHFSampleModel samplemodel = null;

        private TabElement tabElement_tabTags = new TabElement();

        private bool _debug = true;

        public FormTags()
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
            vTagsBindingSource.Sort = "name";

            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));

            //set Main BindingSource
            BindingSourceMain = vTagsBindingSource;
            GetDataSourceMain = GetDataSource_main;

            //set Main TabControl
            TabControlMain = tabControl_main;

            //set Main Panels
            PanelFiltersMain = null;
            PanelListMain = panel_list;
            PanelsExtraMain = null;

            //set tabTags
            tabElement_tabTags = new TabElement()
            {
                TabPageElement = tabPage_tabTags,
                ElementItem = new TabElement.TabElementItem()
                {
                    PanelData = panel_tabTags_data,
                    PanelActions = panel_tabTags_actions,
                    PanelUpdates = panel_tabTags_updates,

                    ParentBindingSourceList = vTagsBindingSource,
                    GetParentDataSourceList = GetDataSource_main,

                    BindingSourceEdit = tagsBindingSource,
                    GetDataSourceEdit = GetDataSourceEdit_tabTags,
                    AfterSaveAction = AfterSaveAction_tabTags,

                    AddButton = button_tabTags_new,
                    UpdateButton = button_tabTags_edit,
                    RemoveButton = button_tabTags_delete,
                    SaveButton = button_tabTags_save,
                    CancelButton = button_tabTags_cancel,

                    Add = Add_tabTags,
                    Update = Update_tabTags,
                    Remove = Remove_tabTags
                }
            };

            //set Elements
            TabElements.Add(tabElement_tabTags);
        }

        private void FormTags_Load(object sender, EventArgs e)
        {
            ReloadView();
        }

        private object GetDataSource_main()
        {
            if (_debug)
                Console.WriteLine("GetDataSource_main");

            IEnumerable<VTags> vTags =
                samplemodel.Tags.List().Select(
                r => new VTags
                {
                    tags_id = r.tags_id,
                    name = r.tags_name
                }).ToList();

            return ABDataTableUtils.ToDataTable<VTags>(vTags);
        }

        #region tabTags

        private object GetDataSourceEdit_tabTags()
        {
            if (_debug)
                Console.WriteLine("GetDataSourceEdit_tabTags");

            return ABUIGHFData.LoadEntityFromCurrentBindingSource<tags, ABUIGHFSampleModel>(samplemodel.Tags, vTagsBindingSource, new string[] { "tags_id" });
        }

        private void AfterSaveAction_tabTags(object item)
        {
            if (_debug)
                Console.WriteLine("AfterSaveAction_tabTags");

            ABUIGHFData.SetBindingSourcePosition<tags, ABUIGHFSampleModel>(samplemodel.Tags, item, vTagsBindingSource);
        }

        private void Add_tabTags(object item)
        {
            if (_debug)
                Console.WriteLine("Add_tabTags");

            ABUIGHFData.Add<tags, ABUIGHFSampleModel>(samplemodel.Tags, item);
        }

        private void Update_tabTags(object item)
        {
            if (_debug)
                Console.WriteLine("Update_tabTags");

            ABUIGHFData.Update<tags, ABUIGHFSampleModel>(samplemodel.Tags, item);
        }

        private void Remove_tabTags(object item)
        {
            if (_debug)
                Console.WriteLine("Remove_tabTags");

            ABUIGHFData.Remove<tags, ABUIGHFSampleModel>(samplemodel.Tags, item);
        }

        #endregion

    }
}
