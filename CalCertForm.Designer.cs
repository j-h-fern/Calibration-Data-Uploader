namespace Sen_load
{
    partial class CalCertForm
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
            this.EquipListBox = new System.Windows.Forms.ComboBox();
            this.DeBugTextBox = new System.Windows.Forms.TextBox();
            this.DeBugButton = new System.Windows.Forms.Button();
            this.CertTypeListBox = new System.Windows.Forms.ComboBox();
            this.SuplierListBox = new System.Windows.Forms.ComboBox();
            this.AproverListBox = new System.Windows.Forms.ComboBox();
            this.RefNoBox = new System.Windows.Forms.TextBox();
            this.TestEquipmentLable = new System.Windows.Forms.Label();
            this.RefNoLable = new System.Windows.Forms.Label();
            this.CompletionDateSelector = new System.Windows.Forms.DateTimePicker();
            this.CErtTypeLable = new System.Windows.Forms.Label();
            this.CompletionDatelable = new System.Windows.Forms.Label();
            this.SuplierLable = new System.Windows.Forms.Label();
            this.ApproverLabel = new System.Windows.Forms.Label();
            this.Freqlabel = new System.Windows.Forms.Label();
            this.FreqBox = new System.Windows.Forms.TextBox();
            this.YearsRadioButton = new System.Windows.Forms.RadioButton();
            this.MonthsRadioButton = new System.Windows.Forms.RadioButton();
            this.CreateEntryButton = new System.Windows.Forms.Button();
            this.UpdatePreviousCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // EquipListBox
            // 
            this.EquipListBox.AllowDrop = true;
            this.EquipListBox.FormattingEnabled = true;
            this.EquipListBox.Location = new System.Drawing.Point(12, 37);
            this.EquipListBox.Name = "EquipListBox";
            this.EquipListBox.Size = new System.Drawing.Size(233, 21);
            this.EquipListBox.TabIndex = 0;
            // 
            // DeBugTextBox
            // 
            this.DeBugTextBox.Location = new System.Drawing.Point(12, 283);
            this.DeBugTextBox.Multiline = true;
            this.DeBugTextBox.Name = "DeBugTextBox";
            this.DeBugTextBox.Size = new System.Drawing.Size(1076, 128);
            this.DeBugTextBox.TabIndex = 1;
            // 
            // DeBugButton
            // 
            this.DeBugButton.Location = new System.Drawing.Point(12, 244);
            this.DeBugButton.Name = "DeBugButton";
            this.DeBugButton.Size = new System.Drawing.Size(106, 23);
            this.DeBugButton.TabIndex = 3;
            this.DeBugButton.Text = "DeBugButton";
            this.DeBugButton.UseVisualStyleBackColor = true;
            this.DeBugButton.Click += new System.EventHandler(this.DeBugClick);
            // 
            // CertTypeListBox
            // 
            this.CertTypeListBox.AllowDrop = true;
            this.CertTypeListBox.FormattingEnabled = true;
            this.CertTypeListBox.Location = new System.Drawing.Point(251, 37);
            this.CertTypeListBox.Name = "CertTypeListBox";
            this.CertTypeListBox.Size = new System.Drawing.Size(233, 21);
            this.CertTypeListBox.TabIndex = 4;
            this.CertTypeListBox.SelectedIndexChanged += new System.EventHandler(this.CertTypeListBox_SelectedIndexChanged);
            // 
            // SuplierListBox
            // 
            this.SuplierListBox.AllowDrop = true;
            this.SuplierListBox.FormattingEnabled = true;
            this.SuplierListBox.Location = new System.Drawing.Point(12, 87);
            this.SuplierListBox.Name = "SuplierListBox";
            this.SuplierListBox.Size = new System.Drawing.Size(233, 21);
            this.SuplierListBox.TabIndex = 5;
            // 
            // AproverListBox
            // 
            this.AproverListBox.AllowDrop = true;
            this.AproverListBox.FormattingEnabled = true;
            this.AproverListBox.Location = new System.Drawing.Point(251, 87);
            this.AproverListBox.Name = "AproverListBox";
            this.AproverListBox.Size = new System.Drawing.Size(233, 21);
            this.AproverListBox.TabIndex = 6;
            this.AproverListBox.SelectedIndexChanged += new System.EventHandler(this.AproverListBox_SelectedIndexChanged);
            // 
            // RefNoBox
            // 
            this.RefNoBox.Location = new System.Drawing.Point(490, 37);
            this.RefNoBox.Name = "RefNoBox";
            this.RefNoBox.Size = new System.Drawing.Size(179, 20);
            this.RefNoBox.TabIndex = 7;
            // 
            // TestEquipmentLable
            // 
            this.TestEquipmentLable.AutoSize = true;
            this.TestEquipmentLable.Location = new System.Drawing.Point(12, 21);
            this.TestEquipmentLable.Name = "TestEquipmentLable";
            this.TestEquipmentLable.Size = new System.Drawing.Size(81, 13);
            this.TestEquipmentLable.TabIndex = 8;
            this.TestEquipmentLable.Text = "Test Equipment";
            // 
            // RefNoLable
            // 
            this.RefNoLable.AutoSize = true;
            this.RefNoLable.Location = new System.Drawing.Point(487, 21);
            this.RefNoLable.Name = "RefNoLable";
            this.RefNoLable.Size = new System.Drawing.Size(97, 13);
            this.RefNoLable.TabIndex = 9;
            this.RefNoLable.Text = "Reference Number";
            // 
            // CompletionDateSelector
            // 
            this.CompletionDateSelector.Location = new System.Drawing.Point(493, 88);
            this.CompletionDateSelector.Name = "CompletionDateSelector";
            this.CompletionDateSelector.Size = new System.Drawing.Size(179, 20);
            this.CompletionDateSelector.TabIndex = 10;
            // 
            // CErtTypeLable
            // 
            this.CErtTypeLable.AutoSize = true;
            this.CErtTypeLable.Location = new System.Drawing.Point(251, 21);
            this.CErtTypeLable.Name = "CErtTypeLable";
            this.CErtTypeLable.Size = new System.Drawing.Size(77, 13);
            this.CErtTypeLable.TabIndex = 11;
            this.CErtTypeLable.Text = "Certificate type";
            // 
            // CompletionDatelable
            // 
            this.CompletionDatelable.AutoSize = true;
            this.CompletionDatelable.Location = new System.Drawing.Point(490, 73);
            this.CompletionDatelable.Name = "CompletionDatelable";
            this.CompletionDatelable.Size = new System.Drawing.Size(85, 13);
            this.CompletionDatelable.TabIndex = 12;
            this.CompletionDatelable.Text = "Completion Date";
            // 
            // SuplierLable
            // 
            this.SuplierLable.AutoSize = true;
            this.SuplierLable.Location = new System.Drawing.Point(12, 72);
            this.SuplierLable.Name = "SuplierLable";
            this.SuplierLable.Size = new System.Drawing.Size(45, 13);
            this.SuplierLable.TabIndex = 13;
            this.SuplierLable.Text = "Supplier";
            // 
            // ApproverLabel
            // 
            this.ApproverLabel.AutoSize = true;
            this.ApproverLabel.Location = new System.Drawing.Point(251, 73);
            this.ApproverLabel.Name = "ApproverLabel";
            this.ApproverLabel.Size = new System.Drawing.Size(68, 13);
            this.ApproverLabel.TabIndex = 14;
            this.ApproverLabel.Text = "Approved By";
            // 
            // Freqlabel
            // 
            this.Freqlabel.AutoSize = true;
            this.Freqlabel.Location = new System.Drawing.Point(9, 119);
            this.Freqlabel.Name = "Freqlabel";
            this.Freqlabel.Size = new System.Drawing.Size(57, 13);
            this.Freqlabel.TabIndex = 16;
            this.Freqlabel.Text = "Frequency";
            // 
            // FreqBox
            // 
            this.FreqBox.Location = new System.Drawing.Point(12, 135);
            this.FreqBox.Name = "FreqBox";
            this.FreqBox.Size = new System.Drawing.Size(179, 20);
            this.FreqBox.TabIndex = 15;
            // 
            // YearsRadioButton
            // 
            this.YearsRadioButton.AutoSize = true;
            this.YearsRadioButton.Location = new System.Drawing.Point(197, 125);
            this.YearsRadioButton.Name = "YearsRadioButton";
            this.YearsRadioButton.Size = new System.Drawing.Size(52, 17);
            this.YearsRadioButton.TabIndex = 17;
            this.YearsRadioButton.TabStop = true;
            this.YearsRadioButton.Text = "Years";
            this.YearsRadioButton.UseVisualStyleBackColor = true;
            // 
            // MonthsRadioButton
            // 
            this.MonthsRadioButton.AutoSize = true;
            this.MonthsRadioButton.Location = new System.Drawing.Point(197, 148);
            this.MonthsRadioButton.Name = "MonthsRadioButton";
            this.MonthsRadioButton.Size = new System.Drawing.Size(60, 17);
            this.MonthsRadioButton.TabIndex = 18;
            this.MonthsRadioButton.TabStop = true;
            this.MonthsRadioButton.Text = "Months";
            this.MonthsRadioButton.UseVisualStyleBackColor = true;
            // 
            // CreateEntryButton
            // 
            this.CreateEntryButton.Location = new System.Drawing.Point(12, 193);
            this.CreateEntryButton.Name = "CreateEntryButton";
            this.CreateEntryButton.Size = new System.Drawing.Size(75, 23);
            this.CreateEntryButton.TabIndex = 19;
            this.CreateEntryButton.Text = "Create Entry";
            this.CreateEntryButton.UseVisualStyleBackColor = true;
            this.CreateEntryButton.Click += new System.EventHandler(this.UploadCert);
            // 
            // UpdatePreviousCheckBox
            // 
            this.UpdatePreviousCheckBox.AutoSize = true;
            this.UpdatePreviousCheckBox.Location = new System.Drawing.Point(15, 168);
            this.UpdatePreviousCheckBox.Name = "UpdatePreviousCheckBox";
            this.UpdatePreviousCheckBox.Size = new System.Drawing.Size(154, 17);
            this.UpdatePreviousCheckBox.TabIndex = 20;
            this.UpdatePreviousCheckBox.Text = "Renew Previous Certificate";
            this.UpdatePreviousCheckBox.UseVisualStyleBackColor = true;
            // 
            // CalCertForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(709, 450);
            this.Controls.Add(this.UpdatePreviousCheckBox);
            this.Controls.Add(this.CreateEntryButton);
            this.Controls.Add(this.MonthsRadioButton);
            this.Controls.Add(this.YearsRadioButton);
            this.Controls.Add(this.Freqlabel);
            this.Controls.Add(this.FreqBox);
            this.Controls.Add(this.ApproverLabel);
            this.Controls.Add(this.SuplierLable);
            this.Controls.Add(this.CompletionDatelable);
            this.Controls.Add(this.CErtTypeLable);
            this.Controls.Add(this.CompletionDateSelector);
            this.Controls.Add(this.RefNoLable);
            this.Controls.Add(this.TestEquipmentLable);
            this.Controls.Add(this.RefNoBox);
            this.Controls.Add(this.AproverListBox);
            this.Controls.Add(this.SuplierListBox);
            this.Controls.Add(this.CertTypeListBox);
            this.Controls.Add(this.DeBugButton);
            this.Controls.Add(this.DeBugTextBox);
            this.Controls.Add(this.EquipListBox);
            this.Name = "CalCertForm";
            this.Text = "CalCertForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox EquipListBox;
        private System.Windows.Forms.TextBox DeBugTextBox;
        private System.Windows.Forms.Button DeBugButton;
        private System.Windows.Forms.ComboBox CertTypeListBox;
        private System.Windows.Forms.ComboBox SuplierListBox;
        private System.Windows.Forms.ComboBox AproverListBox;
        private System.Windows.Forms.TextBox RefNoBox;
        private System.Windows.Forms.Label TestEquipmentLable;
        private System.Windows.Forms.Label RefNoLable;
        private System.Windows.Forms.DateTimePicker CompletionDateSelector;
        private System.Windows.Forms.Label CErtTypeLable;
        private System.Windows.Forms.Label CompletionDatelable
            ;
        private System.Windows.Forms.Label SuplierLable;
        private System.Windows.Forms.Label ApproverLabel;
        private System.Windows.Forms.Label Freqlabel;
        private System.Windows.Forms.TextBox FreqBox;
        private System.Windows.Forms.RadioButton YearsRadioButton;
        private System.Windows.Forms.RadioButton MonthsRadioButton;
        private System.Windows.Forms.Button CreateEntryButton;
        private System.Windows.Forms.CheckBox UpdatePreviousCheckBox;
    }
}