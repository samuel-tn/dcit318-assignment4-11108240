using System;
using System.Windows.Forms;

namespace dcit318_assignment4_11108240
{
    public partial class DoctorListForm : Form
    {
        public DoctorListForm()
        {
            InitializeComponent();
        }

        private void DoctorListForm_Load(object sender, EventArgs e)
        {
            try
            {
                gridDoctors.AutoGenerateColumns = true;
                gridDoctors.DataSource = MedicalRepository.GetDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load doctors.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
