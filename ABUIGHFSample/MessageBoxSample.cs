using AB.UI.GHF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AB.UIGHFSample
{
    public class MessageBoxSample
    {
        public class MessageBoxSampleLanguage : IABUIGHFLanguage
        {
            public string text001 = "Test.";
        }

        public MessageBoxSampleLanguage language = new MessageBoxSampleLanguage();

        public ABUIGHFLanguageHelper LanguageHelper { get; private set; }

        public MessageBoxSample()
        {
            LanguageHelper = new ABUIGHFLanguageHelper(this);
            LanguageHelper.LoadFromFile(Program.uighfApplication.LanguageFilename);
        }

        public void Show()
        {
            MessageBox.Show(language.text001);
        }
    }
}
