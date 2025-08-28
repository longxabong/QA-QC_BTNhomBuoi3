namespace PtrinhBacII
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void btnSolve_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtA.Text, out double a) &&
                double.TryParse(txtB.Text, out double b) &&
                double.TryParse(txtC.Text, out double c))
            {
                try
                {
                    string result = GiaiPT.findX(a, b, c);
                    MessageBox.Show(result);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"error: {ex.Message}");
                }
            }
            else
            {
                lblResult.Text = "not valid, enter again";
                txtA.Clear();
                txtB.Clear();
                txtC.Clear();
                txtA.Focus();
            }
        }
    }
}
