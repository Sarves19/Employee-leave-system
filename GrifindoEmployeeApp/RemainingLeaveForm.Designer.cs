namespace GrifindoEmployeeApp
{
    partial class RemainingLeaveForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAnnualLeave = new System.Windows.Forms.TextBox();
            this.txtCasualLeave = new System.Windows.Forms.TextBox();
            this.txtSickLeave = new System.Windows.Forms.TextBox();
            this.btnLoadRemaining = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(164, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(480, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Check For Your Own Leave";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(83, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(230, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Annual Leave Remaining";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(83, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(230, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Casual Leave Remaining";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(91, 241);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(206, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Sick Leave Remaining";
            // 
            // txtAnnualLeave
            // 
            this.txtAnnualLeave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAnnualLeave.Location = new System.Drawing.Point(451, 122);
            this.txtAnnualLeave.Name = "txtAnnualLeave";
            this.txtAnnualLeave.ReadOnly = true;
            this.txtAnnualLeave.Size = new System.Drawing.Size(100, 30);
            this.txtAnnualLeave.TabIndex = 4;
            // 
            // txtCasualLeave
            // 
            this.txtCasualLeave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCasualLeave.Location = new System.Drawing.Point(451, 183);
            this.txtCasualLeave.Name = "txtCasualLeave";
            this.txtCasualLeave.ReadOnly = true;
            this.txtCasualLeave.Size = new System.Drawing.Size(100, 30);
            this.txtCasualLeave.TabIndex = 5;
            this.txtCasualLeave.TextChanged += new System.EventHandler(this.txtCasualLeave_TextChanged);
            // 
            // txtSickLeave
            // 
            this.txtSickLeave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSickLeave.Location = new System.Drawing.Point(451, 241);
            this.txtSickLeave.Name = "txtSickLeave";
            this.txtSickLeave.ReadOnly = true;
            this.txtSickLeave.Size = new System.Drawing.Size(100, 30);
            this.txtSickLeave.TabIndex = 6;
            // 
            // btnLoadRemaining
            // 
            this.btnLoadRemaining.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadRemaining.Location = new System.Drawing.Point(245, 323);
            this.btnLoadRemaining.Name = "btnLoadRemaining";
            this.btnLoadRemaining.Size = new System.Drawing.Size(306, 56);
            this.btnLoadRemaining.TabIndex = 7;
            this.btnLoadRemaining.Text = "Load Remaining Leave";
            this.btnLoadRemaining.UseVisualStyleBackColor = true;
            this.btnLoadRemaining.Click += new System.EventHandler(this.btnLoadRemaining_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(609, 323);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(131, 56);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // RemainingLeaveForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(807, 423);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnLoadRemaining);
            this.Controls.Add(this.txtSickLeave);
            this.Controls.Add(this.txtCasualLeave);
            this.Controls.Add(this.txtAnnualLeave);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "RemainingLeaveForm";
            this.Text = "RemainingLeaveForm";
            this.Load += new System.EventHandler(this.RemainingLeaveForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAnnualLeave;
        private System.Windows.Forms.TextBox txtCasualLeave;
        private System.Windows.Forms.TextBox txtSickLeave;
        private System.Windows.Forms.Button btnLoadRemaining;
        private System.Windows.Forms.Button btnClose;
    }
}