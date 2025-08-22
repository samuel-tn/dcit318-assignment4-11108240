using System;
using System.Data;
using System.Windows.Forms;

namespace dcit318_assignment4_11108240
{
    public partial class AppointmentForm : Form
    {
        public AppointmentForm()
        {
            InitializeComponent();
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable doctors = MedicalRepository.GetDoctors();
                cmbDoctor.DataSource = doctors;
                cmbDoctor.DisplayMember = "FullName";
                cmbDoctor.ValueMember = "DoctorID";

                DataTable patients = MedicalRepository.GetPatients();
                cmbPatient.DataSource = patients;
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "PatientID";

                dtWhen.Format = DateTimePickerFormat.Custom;
                dtWhen.CustomFormat = "yyyy-MM-dd HH:mm";
                dtWhen.Value = DateTime.Now.AddHours(2);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load lists.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbDoctor.SelectedValue == null || cmbPatient.SelectedValue == null)
                {
                    MessageBox.Show("Please select both doctor and patient.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int doctorId = (int)cmbDoctor.SelectedValue;
                int patientId = (int)cmbPatient.SelectedValue;
                DateTime when = dtWhen.Value;
                string notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

                MedicalRepository.AddAppointment(doctorId, patientId, when, notes);
                MessageBox.Show("Appointment booked successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Booking failed.\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
