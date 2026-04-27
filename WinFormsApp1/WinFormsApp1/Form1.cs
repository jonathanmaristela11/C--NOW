namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        string[] Main = { "Files", "Documents" };
        string[] Files = { "Videos", "Pictures", " Movies", "Music" };
        string[] Documents = { "Source Codes", "Projects",  "Bills" };
        public Form1()
        {
            InitializeComponent();
            AddCards(Main);
        }
        private void AddCards(string[] items)
        {
            cardContainer.Controls.Clear();
            foreach(var text in items)
            {
                Card card = new Card();
                card.Detail(text);

                cardContainer.Controls.Add(card);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
