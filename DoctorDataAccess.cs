using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HospitalRegistrationSystem.Models;

public class DoctorDataAccess
{
    public List<Doctor> GetDoctors()
    {
        List<Doctor> doctors = new List<Doctor>();
        string query = "SELECT DoctorID, FirstName, LastName, Specialization, PhoneNumber, Email FROM Doctors ORDER BY LastName, FirstName";

        using (SqlConnection connection = new SqlConnection(DbHelper.ConnectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doctors.Add(new Doctor
                            {
                                DoctorID = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                Specialization = reader.GetString(3),
                                PhoneNumber = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                Email = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Hata durumunda hatayı fırlatır.
                    throw new Exception("Database error while retrieving doctor list.", ex);
                }
            }
        }
        return doctors; // Başarılı durumda liste döndürür.
    }

    public int AddDoctor(Doctor newDoctor)
    {
        int doctorID = 0;
        string query = @"
            INSERT INTO Doctors (FirstName, LastName, Specialization, PhoneNumber, Email)
            OUTPUT INSERTED.DoctorID
            VALUES (@firstName, @lastName, @specialization, @phone, @email)";

        using (SqlConnection connection = new SqlConnection(DbHelper.ConnectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@firstName", newDoctor.FirstName);
                command.Parameters.AddWithValue("@lastName", newDoctor.LastName ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@specialization", newDoctor.Specialization);
                command.Parameters.AddWithValue("@phone", newDoctor.PhoneNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@email", newDoctor.Email ?? (object)DBNull.Value);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        doctorID = (int)result;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error saving new doctor record to database.", ex);
                }
            }
        }
        return doctorID;
    }
}