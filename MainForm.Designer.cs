namespace HospitalRegistrationSystem
{
    partial class MainForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAppointment = new System.Windows.Forms.Button();
            this.btnPatientReg = new System.Windows.Forms.Button();
            this.btnDoctorMng = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAppointment
            // 
            this.btnAppointment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAppointment.Location = new System.Drawing.Point(50, 50);
            this.btnAppointment.Name = "btnAppointment";
            this.btnAppointment.Size = new System.Drawing.Size(200, 60);
            this.btnAppointment.TabIndex = 0;
            this.btnAppointment.Text = "New Appointment";
            this.btnAppointment.UseVisualStyleBackColor = true;
            // 
            // btnPatientReg
            // 
            this.btnPatientReg.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPatientReg.Location = new System.Drawing.Point(50, 140);
            this.btnPatientReg.Name = "btnPatientReg";
            this.btnPatientReg.Size = new System.Drawing.Size(200, 60);
            this.btnPatientReg.TabIndex = 1;
            this.btnPatientReg.Text = "Register Patient";
            this.btnPatientReg.UseVisualStyleBackColor = true;
            // 
            // btnDoctorMng
            // 
            this.btnDoctorMng.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDoctorMng.Location = new System.Drawing.Point(50, 230);
            this.btnDoctorMng.Name = "btnDoctorMng";
            this.btnDoctorMng.Size = new System.Drawing.Size(200, 60);
            this.btnDoctorMng.TabIndex = 2;
            this.btnDoctorMng.Text = "Doctor Management";
            this.btnDoctorMng.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(300, 340);
            this.Controls.Add(this.btnDoctorMng);
            this.Controls.Add(this.btnPatientReg);
            this.Controls.Add(this.btnAppointment);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hospital System - Main Menu";
            
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAppointment;
        private System.Windows.Forms.Button btnPatientReg;
        private System.Windows.Forms.Button btnDoctorMng;
    }
}