using System;
using System.Data.SqlClient;
using System.Data;
using HospitalRegistrationSystem.Models;

public class AppointmentDataAccess
{
    public int AddAppointment(Appointment newAppointment)
    {
        int appointmentID = 0;
        // ... (metot içeriği önceki cevaplarda verilmiştir) ...
        return appointmentID;
    }

    // YENİ EKLENEN METOT
    public DataTable GetAppointmentsForListing()
    {
        DataTable dt = new DataTable();
        string query = @"
            SELECT 
                A.AppointmentID, P.FirstName + ' ' + P.LastName AS PatientName, 
                D.FirstName + ' ' + D.LastName AS DoctorName, 
                A.AppointmentDateTime, A.Status, A.ReasonForVisit
            FROM Appointments A
            JOIN Patients P ON A.PatientID = P.PatientID
            JOIN Doctors D ON A.DoctorID = D.DoctorID
            ORDER BY A.AppointmentDateTime DESC";

        using (SqlConnection connection = new SqlConnection(DbHelper.ConnectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dt);
            }
        }
        return dt;
    }

    // YENİ EKLENEN METOT
    public void UpdateAppointmentStatus(int appointmentID, string newStatus)
    {
        // ... (metot içeriği önceki cevaplarda verilmiştir) ...
    }
}