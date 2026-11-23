namespace Frary_F26_DogWalker
{
    partial class Form2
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
            txtDogWalkPrice = new TextBox();
            txtDogParkPrice = new TextBox();
            label3 = new Label();
            txtPetSittingPrice = new TextBox();
            label4 = new Label();
            lblError = new Label();
            btnReturn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(87, 32);
            label1.Name = "label1";
            label1.Size = new Size(161, 21);
            label1.TabIndex = 0;
            label1.Text = "Pet Service Settings";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 109);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 1;
            label2.Text = "Dog Walk Price";
            // 
            // txtDogWalkPrice
            // 
            txtDogWalkPrice.Location = new Point(161, 111);
            txtDogWalkPrice.Name = "txtDogWalkPrice";
            txtDogWalkPrice.Size = new Size(100, 23);
            txtDogWalkPrice.TabIndex = 2;
            // 
            // txtDogParkPrice
            // 
            txtDogParkPrice.Location = new Point(161, 154);
            txtDogParkPrice.Name = "txtDogParkPrice";
            txtDogParkPrice.Size = new Size(100, 23);
            txtDogParkPrice.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 154);
            label3.Name = "label3";
            label3.Size = new Size(84, 15);
            label3.TabIndex = 3;
            label3.Text = "Dog Park Price";
            // 
            // txtPetSittingPrice
            // 
            txtPetSittingPrice.Location = new Point(161, 203);
            txtPetSittingPrice.Name = "txtPetSittingPrice";
            txtPetSittingPrice.Size = new Size(100, 23);
            txtPetSittingPrice.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 201);
            label4.Name = "label4";
            label4.Size = new Size(90, 15);
            label4.TabIndex = 5;
            label4.Text = "Pet Sitting Price";
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(113, 256);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 7;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(113, 293);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(75, 23);
            btnReturn.TabIndex = 8;
            btnReturn.Text = "&Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(328, 382);
            Controls.Add(btnReturn);
            Controls.Add(lblError);
            Controls.Add(txtPetSittingPrice);
            Controls.Add(label4);
            Controls.Add(txtDogParkPrice);
            Controls.Add(label3);
            Controls.Add(txtDogWalkPrice);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Frary's Pet Services";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtDogWalkPrice;
        private TextBox txtDogParkPrice;
        private Label label3;
        private TextBox txtPetSittingPrice;
        private Label label4;
        private Label lblError;
        private Button btnReturn;
    }
}