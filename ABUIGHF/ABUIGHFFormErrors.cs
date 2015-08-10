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
    public partial class ABUIGHFFormErrors : Form
    {
        private bool m_showdetails = false;

        private string m_errors = "";

        /// <summary>
        /// Form language
        /// </summary>
        public ABUIGHFLanguageBase languageBase = new ABUIGHFLanguageBase();

        /// <summary>
        /// Display Errors happened
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="expanded"></param>
        /// <param name="language"></param>
        public ABUIGHFFormErrors(string errors, bool expanded, ABUIGHFLanguageBase language)
        {
            InitializeComponent();

            pictureBox1.Image = (Image)SystemIcons.Exclamation.ToBitmap();
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;

            m_errors = errors;
            if (String.IsNullOrEmpty(m_errors))
                expanded = false;

            if (language != null)
                languageBase = language;
            else
                languageBase = new ABUIGHFLanguageBase();

            ShowDetails(expanded);
        }

        /// <summary>
        /// Display Errors happened
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="expanded"></param>
        public ABUIGHFFormErrors(string errors, bool expanded)
            : this(errors, expanded, null)
        { }

        
        /// <summary>
        /// Load the Data Error Form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ABUIGHFFormErrors_Load(object sender, EventArgs e)
        {
            this.Text = languageBase.errorsTitle;
            label_info.Text = languageBase.errorsInfoLabel;
            button_continue.Text = languageBase.errorsContinueButton;

            //setup the error message
            textBox_errors.Text = m_errors;
        }
        
        /// <summary>
        /// Continue app
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_continue_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        
        /// <summary>
        /// Show or hide details Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_details_Click(object sender, EventArgs e)
        {
            ShowDetails(!m_showdetails);
        }

        /// <summary>
        /// Show or hide details
        /// </summary>
        /// <param name="showdetails"></param>
        private void ShowDetails(bool showdetails)
        {
            if (!showdetails)
            {
                this.m_showdetails = false;
                panel_details.Visible = false;
                button_details.Text = languageBase.errorsShowDetailsButton;

                int actualwidth = this.Size.Width;
                Size minsize = new Size(480, 320 - 184);
                if (this.Size.Height < minsize.Height)
                {
                    this.Size = minsize;
                }
                this.MinimumSize = minsize;
                this.MaximumSize = this.MinimumSize;
                this.WindowState = FormWindowState.Normal;
                this.MaximizeBox = false;
                this.Size = new Size(actualwidth, minsize.Height);
            }
            else
            {
                this.m_showdetails = true;
                panel_details.Visible = true;
                button_details.Text = languageBase.errorsHideDetailsButton;

                int actualwidth = this.Size.Width;
                Size minsize = new Size(480, 320);
                if (this.Size.Height < minsize.Height)
                {
                    this.Size = minsize;
                }
                this.MinimumSize = minsize;
                this.MaximumSize = new Size(0, 0);
                this.MaximizeBox = true;
                this.Size = new Size(actualwidth, minsize.Height);
            }
        }

    }
}
