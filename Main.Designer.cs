namespace Sen_load
{
    partial class Main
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
            this.UploadResutltsButton = new System.Windows.Forms.Button();
            this.NewCalCertButton = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // UploadResutltsButton
            // 
            this.UploadResutltsButton.Location = new System.Drawing.Point(3, 32);
            this.UploadResutltsButton.Name = "UploadResutltsButton";
            this.UploadResutltsButton.Size = new System.Drawing.Size(128, 23);
            this.UploadResutltsButton.TabIndex = 1;
            this.UploadResutltsButton.Text = "Add Results";
            this.UploadResutltsButton.UseVisualStyleBackColor = true;
            this.UploadResutltsButton.Click += new System.EventHandler(this.OpenAddResultsAndCorrections);
            // 
            // NewCalCertButton
            // 
            this.NewCalCertButton.Location = new System.Drawing.Point(3, 3);
            this.NewCalCertButton.Name = "NewCalCertButton";
            this.NewCalCertButton.Size = new System.Drawing.Size(128, 23);
            this.NewCalCertButton.TabIndex = 0;
            this.NewCalCertButton.Text = "New Calibration";
            this.NewCalCertButton.UseVisualStyleBackColor = true;
            this.NewCalCertButton.Click += new System.EventHandler(this.OpenNewCalCertFrm);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.NewCalCertButton);
            this.flowLayoutPanel1.Controls.Add(this.UploadResutltsButton);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 1);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(158, 555);
            this.flowLayoutPanel1.TabIndex = 3;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(922, 555);
            this.Controls.Add(this.flowLayoutPanel1);
            this.IsMdiContainer = true;
            this.Name = "Main";
            this.Text = "Calibration Lab App";
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button UploadResutltsButton;
        private System.Windows.Forms.Button NewCalCertButton;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}