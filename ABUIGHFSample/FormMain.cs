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

namespace AB.UIGHFSample
{
    public partial class FormMain : ABUIGHFFormMain
    {
        public FormMain()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            InitializeUserLoginToolStripStatusLabel(toolStripStatusLabel_userlogin);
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
