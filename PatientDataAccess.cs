using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HospitalRegistrationSystem.Models;

public class PatientDataAccess
{
    public List<Patient> GetPatients()
    {
        List<Patient> patients = new List<Patient>();
        string query = "SELECT PatientID, FirstName, LastName, DateOfBirth, Gender, Address, ContactNumber FROM Patients ORDER BY LastName, FirstName";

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
                            patients.Add(new Patient
                            {
                                PatientID = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                DateOfBirth = reader.GetDateTime(3),
                                Gender = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                Address = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                                ContactNumber = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Database error while retrieving patient list.", ex);
                }
            }
        }
        return patients;
    }

    public int AddPatient(Patient newPatient)
    {
        int patientID = 0;
        string query = @"
            INSERT INTO Patients (FirstName, LastName, DateOfBirth, Gender, Address, ContactNumber)
            OUTPUT INSERTED.PatientID
            VALUES (@firstName, @lastName, @dob, @gender, @address, @contactNumber)";

        using (SqlConnection connection = new SqlConnection(DbHelper.ConnectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@firstName", newPatient.FirstName);
                command.Parameters.AddWithValue("@lastName", newPatient.LastName);
                command.Parameters.AddWithValue("@dob", newPatient.DateOfBirth);
                command.Parameters.AddWithValue("@gender", newPatient.Gender ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@address", newPatient.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@contactNumber", newPatient.ContactNumber ?? (object)DBNull.Value);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        patientID = (int)result;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error saving new patient record to database.", ex);
                }
            }
        }
        return patientID;
    }
}