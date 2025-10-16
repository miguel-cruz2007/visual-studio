namespace practica_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double radius, height;
            double basearea, lateralarea, totalarea;
            double volume;

            radius = double.Parse(textBox1.Text);
            height = double.Parse(textBox2.Text);

            basearea = Math.PI * radius * radius;
            lateralarea = 2 * Math.PI * radius * height;
            totalarea = 2 * Math.PI * radius * (height + radius);
            volume = Math.PI * radius * radius * height;

            textBox3.Text = basearea.ToString();
            textBox4.Text = lateralarea.ToString();
            textBox5.Text = totalarea.ToString();
            textBox6.Text = volume.ToString();



        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
