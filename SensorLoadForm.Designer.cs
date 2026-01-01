namespace Sen_load
{
    partial class SensorLoadForm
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
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.button1 = new System.Windows.Forms.Button();
            this.deBugTextBox = new System.Windows.Forms.TextBox();
            this.ResultCheckBox = new System.Windows.Forms.CheckBox();
            this.CorrectionCheckBox = new System.Windows.Forms.CheckBox();
            this.SnFactorCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(7, 148);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Select File";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.selectButton_Click);
            // 
            // deBugTextBox
            // 
            this.deBugTextBox.Location = new System.Drawing.Point(240, 21);
            this.deBugTextBox.Multiline = true;
            this.deBugTextBox.Name = "deBugTextBox";
            this.deBugTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.deBugTextBox.Size = new System.Drawing.Size(327, 402);
            this.deBugTextBox.TabIndex = 3;
            // 
            // ResultCheckBox
            // 
            this.ResultCheckBox.AutoSize = true;
            this.ResultCheckBox.Location = new System.Drawing.Point(7, 20);
            this.ResultCheckBox.Name = "ResultCheckBox";
            this.ResultCheckBox.Size = new System.Drawing.Size(88, 17);
            this.ResultCheckBox.TabIndex = 1;
            this.ResultCheckBox.Text = "Load Results";
            this.ResultCheckBox.UseVisualStyleBackColor = true;
            // 
            // CorrectionCheckBox
            // 
            this.CorrectionCheckBox.AutoSize = true;
            this.CorrectionCheckBox.Location = new System.Drawing.Point(7, 55);
            this.CorrectionCheckBox.Name = "CorrectionCheckBox";
            this.CorrectionCheckBox.Size = new System.Drawing.Size(106, 17);
            this.CorrectionCheckBox.TabIndex = 2;
            this.CorrectionCheckBox.Text = "Load Corrections";
            this.CorrectionCheckBox.UseVisualStyleBackColor = true;
            // 
            // SnFactorCheckBox
            // 
            this.SnFactorCheckBox.AutoSize = true;
            this.SnFactorCheckBox.Location = new System.Drawing.Point(7, 90);
            this.SnFactorCheckBox.Name = "SnFactorCheckBox";
            this.SnFactorCheckBox.Size = new System.Drawing.Size(106, 17);
            this.SnFactorCheckBox.TabIndex = 3;
            this.SnFactorCheckBox.Text = "Load SN Factors";
            this.SnFactorCheckBox.UseVisualStyleBackColor = true;
            // 
            // SensorLoadForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 450);
            this.Controls.Add(this.CorrectionCheckBox);
            this.Controls.Add(this.ResultCheckBox);
            this.Controls.Add(this.SnFactorCheckBox);
            this.Controls.Add(this.deBugTextBox);
            this.Controls.Add(this.button1);
            this.Name = "SensorLoadForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox deBugTextBox;
        private System.Windows.Forms.CheckBox ResultCheckBox;
        private System.Windows.Forms.CheckBox CorrectionCheckBox;
        private System.Windows.Forms.CheckBox SnFactorCheckBox;
    }
}

