namespace Calculator_Pawelski
{
    partial class FormSteps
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
            this.buttonClose = new System.Windows.Forms.Button();
            this.listBoxSteps = new System.Windows.Forms.ListBox();
            this.comboBoxExpressions = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // buttonClose
            // 
            this.buttonClose.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonClose.Location = new System.Drawing.Point(103, 256);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 0;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // listBoxSteps
            // 
            this.listBoxSteps.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxSteps.FormattingEnabled = true;
            this.listBoxSteps.ItemHeight = 15;
            this.listBoxSteps.Location = new System.Drawing.Point(15, 51);
            this.listBoxSteps.Name = "listBoxSteps";
            this.listBoxSteps.Size = new System.Drawing.Size(251, 199);
            this.listBoxSteps.TabIndex = 1;
            // 
            // comboBoxExpressions
            // 
            this.comboBoxExpressions.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxExpressions.FormattingEnabled = true;
            this.comboBoxExpressions.Location = new System.Drawing.Point(15, 22);
            this.comboBoxExpressions.Name = "comboBoxExpressions";
            this.comboBoxExpressions.Size = new System.Drawing.Size(251, 23);
            this.comboBoxExpressions.TabIndex = 2;
            this.comboBoxExpressions.SelectedIndexChanged += new System.EventHandler(this.comboBoxExpressions_SelectedIndexChanged);
            // 
            // FormSteps
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(281, 301);
            this.Controls.Add(this.comboBoxExpressions);
            this.Controls.Add(this.listBoxSteps);
            this.Controls.Add(this.buttonClose);
            this.Name = "FormSteps";
            this.Text = "Steps";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.ListBox listBoxSteps;
        private System.Windows.Forms.ComboBox comboBoxExpressions;
    }
}