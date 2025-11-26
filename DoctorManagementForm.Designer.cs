namespace HospitalRegistrationSystem
{
    
    partial class DoctorManagementForm : System.Windows.Forms.Form 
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
            this.txtDocFirstName = new System.Windows.Forms.TextBox();
            this.txtDocLastName = new System.Windows.Forms.TextBox();
            this.txtDocSpecialization = new System.Windows.Forms.TextBox();
            this.txtDocPhone = new System.Windows.Forms.TextBox();
            this.txtDocEmail = new System.Windows.Forms.TextBox();
            this.btnSaveDoctor = new System.Windows.Forms.Button();
            this.dgvDoctors = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDocFirstName
            // 
            this.txtDocFirstName.Location = new System.Drawing.Point(12, 24);
            this.txtDocFirstName.Name = "txtDocFirstName";
            this.txtDocFirstName.Size = new System.Drawing.Size(150, 20);
            this.txtDocFirstName.TabIndex = 0;
            this.txtDocFirstName.Text = "Doctor First Name";
            // 
            // txtDocLastName
            // 
            this.txtDocLastName.Location = new System.Drawing.Point(12, 63);
            this.txtDocLastName.Name = "txtDocLastName";
            this.txtDocLastName.Size = new System.Drawing.Size(150, 20);
            this.txtDocLastName.TabIndex = 1;
            this.txtDocLastName.Text = "Doctor Last Name";
            // 
            // txtDocSpecialization
            // 
            this.txtDocSpecialization.Location = new System.Drawing.Point(12, 113);
            this.txtDocSpecialization.Name = "txtDocSpecialization";
            this.txtDocSpecialization.Size = new System.Drawing.Size(150, 20);
            this.txtDocSpecialization.TabIndex = 2;
            this.txtDocSpecialization.Text = "Specialization";
            // 
            // txtDocPhone
            // 
            this.txtDocPhone.Location = new System.Drawing.Point(12, 174);
            this.txtDocPhone.Name = "txtDocPhone";
            this.txtDocPhone.Size = new System.Drawing.Size(150, 20);
            this.txtDocPhone.TabIndex = 3;
            this.txtDocPhone.Text = "Phone Number";
            // 
            // txtDocEmail
            // 
            this.txtDocEmail.Location = new System.Drawing.Point(12, 226);
            this.txtDocEmail.Name = "txtDocEmail";
            this.txtDocEmail.Size = new System.Drawing.Size(150, 20);
            this.txtDocEmail.TabIndex = 4;
            this.txtDocEmail.Text = "Email Address";
            // 
            // btnSaveDoctor
            // 
            this.btnSaveDoctor.Location = new System.Drawing.Point(27, 271);
            this.btnSaveDoctor.Name = "btnSaveDoctor";
            this.btnSaveDoctor.Size = new System.Drawing.Size(115, 30);
            this.btnSaveDoctor.TabIndex = 5;
            this.btnSaveDoctor.Text = "Save Doctor Record";
            this.btnSaveDoctor.UseVisualStyleBackColor = true;
            // 
            // dgvDoctors
            // 
            this.dgvDoctors.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvDoctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoctors.Location = new System.Drawing.Point(200, 24);
            this.dgvDoctors.Name = "dgvDoctors";
            this.dgvDoctors.Size = new System.Drawing.Size(588, 277);
            this.dgvDoctors.TabIndex = 6;
            // 
            // DoctorManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(800, 320);
            this.Controls.Add(this.dgvDoctors);
            this.Controls.Add(this.btnSaveDoctor);
            this.Controls.Add(this.txtDocEmail);
            this.Controls.Add(this.txtDocPhone);
            this.Controls.Add(this.txtDocSpecialization);
            this.Controls.Add(this.txtDocLastName);
            this.Controls.Add(this.txtDocFirstName);
            this.Name = "DoctorManagementForm";
            this.Text = "Doctor Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDocFirstName;
        private System.Windows.Forms.TextBox txtDocLastName;
        private System.Windows.Forms.TextBox txtDocSpecialization;
        private System.Windows.Forms.TextBox txtDocPhone;
        private System.Windows.Forms.TextBox txtDocEmail;
        private System.Windows.Forms.Button btnSaveDoctor;
        private System.Windows.Forms.DataGridView dgvDoctors;
    }
}