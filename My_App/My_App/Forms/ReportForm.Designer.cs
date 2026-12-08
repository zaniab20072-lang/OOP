namespace My_App.Forms
{
    partial class ReportForm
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
            this.btnEventReport = new System.Windows.Forms.Button();
            this.btnArtistReport = new System.Windows.Forms.Button();
            this.btnSortevents = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.txtReport = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEventReport
            // 
            this.btnEventReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEventReport.Location = new System.Drawing.Point(106, 140);
            this.btnEventReport.Name = "btnEventReport";
            this.btnEventReport.Size = new System.Drawing.Size(274, 33);
            this.btnEventReport.TabIndex = 0;
            this.btnEventReport.Text = "Event Report";
            this.btnEventReport.UseVisualStyleBackColor = true;
            this.btnEventReport.Click += new System.EventHandler(this.btnEventReport_Click);
            // 
            // btnArtistReport
            // 
            this.btnArtistReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnArtistReport.Location = new System.Drawing.Point(106, 203);
            this.btnArtistReport.Name = "btnArtistReport";
            this.btnArtistReport.Size = new System.Drawing.Size(274, 33);
            this.btnArtistReport.TabIndex = 1;
            this.btnArtistReport.Text = "Artist Report";
            this.btnArtistReport.UseVisualStyleBackColor = true;
            this.btnArtistReport.Click += new System.EventHandler(this.btnArtistReport_Click);
            // 
            // btnSortevents
            // 
            this.btnSortevents.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSortevents.Location = new System.Drawing.Point(449, 139);
            this.btnSortevents.Name = "btnSortevents";
            this.btnSortevents.Size = new System.Drawing.Size(281, 34);
            this.btnSortevents.TabIndex = 2;
            this.btnSortevents.Text = "Events By Price (highest to lowest)";
            this.btnSortevents.UseVisualStyleBackColor = true;
            this.btnSortevents.Click += new System.EventHandler(this.btnSortevents_Click);
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(449, 202);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(281, 34);
            this.btnBack.TabIndex = 3;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // txtReport
            // 
            this.txtReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReport.Location = new System.Drawing.Point(62, 275);
            this.txtReport.Multiline = true;
            this.txtReport.Name = "txtReport";
            this.txtReport.ReadOnly = true;
            this.txtReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReport.Size = new System.Drawing.Size(751, 167);
            this.txtReport.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(244, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(350, 24);
            this.label1.TabIndex = 5;
            this.label1.Text = "Report of every inch is ready Madam !";
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(872, 473);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtReport);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnSortevents);
            this.Controls.Add(this.btnArtistReport);
            this.Controls.Add(this.btnEventReport);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEventReport;
        private System.Windows.Forms.Button btnArtistReport;
        private System.Windows.Forms.Button btnSortevents;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.TextBox txtReport;
        private System.Windows.Forms.Label label1;
    }
}