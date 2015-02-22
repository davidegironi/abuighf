#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Windows.Forms;

namespace AB.UI.GHF
{
    public class ABUIGHFFormMain : Form
    {
        /// <summary>
        /// Reference to UIGHFApplication
        /// </summary>
        protected ABUIGHFApplication UIGHFApplication { get; private set; }

        /// <summary>
        /// Check if is Editing Mode enabled
        /// </summary>
        protected bool CheckIsEditing { get; private set; }

        /// <summary>
        /// Check if is IsLogin enabled
        /// </summary>
        protected bool CheckIsLogin { get; private set; }

        /// <summary>
        /// Constructor for Main form
        /// </summary>
        public ABUIGHFFormMain()
        { }
        
        /// <summary>
        /// Initialize the Main form
        /// </summary>
        /// <param name="uighfApplication"></param>
        /// <param name="checkIsEditing"></param>
        /// <param name="checkIsLogin"></param>
        public void Initialize(ABUIGHFApplication uighfApplication, bool checkIsEditing, bool checkIsLogin)
        {
            UIGHFApplication = uighfApplication;

            CheckIsEditing = checkIsEditing;
            CheckIsLogin = checkIsLogin;
        }

        /// <summary>
        /// Initialize the Main form, set default value of check Editing Mode and Is Login to true
        /// </summary>
        /// <param name="uighfApplication"></param>
        public void Initialize(ABUIGHFApplication uighfApplication)
        {
            Initialize(uighfApplication, true, true);
        }

