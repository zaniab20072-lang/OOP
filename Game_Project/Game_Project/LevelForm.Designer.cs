namespace Game_Project
{
    partial class LevelForm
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
            lblText = new Label();
            btnGo = new Button();
            SuspendLayout();
            // 
            // lblText
            // 
            lblText.Font = new Font("Showcard Gothic", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblText.Location = new Point(311, 209);
            lblText.Name = "lblText";
            lblText.Size = new Size(325, 96);
            lblText.TabIndex = 0;
            lblText.Text = " Label";
            lblText.Click += lblText_Click;
            // 
            // btnGo
            // 
            btnGo.DialogResult = DialogResult.OK;
            btnGo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGo.Location = new Point(311, 320);
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(158, 48);
            btnGo.TabIndex = 1;
            btnGo.Text = "GO";
            btnGo.UseVisualStyleBackColor = true;
            // 
            // LevelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.LevelImg;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGo);
            Controls.Add(lblText);
            Name = "LevelForm";
            Text = "LevelForm";
            ResumeLayout(false);
        }

        #endregion

        private Label lblText;
        private Button btnGo;
    }
}