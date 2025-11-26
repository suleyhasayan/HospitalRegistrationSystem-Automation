using System.Windows.Forms;
using System;
using System.Collections.Generic;

using HospitalRegistrationSystem.Models;
using HospitalRegistrationSystem;

public partial class AppointmentForm : Form
{
    // Data Access nesnelerini tanımlama
    private DoctorDataAccess _doctorDB = new DoctorDataAccess();
    private PatientDataAccess _patientDB = new PatientDataAccess();
    private AppointmentDataAccess _appointmentDB = new AppointmentDataAccess();

    // Yüklenen listeleri tutmak için alanlar
    private List<Doctor> _doctors;
    private List<Patient> _patients;

    // ----------------------------------------------------------------------------------
    // 1. Yapıcı Metot (Constructor)
    // ----------------------------------------------------------------------------------
    public AppointmentForm()
    {
        // KRİTİK: Kontrolleri yüklemek için bu çağrı ZORUNLUDUR.
       // InitializeComponent();

        this.Text = "Appointment Form";

        LoadDoctorData();
       // LoadPatientData();

        // Form açıldığında varsayılan tarih/saati ayarlama
        //dtpAppointmentDateTime.Value = DateTime.Now.AddMinutes(15);

        // btnSave olayını koda bağlama
       // this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
    }

    // ----------------------------------------------------------------------------------
    // 2. Doktor Verisini Yükleme Metodu (LoadDoctorData)
    // ----------------------------------------------------------------------------------
    private void LoadDoctorData()
    {
        try
        {
            _doctors = _doctorDB.GetDoctors();

            // Veri bağlama
            //cmbDoctor.DisplayMember = "FullName";
           // cmbDoctor.ValueMember = "DoctorID";
           // cmbDoctor.DataSource = _doctors;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading doctor data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

  