namespace CarSimulation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void parsingXml_Click(object sender, EventArgs e)
        {
            Parser pr = new Parser();
            pr.ParsingData();
        }
    }
}
