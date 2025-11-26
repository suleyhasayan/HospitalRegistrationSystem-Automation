using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient; 
using HospitalRegistrationSystem;

public partial class AppointmentListingForm : Form
{
    private AppointmentDataAccess _appointmentDB = new AppointmentDataAccess();

    public AppointmentListingForm()
    {
        //InitializeComponent();
        this.Text = "Appointment List and Management";
        LoadAppointments();


        //this.btnMarkCompleted.Click += (sender, e) => UpdateStatus("Completed");
       // this.btnCancel.Click += (sender, e) => UpdateStatus("Cancelled");
    }

    private void LoadAppointments()
    {
        try
        {
           
            DataTable dt = _appointmentDB.GetAppointmentsForListing();
           // dgvAppointments.DataSource = dt;

           
           // if (dgvAppointments.Columns.Contains("AppointmentID"))
            {
               // dgvAppointments.Columns["AppointmentID"].Visible = false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading appointment list: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateStatus(string newStatus)
    {
       // if (dgvAppointments.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an appointment.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

       
        //int appointmentID = (int)dgvAppointments.SelectedRows[0].Cells["AppointmentID"].Value;

        try
        {
            
           // _appointmentDB.UpdateAppointmentStatus(appointmentID, newStatus);
            MessageBox.Show($"Appointment status updated to '{newStatus}'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
            LoadAppointments();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating status: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

}