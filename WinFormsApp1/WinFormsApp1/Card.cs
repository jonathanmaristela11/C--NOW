using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Card : UserControl
    {
        private string text = "Label";
        [Browsable(true)]
        [Category("Custom")]
        [Description("Text displayed on the card")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string customText
        {
            get { return text; }
            set
            {
                text = value;
            }
        }
        public event EventHandler CardClicked;
        public Card()
        {
            InitializeComponent();

            this.Click += (s, e) => CardClicked?.Invoke(this, e);
        }
        public void Detail(string text)
        {
            customText = text;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Card_MouseHover(object sender, EventArgs e)
        {

            this.BackColor = Color.FromArgb(244, 244, 244);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            label1.Text = customText;
        }

        private void Card_Load(object sender, EventArgs e)
        {
            
        }

        private void Card_MouseHover_1(object sender, EventArgs e)
        {

        }

        private void Card_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
        }
    }
}