        /// <summary>
        /// Menu item Exit application click
        /// </summary>
        /// <param name="s"></param>
        /// <param name="checkIsEditing"></param>
        public void ExitApplication(object s, bool checkIsEditing)
        {
            if (UIGHFApplication == null)
                return;

            if (checkIsEditing && UIGHFApplication.IsEditing)
                return;

            if (MessageBox.Show("Exit this application?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                (s as Form).Close();
            }
        }

        /// <summary>
        /// Menu item Exit application click, use default value to check Editing Mode
        /// </summary>
        /// <param name="s"></param>
        public void ExitApplication(object s)
        {
            ExitApplication(s, CheckIsEditing);
        }

        /// <summary>
        /// Menu item Minimize All forms click
        /// </summary>
        /// <param name="s"></param>
        /// <param name="checkIsEditing"></param>
        public void MinimizeAllForms(object s, bool checkIsEditing)
        {
            if (UIGHFApplication == null)
                return;

            if (checkIsEditing && UIGHFApplication.IsEditing)
                return;

            foreach (Form fa in (s as Form).MdiChildren)
            {
                fa.WindowState = FormWindowState.Minimized;
            }
        }

        /// <summary>
        /// Menu item Minimize All forms click, use default value to check Editing Mode
        /// </summary>
        /// <param name="s"></param>
        public void MinimizeAllForms(object s)
        {
            MinimizeAllForms(s, CheckIsEditing);
        }

        /// <summary>
        /// Menu item Close All forms click
        /// </summary>
        /// <param name="s"></param>
        /// <param name="checkIsEditing"></param>
        public void CloseAllForms(object s, bool checkIsEditing)
        {
            if (UIGHFApplication == null)
                return;

            if (checkIsEditing && UIGHFApplication.IsEditing)
                return;

            foreach (Form fa in (s as Form).MdiChildren)
            {
                fa.Close();
            }
        }

        /// <summary>
        /// Menu item Close All forms click, use default value to check Editing Mode
        /// </summary>
        /// <param name="s"></param>
        public void CloseAllForms(object s)
        {
            CloseAllForms(s, CheckIsEditing);
        }

        /// <summary>
        /// Show the About form
        /// </summary>
        /// <param name="checkIsEditing"></param>
        public void DisplayAbout(bool checkIsEditing)
        {
            if (UIGHFApplication == null)
                return;

            if (checkIsEditing && UIGHFApplication.IsEditing)
                return;

            new ABUIGHFFormAbout(UIGHFApplication.AppProduct, UIGHFApplication.AppVersion, UIGHFApplication.AppCompany, UIGHFApplication.AppCopyright, UIGHFApplication.AppWeblink, UIGHFApplication.LicenseOwner, UIGHFApplication.AboutLogo).ShowDialog();
        }

        /// <summary>
        /// Show the About form, use default value to check Editing Mode
        /// </summary>
        public void DisplayAbout()
        {
            DisplayAbout(CheckIsEditing);
        }

        /// <summary>
        /// Show a Form
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <param name="checkIsEditing"></param>
        /// <param name="checkIsLogin"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public Form ShowForm(object s, Type t, bool checkIsEditing, bool checkIsLogin, params object[] args)
        {
            if (UIGHFApplication == null)
                return null;

            if (checkIsEditing && UIGHFApplication.IsEditing)
                return null;

            if (checkIsLogin && !UIGHFApplication.UserLogin.IsLogin)
            {
                MessageBox.Show("User not logged in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            bool loadme = true;
            Form f = null;
            foreach (Form fa in (s as Form).MdiChildren)
            {
                if (fa.GetType() == t)
                {
                    f = fa;
                    loadme = false;
                }
            }

            if (loadme)
            {
                if(args != null)
                {
                    f = (Form)Activator.CreateInstance(t, args);
                }
                f.MdiParent = (s as Form);
                f.WindowState = FormWindowState.Minimized;
                f.Show();
                f.WindowState = FormWindowState.Maximized;
            }
            else
            {
                f.Show();
                f.WindowState = FormWindowState.Maximized;
            }
            return f;
        }

        /// <summary>
        /// Show a Form, use default value to check Editing Mode and Is Login
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public Form ShowForm(object s, Type t, params object[] args)
        {
            return ShowForm(s, t, CheckIsEditing, CheckIsLogin, args);
        }

        /// <summary>
        /// Show a Form, use default value to check Editing Mode and Is Login
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        public Form ShowForm(object s, Type t)
        {
            return ShowForm(s, t, CheckIsEditing, CheckIsLogin);
        }

        /// <summary>
        /// Initialize userLogin ToolStripStatusLabel
        /// </summary>
        /// <param name="toolStripStatusLabel"></param>
        public void InitializeUserLoginToolStripStatusLabel(ToolStripStatusLabel toolStripStatusLabel)
        {
            //attach MouseUpd event (login / logout)
            toolStripStatusLabel.MouseUp += new System.Windows.Forms.MouseEventHandler((sender, e) => UserLoginToolStripStatusLabel_MouseUp(sender, e, CheckIsEditing, toolStripStatusLabel));

            //set text
            UserLoginToolStripStatusLabel_setText(toolStripStatusLabel);
        }

        /// <summary>
        /// Set userLogin ToolStripStatusLabel text
        /// </summary>
        /// <param name="toolStripStatusLabel"></param>
        private void UserLoginToolStripStatusLabel_setText(ToolStripStatusLabel toolStripStatusLabel)
        {
            if (UIGHFApplication.UserLogin.IsLogin)
            {                
                toolStripStatusLabel.Text = "Logged in as: " + UIGHFApplication.UserLogin.Displayname;
            }
            else
            {
                toolStripStatusLabel.Text = "Not logged in";
            }
        }

        /// <summary>
        /// UserLogin ToolStripStatusLabel MouseUp event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <param name="checkIsEditing"></param>
        /// <param name="toolStripStatusLabel"></param>
        private void UserLoginToolStripStatusLabel_MouseUp(object sender, MouseEventArgs e, bool checkIsEditing, ToolStripStatusLabel toolStripStatusLabel)
        {
            if (UIGHFApplication == null)
                return;

            if (checkIsEditing && UIGHFApplication.IsEditing)
                return;

            if (e.Button == MouseButtons.Right)
            {
                ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
                
                if (UIGHFApplication.UserLogin.IsLogin)
                {
                    if(UIGHFApplication.UserLogin.CanLogout)
                    {
                        contextMenuStrip.Items.Add("Logout", null, new System.EventHandler((se, ea) => UserLoginToolStripStatusLabel_Logout(se, ea, toolStripStatusLabel)));
                    }
                    contextMenuStrip.Items.Add("User Info", null, new System.EventHandler(UserLoginToolStripStatusLabel_UserInfo));
                }
                else
                {
                    contextMenuStrip.Items.Add("Login", null, new System.EventHandler((se, ea) => UserLoginToolStripStatusLabel_Login(se, ea, toolStripStatusLabel)));
                }

                ToolStripItem label = (ToolStripItem)sender;
                contextMenuStrip.Show(toolStripStatusLabel.GetCurrentParent(), label.Bounds.X + e.X, label.Bounds.Y + e.Y);
            }
        }

        /// <summary>
        /// UserLogin ToolStripStatusLabel login event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <param name="toolStripStatusLabel"></param>
        private void UserLoginToolStripStatusLabel_Login(object sender, EventArgs e, ToolStripStatusLabel toolStripStatusLabel)
        {
            UIGHFApplication.UserLogin.Login();
            if (!UIGHFApplication.UserLogin.IsLogin)
            {
                MessageBox.Show("Can not log in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //reload user
                ABUIGHFApplication.ReloadAfterUserLogin(UIGHFApplication);
            }

            //set text
            UserLoginToolStripStatusLabel_setText(toolStripStatusLabel);
        }
        
        /// <summary>
        /// UserLogin ToolStripStatusLabel logout event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <param name="toolStripStatusLabel"></param>
        private void UserLoginToolStripStatusLabel_Logout(object sender, EventArgs e, ToolStripStatusLabel toolStripStatusLabel)
        {
            UIGHFApplication.UserLogin.Logout();
            if (UIGHFApplication.UserLogin.IsLogin)
            {
                MessageBox.Show("Can not log out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            { 
                CloseAllForms(this, CheckIsEditing);

                //reload user
                ABUIGHFApplication.ReloadAfterUserLogin(UIGHFApplication);
            }

            //set text
            UserLoginToolStripStatusLabel_setText(toolStripStatusLabel);
        }

        /// <summary>
        /// UserLogin ToolStripStatusLabel userinfo event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UserLoginToolStripStatusLabel_UserInfo(object sender, EventArgs e)
        {
            UIGHFApplication.UserLogin.ShowUserInfoForm();
        }
    }
}
