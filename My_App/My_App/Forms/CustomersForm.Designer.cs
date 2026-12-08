namespace My_App.Forms
{
    partial class CustomersForm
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
            this.btnViewEvents = new System.Windows.Forms.Button();
            this.btnBookTickets = new System.Windows.Forms.Button();
            this.btnGenerateTciket = new System.Windows.Forms.Button();
            this.btnCancelSeats = new System.Windows.Forms.Button();
            this.btnGiveFeedBack = new System.Windows.Forms.Button();
            this.BtnViewArtists = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSearchEvent = new System.Windows.Forms.Button();
            this.btnFacilities = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(217, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(421, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome Customers to our System";
            // 
            // btnViewEvents
            // 
            this.btnViewEvents.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewEvents.Location = new System.Drawing.Point(41, 154);
            this.btnViewEvents.Name = "btnViewEvents";
            this.btnViewEvents.Size = new System.Drawing.Size(229, 51);
            this.btnViewEvents.TabIndex = 1;
            this.btnViewEvents.Text = "View Events";
            this.btnViewEvents.UseVisualStyleBackColor = true;
            this.btnViewEvents.Click += new System.EventHandler(this.btnViewEvents_Click);
            // 
            // btnBookTickets
            // 
            this.btnBookTickets.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBookTickets.Location = new System.Drawing.Point(41, 253);
            this.btnBookTickets.Name = "btnBookTickets";
            this.btnBookTickets.Size = new System.Drawing.Size(229, 52);
            this.btnBookTickets.TabIndex = 2;
            this.btnBookTickets.Text = "Book Tickets";
            this.btnBookTickets.UseVisualStyleBackColor = true;
            this.btnBookTickets.Click += new System.EventHandler(this.btnBookTickets_Click);
            // 
            // btnGenerateTciket
            // 
            this.btnGenerateTciket.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateTciket.Location = new System.Drawing.Point(41, 353);
            this.btnGenerateTciket.Name = "btnGenerateTciket";
            this.btnGenerateTciket.Size = new System.Drawing.Size(229, 51);
            this.btnGenerateTciket.TabIndex = 3;
            this.btnGenerateTciket.Text = "Generate Ticket";
            this.btnGenerateTciket.UseVisualStyleBackColor = true;
            this.btnGenerateTciket.Click += new System.EventHandler(this.btnGenerateTciket_Click);
            // 
            // btnCancelSeats
            // 
            this.btnCancelSeats.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelSeats.Location = new System.Drawing.Point(320, 154);
            this.btnCancelSeats.Name = "btnCancelSeats";
            this.btnCancelSeats.Size = new System.Drawing.Size(227, 51);
            this.btnCancelSeats.TabIndex = 4;
            this.btnCancelSeats.Text = "Cancel Seats";
            this.btnCancelSeats.UseVisualStyleBackColor = true;
            this.btnCancelSeats.Click += new System.EventHandler(this.btnCancelSeats_Click);
            // 
            // btnGiveFeedBack
            // 
            this.btnGiveFeedBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiveFeedBack.Location = new System.Drawing.Point(320, 253);
            this.btnGiveFeedBack.Name = "btnGiveFeedBack";
            this.btnGiveFeedBack.Size = new System.Drawing.Size(227, 52);
            this.btnGiveFeedBack.TabIndex = 5;
            this.btnGiveFeedBack.Text = "Give FeedBack";
            this.btnGiveFeedBack.UseVisualStyleBackColor = true;
            this.btnGiveFeedBack.Click += new System.EventHandler(this.btnGiveFeedBack_Click);
            // 
            // BtnViewArtists
            // 
            this.BtnViewArtists.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnViewArtists.Location = new System.Drawing.Point(320, 353);
            this.BtnViewArtists.Name = "BtnViewArtists";
            this.BtnViewArtists.Size = new System.Drawing.Size(227, 51);
            this.BtnViewArtists.TabIndex = 6;
            this.BtnViewArtists.Text = "View Artists";
            this.BtnViewArtists.UseVisualStyleBackColor = true;
            this.BtnViewArtists.Click += new System.EventHandler(this.BtnViewArtists_Click);
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(596, 353);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(232, 51);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnSearchEvent
            // 
            this.btnSearchEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchEvent.Location = new System.Drawing.Point(596, 154);
            this.btnSearchEvent.Name = "btnSearchEvent";
            this.btnSearchEvent.Size = new System.Drawing.Size(232, 51);
            this.btnSearchEvent.TabIndex = 8;
            this.btnSearchEvent.Text = "Search Event";
            this.btnSearchEvent.UseVisualStyleBackColor = true;
            this.btnSearchEvent.Click += new System.EventHandler(this.btnSearchEvent_Click);
            // 
            // btnFacilities
            // 
            this.btnFacilities.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacilities.Location = new System.Drawing.Point(596, 253);
            this.btnFacilities.Name = "btnFacilities";
            this.btnFacilities.Size = new System.Drawing.Size(232, 52);
            this.btnFacilities.TabIndex = 9;
            this.btnFacilities.Text = "View Free Facilities of Events";
            this.btnFacilities.UseVisualStyleBackColor = true;
            this.btnFacilities.Click += new System.EventHandler(this.btnFacilities_Click);
            // 
            // CustomersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(875, 501);
            this.Controls.Add(this.btnFacilities);
            this.Controls.Add(this.btnSearchEvent);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.BtnViewArtists);
            this.Controls.Add(this.btnGiveFeedBack);
            this.Controls.Add(this.btnCancelSeats);
            this.Controls.Add(this.btnGenerateTciket);
            this.Controls.Add(this.btnBookTickets);
            this.Controls.Add(this.btnViewEvents);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomersForm";
            this.Text = "Customers Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnViewEvents;
        private System.Windows.Forms.Button btnBookTickets;
        private System.Windows.Forms.Button btnGenerateTciket;
        private System.Windows.Forms.Button btnCancelSeats;
        private System.Windows.Forms.Button btnGiveFeedBack;
        private System.Windows.Forms.Button BtnViewArtists;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSearchEvent;
        private System.Windows.Forms.Button btnFacilities;
    }
}