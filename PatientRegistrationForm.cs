using System;
using System.Windows.Forms;
using HospitalRegistrationSystem.Models;
using HospitalRegistrationSystem; // PatientDataAccess sınıfınızın bulunduğu namespace
public partial class PatientRegistrationForm : Form
{
    private PatientDataAccess _patientDB = new PatientDataAccess();


    public PatientRegistrationForm()
    {
      
       // InitializeComponent();

        this.Text = "New Patient Registration";

        
       // this.btnSavePatient.Click += new System.EventHandler(this.btnSavePatient_Click);

        
       // if (cmbGender.Items.Count == 0)
        {
            //cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        }

        
       // if (cmbGender.Items.Count > 0)
        {
           // cmbGender.SelectedIndex = 0;
        }
    }

  
    private void btnSavePatient_Click(object sender, EventArgs e)
    {
       
        //string firstName = txtFirstName.Text.Trim();
        //string lastName = txtLastName.Text.Trim();
        //string contactNumber = txtContactNumber.Text.Trim();
       // string address = txtAddress.Text.Trim();

       
       // if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            MessageBox.Show("First Name (Ad) and Last Name (Soyad) are required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Patient newPatient = new Patient
            {
               // FirstName = firstName,
               // LastName = lastName,
                //DateOfBirth = dtpDOB.Value.Date,
               // Gender = cmbGender.SelectedItem?.ToString(),
               // Address = address,
               // ContactNumber = contactNumber
            };

            int newID = _patientDB.AddPatient(newPatient);

            MessageBox.Show($"Patient '{newPatient.FullName}' successfully registered with ID: {newID}.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            // Kayıt başarılı olduktan sonra alanları temizle.
            ClearFormFields();
        }
        catch (Exception ex)
        {
            string errorMessage = ex.InnerException?.Message ?? ex.Message;
            MessageBox.Show($"Registration failed. Details: {errorMessage}",
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
        }
    }

   
    private void ClearFormFields()
    {
       // txtFirstName.Clear();
        //txtLastName.Clear();
        //txtAddress.Clear();
       // txtContactNumber.Clear();
       // dtpDOB.Value = DateTime.Today;

       
        //if (cmbGender.Items.Count > 0)
        {
           // cmbGender.SelectedIndex = 0;
        }
    }
}