namespace WfaOOP104
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textShape triangle = new textShape();
            triangle.letter = "X";
            triangle.height = 9;
            triangle.DrawTriangle();
            textBox1.Text = triangle.result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textShape rectangle = new textShape(100, 5);
            rectangle.letter = "I";
            rectangle.DrawRectangle();
            textBox1.Text = rectangle.result;
        }
    }
}
