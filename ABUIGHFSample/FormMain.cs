using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AB.UI.GHF;
using AB.UIGHFSample.Model;

namespace AB.UIGHFSample
{
    public partial class FormMain : ABUIGHFFormMain
    {
        private ABUIGHFSampleModel samplemodel = null;

        public FormMain()
        {
            InitializeComponent();
            
            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        public override void AddLanguageComponents()
        {
            LanguageHelper.AddComponent(blogsToolStripMenuItem);
        }

        public override void SetAdditionalLanguage()
        {
            samplemodel = new ABUIGHFSampleModel(false, false, null, null, null, null, null, false);
            samplemodel.LanguageHelper.LoadFromFile(Program.uighfApplication.LanguageFilename);
            LanguageHelper.AddAdditionalLanguage(samplemodel.LanguageHelper.Get());
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            InitializeUserLoginToolStripStatusLabel(toolStripStatusLabel_userlogin);

            //load the entity framework
            samplemodel = new ABUIGHFSampleModel(false, false, null, null, null, null, null, false);
            samplemodel.Blogs.Find(-1);
        }

        private void minimizeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MinimizeAllForms(this);
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllForms(this);
        }
        
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication(this);
        }
        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            FormClosingHandler(sender, e);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayAbout();
        }
        
        private void blogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormBlogs));
        }

        private void postsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormPosts));
        }

        private void tagsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormTags));
        }
                                
    }
}
