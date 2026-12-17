using NetCoreDatos.Repositories;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            RepositorySalas repo = new RepositorySalas();
            List<string> salas = await repo.GetNombresSalaAsync();
            foreach (string s in salas)
            {
                listBox1.Items.Add(s);
            }
        }
    }
}
