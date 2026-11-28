using DeaktopApp.Forms;

namespace DeaktopApp
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            string value1 = textBox1.Text;
            string value2 = textBox2.Text;
            if (value1.Length == 0 || value2.Length == 0)
            { return; }


            int v1 = int.Parse(value1);
            int v2 = int.Parse(value2);

            int sum = v1 + v2;
            ResultLabel.Text = sum.ToString();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            // just trying it and i cann't remove it bcuz if I will then it will give me error.
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            // same here !!!!!!!!!!!!
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            Calculate();
        }

        private void textBox2_KeyUp(object sender, KeyEventArgs e)
        {
            Calculate();
        }

        private void textBox2_MouseHover(object sender, EventArgs e)
        {
            textBox2.BackColor = Color.Wheat;
        }

        private void textBox2_MouseLeave(object sender, EventArgs e)
        {
            textBox2.BackColor = Color.White;
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.ShowDialog();
            // dialog box is used so that user cann't go someehere else without closing it.
        }
    }
}
