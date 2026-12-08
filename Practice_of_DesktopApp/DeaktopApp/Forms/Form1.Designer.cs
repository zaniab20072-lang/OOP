namespace DeaktopApp.Forms
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            totalLabel = new Label();
            textBox1 = new TextBox();
            priceBox = new TextBox();
            itemsBox = new TextBox();
            calculateButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.IndianRed;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(217, 18);
            label1.Name = "label1";
            label1.Size = new Size(316, 40);
            label1.TabIndex = 0;
            label1.Text = "Welcome To My Store";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 95);
            label2.Name = "label2";
            label2.Size = new Size(114, 15);
            label2.TabIndex = 1;
            label2.Text = "Enter Product Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 131);
            label3.Name = "label3";
            label3.Size = new Size(108, 15);
            label3.TabIndex = 2;
            label3.Text = "Enter Product Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(58, 166);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 3;
            label4.Text = "Item";
            // 
            // totalLabel
            // 
            totalLabel.AutoSize = true;
            totalLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalLabel.Location = new Point(224, 220);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new Size(60, 21);
            totalLabel.TabIndex = 4;
            totalLabel.Text = "Total : ";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(224, 92);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(247, 23);
            textBox1.TabIndex = 5;
            // 
            // priceBox
            // 
            priceBox.Location = new Point(224, 128);
            priceBox.Name = "priceBox";
            priceBox.Size = new Size(247, 23);
            priceBox.TabIndex = 6;
            priceBox.KeyUp += priceBox_KeyUp;
            // 
            // itemsBox
            // 
            itemsBox.Location = new Point(224, 166);
            itemsBox.Name = "itemsBox";
            itemsBox.Size = new Size(247, 23);
            itemsBox.TabIndex = 7;
            itemsBox.KeyUp += itemsBox_KeyUp;
            // 
            // calculateButton
            // 
            calculateButton.Location = new Point(396, 220);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(75, 23);
            calculateButton.TabIndex = 8;
            calculateButton.Text = "Calculate";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 369);
            Controls.Add(calculateButton);
            Controls.Add(itemsBox);
            Controls.Add(priceBox);
            Controls.Add(textBox1);
            Controls.Add(totalLabel);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label totalLabel;
        private TextBox textBox1;
        private TextBox priceBox;
        private TextBox itemsBox;
        private Button calculateButton;
    }
}