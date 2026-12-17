namespace factory2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetUpListView();
        }


        private void SetUpListView()
        {
            createdParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            createdParts.Rows.Clear();
            createdParts.Columns.Clear();
            createdParts.Columns.Add("ID", "ID");
            createdParts.Columns.Add("ProcessingTime", "ProcessingTime");
            createdParts.Columns.Add("CreateAt", "CreateAt");

            createdParts.Columns["ID"].FillWeight = 20;
            createdParts.Columns["ProcessingTime"].FillWeight = 40;
            createdParts.Columns["CreateAt"].FillWeight = 40;

            //waitingList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //waitingList.Rows.Clear();
            //waitingList.Columns.Clear();
            //waitingList.Columns.Add("ID", "ID");
            //waitingList.Columns.Add("ProcessingTime", "ProcessingTime");
            //waitingList.Columns.Add("CreateAt", "CreateAt");
            //waitingList.Columns.Add("EqpArriveTime", "EqpArriveTime");

        }
    }
}
