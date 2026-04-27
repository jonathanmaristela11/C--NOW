using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Tab : UserControl
    {
        public event EventHandler TabClicked;
        private string tabname = "tab";

        private string customTab
        { 
        
        }
        public Tab()
        {
            InitializeComponent();
        }
    }
}
