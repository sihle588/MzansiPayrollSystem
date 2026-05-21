namespace MzansiPayrollSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            const double hourlyRate = 950.0;

            double hours;
            int dependents;

            // Validate
            if (!double.TryParse(txtHours.Text, out hours))
            {
                MessageBox.Show("Enter valid hours");
                return;
            }

            if (!int.TryParse(txtDependents.Text, out dependents))
            {
                MessageBox.Show("Enter valid dependents");
                return;
            }

            if (hours < 0 || dependents < 0)
            {
                MessageBox.Show("Values cannot be negative");
                return;
            }

            // Calculations
            double grossPay = hours * hourlyRate;
            double uif = grossPay * 0.01;
            double paye = (grossPay - (grossPay * 0.0575 * dependents)) * 0.25;
            double membership = grossPay * 0.13;

            double total = uif + paye + membership;
            double net = grossPay - total;

            // Output
            txtGross.Text = grossPay.ToString("F2");
            txtUIF.Text = uif.ToString("F2");
            txtPAYE.Text = paye.ToString("F2");
            txtMembership.Text = membership.ToString("F2");
            txtTotal.Text = total.ToString("F2");
            txtNet.Text = net.ToString("F2");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();

            txtGross.Clear();
            txtUIF.Clear();
            txtPAYE.Clear();
            txtMembership.Clear();
            txtTotal.Clear();
            txtNet.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
