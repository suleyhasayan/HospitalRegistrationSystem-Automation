using System;
using System.Windows.Forms;
using HospitalRegistrationSystem;

public partial class MainForm : Form
{
    public MainForm()
    {
        //InitializeComponent();
        this.Text = "Hospital Registration System - Main Menu";
        this.Load += new System.EventHandler(this.MainForm_Load);
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        // Düğme olaylarını burada bağlıyoruz (Hata vermemesi için gerekli)
       // this.btnAppointment.Click += new System.EventHandler(this.btnAppointment_Click);
       //this.btnPatientReg.Click += new System.EventHandler(this.btnPatientReg_Click);
        //this.btnDoctorMng.Click += new System.EventHandler(this.btnDoctorMng_Click);
       // this.btnListAppointments.Click += new System.EventHandler(this.btnListAppointments_Click);
    }

    private void btnAppointment_Click(object sender, EventArgs e)
    {
        try { AppointmentForm form = new AppointmentForm(); form.ShowDialog(); }
        catch (Exception ex) { MessageBox.Show("Randevu Formu Açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnPatientReg_Click(object sender, EventArgs e)
    {
        try { PatientRegistrationForm form = new PatientRegistrationForm(); form.ShowDialog(); }
        catch (Exception ex) { MessageBox.Show("Hasta Kayıt Formu Açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnDoctorMng_Click(object sender, EventArgs e)
    {
        try { DoctorManagementForm form = new DoctorManagementForm(); form.ShowDialog(); }
        catch (Exception ex) { MessageBox.Show("Doktor Yönetimi Formu Açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnListAppointments_Click(object sender, EventArgs e)
    {
        try { AppointmentListingForm form = new AppointmentListingForm(); form.ShowDialog(); }
        catch (Exception ex) { MessageBox.Show("Randevu Listesi Formu Açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void MainForm_Load_1(object sender, EventArgs e)
    {

    }
}