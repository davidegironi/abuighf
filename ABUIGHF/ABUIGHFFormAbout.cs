#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Drawing;
using System.Windows.Forms;

namespace AB.UI.GHF
{
    public partial class ABUIGHFFormAbout : Form
    {
        private string appProduct;
        private string appVersion;
        private string appCompany;
        private string appCopyright;
        private string appWeblink;
        private string licenseOwner;

        /// <summary>
        /// Form language
        /// </summary>
        public ABUIGHFLanguageBase languageBase = new ABUIGHFLanguageBase();

        /// <summary>
        /// Initialize the About Form
        /// </summary>
        /// <param name="appProduct"></param>
        /// <param name="appVersion"></param>
        /// <param name="appCompany"></param>
        /// <param name="appCopyright"></param>
        /// <param name="appWeblink"></param>
        /// <param name="licenseOwner"></param>
        /// <param name="logo"></param>
        /// <param name="language"></param>
        public ABUIGHFFormAbout(string appProduct, string appVersion, string appCompany, string appCopyright, string appWeblink, string licenseOwner, Image logo, ABUIGHFLanguageBase language)
        {
            InitializeComponent();

            this.appProduct = appProduct.Trim();
            this.appVersion = appVersion.Trim();
            this.appCompany = appCompany.Trim();
            this.appCopyright = appCopyright.Trim();
            this.appWeblink = appWeblink.Trim();
            this.licenseOwner = licenseOwner;

            if (logo != null)
                pictureBox_logoimg.Image = logo;

            if (language != null)
                languageBase = language;
            else
                languageBase = new ABUIGHFLanguageBase();
        }

        /// <summary>
        /// Initialize the About Form
        /// </summary>
        /// <param name="appProduct"></param>
        /// <param name="appVersion"></param>
        /// <param name="appCompany"></param>
        /// <param name="appCopyright"></param>
        /// <param name="appWeblink"></param>
        /// <param name="logo"></param>
        public ABUIGHFFormAbout(string appProduct, string appVersion, string appCompany, string appCopyright, string appWeblink, string licenseOwner, Image logo)
            : this(appProduct, appVersion, appCompany, appCopyright, appWeblink, licenseOwner, logo, null)
        { }

        /// <summary>
        /// Initialize the About Form
        /// </summary>
        /// <param name="appProduct"></param>
        /// <param name="appVersion"></param>
        /// <param name="appCompany"></param>
        /// <param name="appCopyright"></param>
        /// <param name="appWeblink"></param>
        /// <param name="licenseOwner"></param>
        public ABUIGHFFormAbout(string appProduct, string appVersion, string appCompany, string appCopyright, string appWeblink, string licenseOwner)
            : this(appProduct, appVersion, appCompany, appCopyright, appWeblink, licenseOwner, null)
        { }

        /// <summary>
        /// About form loader
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormAbout_Load(object sender, EventArgs e)
        {
            try
            {
                appCopyright = appCopyright + (appCopyright[appCopyright.Length - 1].ToString() != "." ? "." : "") + " All rights reserved.";
            }
            catch { }

            label_application.Text = appProduct;
            label_version.Text = languageBase.aboutVersion + appVersion;
            label_company.Text = appCompany;
            label_copyright.Text = appCopyright;
            label_weblink.Text = appWeblink;
            if (!String.IsNullOrEmpty(licenseOwner))
            {
                panel_license.Visible = true;
                label_owner.Text = licenseOwner;
            }
            else
                panel_license.Visible = false;

            this.button_Ok.Select();
        }

        /// <summary>
        /// Close the about form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_OK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Click on the web link
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void label_weblink_Click(object sender, EventArgs e)
        {
#if NETFRAMEWORK
            System.Diagnostics.Process.Start(appWeblink);
#else
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = appWeblink,
                UseShellExecute = true
            });
#endif
        }
    }
}
