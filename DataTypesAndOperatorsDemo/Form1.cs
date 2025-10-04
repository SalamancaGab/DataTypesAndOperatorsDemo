using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace DataTypesAndOperatorsDemo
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
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double num1, num2, result = 0;

            if (!double.TryParse(txtNum1.Text, out num1) ||
                !double.TryParse(txtNum2.Text, out num2))
            {
                MessageBox.Show("Please enter valid numbers.", "Input Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (rbAdd.Checked)
                result = num1 + num2;
            else if (rbSubtract.Checked)
                result = num1 - num2;
            else if (rbMultiply.Checked)
                result = num1 * num2;
            else if (rbDivide.Checked)
            {
                if (num2 == 0)
                {
                    MessageBox.Show("Cannot divide by zero.", "Math Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                result = num1 / num2;
            }
            else
            {
                MessageBox.Show("Please select an operator.", "Selection Error",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblOutput.Text = result.ToString("F2");
        }
    }
}





