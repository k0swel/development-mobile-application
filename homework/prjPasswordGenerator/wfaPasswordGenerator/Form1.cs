using libPasswordGenerator;
using System.Runtime.CompilerServices;

namespace wfaPasswordGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            buPasswordGenerator.Click += buPasswordGeneratorClick;
            buPasswordGeneratorMany.Click += buPasswordGeneratorMany_Click;


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buPasswordGeneratorClick(object? sender, EventArgs e)
        {
            passwordTextBox.Text = PasswordGenerator.Generator(Convert.ToInt32(numericUpDown1.Value), ckLower.Checked, ckUpper.Checked, ckDecimal.Checked, ckSpecial.Checked);

        }
        private void buPasswordGeneratorMany_Click(object? sender, EventArgs e)
        {
            var result = PasswordGenerator.GeneratorMany(Convert.ToInt32(numericPasswordCount.Value), Convert.ToInt32(numericUpDown1.Value), ckLower.Checked, ckUpper.Checked, ckDecimal.Checked,
                ckSpecial.Checked);
            passwordTextBox.Text = string.Join(Environment.NewLine, result);
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
