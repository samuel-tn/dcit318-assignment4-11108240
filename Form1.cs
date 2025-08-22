namespace dcit318_assignment4_11108240;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }
    private void btnDoctors_Click(object sender, EventArgs e)
    {
        new DoctorListForm().ShowDialog();
    }

    private void btnBook_Click(object sender, EventArgs e)
    {
        new AppointmentForm().ShowDialog();
    }

    private void btnManage_Click(object sender, EventArgs e)
    {
        new ManageAppointmentsForm().ShowDialog();
    }
    
}

