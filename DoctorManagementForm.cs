using System;
using System.Windows.Forms;
using System.Collections.Generic;
using HospitalRegistrationSystem.Models;
// KRİTİK DÜZELTME: DoctorDataAccess'ın bulunduğu namespace
using HospitalRegistrationSystem;

public partial class DoctorManagementForm : Form
{
    private DoctorDataAccess _doctorDB = new DoctorDataAccess();

    public DoctorManagementForm()
    {
       // InitializeComponent();
        this.Text = "Doctor Management";

        LoadDoctorData();

       
       // this.btnSaveDoctor.Click += new System.EventHandler(this.btnSaveDoctor_Click);
    }

    private void LoadDoctorData()
    {
        try
        {
            List<Doctor> doctors = _doctorDB.GetDoctors();
            
            //dgvDoctors.DataSource = doctors;

            
           // if (dgvDoctors.Columns.Contains("FirstName"))
            {
             
               // dgvDoctors.Columns["FirstName"].HeaderText = "First Name";
                //dgvDoctors.Columns["LastName"].HeaderText = "Last Name";
               // dgvDoctors.Columns["Specialization"].HeaderText = "Specialization";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading doctor list: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSaveDoctor_Click(object sender, EventArgs e)
    {
      
        //if (string.IsNullOrWhiteSpace(txtDocFirstName.Text) || string.IsNullOrWhiteSpace(txtDocLastName.Text) || string.IsNullOrWhiteSpace(txtDocSpecialization.Text))
        {
            MessageBox.Show("First Name, Last Name, and Specialization are required.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            
            Doctor newDoctor = new Doctor
            {
               // FirstName = txtDocFirstName.Text,
               // LastName = txtDocLastName.Text,
                //Specialization = txtDocSpecialization.Text,
                //PhoneNumber = txtDocPhone.Text,
               // Email = txtDocEmail.Text
            };

           
            int doctorID = _doctorDB.AddDoctor(newDoctor);

            MessageBox.Show($"Doctor registered successfully. Doctor ID: {doctorID}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
            LoadDoctorData();

            
           // txtDocFirstName.Clear();
            //txtDocLastName.Clear();
           // txtDocSpecialization.Clear();
           // txtDocPhone.Clear();
            //txtDocEmail.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred during doctor registration: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}