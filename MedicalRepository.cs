using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace dcit318_assignment4_11108240
{
    public static class MedicalRepository
    {
        private static string CS => ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        // Doctors (DataReader -> DataTable for binding)
        public static DataTable GetDoctors()
        {
            using (var con = new SqlConnection(CS))
            using (var cmd = new SqlCommand(
                "SELECT DoctorID, FullName, Specialty, Availability FROM Doctors ORDER BY FullName", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(rdr);        // DataReader usage per brief
                    return dt;
                }
            }
        }

        public static DataTable GetPatients()
        {
            using (var con = new SqlConnection(CS))
            using (var cmd = new SqlCommand(
                "SELECT PatientID, FullName, Email FROM Patients ORDER BY FullName", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(rdr);
                    return dt;
                }
            }
        }

        public static bool IsDoctorAvailable(int doctorId)
        {
            using (var con = new SqlConnection(CS))
            using (var cmd = new SqlCommand(
                "SELECT Availability FROM Doctors WHERE DoctorID=@DoctorID", con))
            {
                cmd.Parameters.AddWithValue("@DoctorID", doctorId);
                con.Open();
                var val = cmd.ExecuteScalar();
                return val != null && val != DBNull.Value && Convert.ToBoolean(val);
            }
        }

        public static bool AppointmentSlotTaken(int doctorId, DateTime when)
        {
            using (var con = new SqlConnection(CS))
            using (var cmd = new SqlCommand(
                @"SELECT COUNT(*) FROM Appointments 
                  WHERE DoctorID=@DoctorID AND AppointmentDate=@When", con))
            {
                cmd.Parameters.AddWithValue("@DoctorID", doctorId);
                cmd.Parameters.AddWithValue("@When", when);
                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public static void AddAppointment(int doctorId, int patientId, DateTime when, string notes)
        {
            // Validation per brief (availability + simple timeslot conflict) before inserting
            if (!IsDoctorAvailable(doctorId))
                throw new InvalidOperationException("Selected doctor is currently unavailable.");

            if (AppointmentSlotTaken(doctorId, when))
                throw new InvalidOperationException("This timeslot is already booked for the selected doctor.");

            using (var con = new SqlConnection(CS))
            using (var cmd = new SqlCommand(
                @"INSERT INTO Appointments(DoctorID, PatientID, AppointmentDate, Notes)
                  VALUES(@DoctorID, @PatientID, @When, @Notes)", con))
            {
                cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = doctorId;
                cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = patientId;
                cmd.Parameters.Add("@When", SqlDbType.DateTime).Value = when;
                cmd.Parameters.Add("@Notes", SqlDbType.VarChar, 500).Value = (object)notes ?? DBNull.Value;

                con.Open();
                cmd.ExecuteNonQuery(); // ExecuteNonQuery per brief
            }
        }

        // Use DataAdapter + DataSet for viewing appointments per brief
        public static DataSet GetAppointmentsForPatient(int patientId)
        {
            using (var con = new SqlConnection(CS))
            using (var da = new SqlDataAdapter(
                @"SELECT A.AppointmentID, D.FullName AS Doctor, P.FullName AS Patient, 
                         A.AppointmentDate, A.Notes, A.DoctorID, A.PatientID
                  FROM Appointments A
                  INNER JOIN Doctors D ON D.DoctorID = A.DoctorID
                  INNER JOIN Patients P ON P.PatientID = A.PatientID
                  WHERE A.PatientID=@PatientID
                  ORDER BY A.AppointmentDate DESC", con))
            {
                da.SelectCommand.Parameters.Add("@PatientID", SqlDbType.Int).Value = patientId;
                var ds = new DataSet();
                da.Fill(ds, "Appointments");
                return ds;
            }
        }

        public static void UpdateAppointmentDate(int appointmentId, DateTime newDate)
        {
            using (var con = new SqlConnection(CS))
            using (var cmd = new SqlCommand(
                "UPDATE Appointments SET AppointmentDate=@NewDate WHERE AppointmentID=@Id", con))
            {
                cmd.Parameters.Add("@NewDate", SqlDbType.DateTime).Value = newDate;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = appointmentId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteAppointment(int appointmentId)
        {
            using (var con = new SqlConnection(CS))
            using (var cmd = new SqlCommand(
                "DELETE FROM Appointments WHERE AppointmentID=@Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = appointmentId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
