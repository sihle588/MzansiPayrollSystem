namespace MzansiPayrollSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtName = new TextBox();
            txtHours = new TextBox();
            txtDependents = new TextBox();
            btnExit = new Button();
            btnReset = new Button();
            btnCalculate = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtGross = new TextBox();
            txtUIF = new TextBox();
            txtPAYE = new TextBox();
            txtMembership = new TextBox();
            txtTotal = new TextBox();
            txtNet = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 118);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 0;
            label1.Text = "Contractor Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 155);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 1;
            label2.Text = "Hours Worked";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 190);
            label3.Name = "label3";
            label3.Size = new Size(131, 15);
            label3.TabIndex = 2;
            label3.Text = "Number of Dependents";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(171, 39);
            label4.Name = "label4";
            label4.Size = new Size(235, 25);
            label4.TabIndex = 3;
            label4.Text = "Mzantsi Tech Contractors";
            // 
            // txtName
            // 
            txtName.Location = new Point(211, 115);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 23);
            txtName.TabIndex = 4;
            // 
            // txtHours
            // 
            txtHours.Location = new Point(211, 155);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(125, 23);
            txtHours.TabIndex = 5;
            // 
            // txtDependents
            // 
            txtDependents.Location = new Point(211, 190);
            txtDependents.Name = "txtDependents";
            txtDependents.Size = new Size(125, 23);
            txtDependents.TabIndex = 6;
            // 
            // btnExit
            // 
            btnExit.ForeColor = Color.Black;
            btnExit.Location = new Point(261, 252);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnReset
            // 
            btnReset.ForeColor = Color.Black;
            btnReset.Location = new Point(161, 252);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 8;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.ForeColor = Color.Black;
            btnCalculate.Location = new Point(58, 252);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(468, 163);
            label5.Name = "label5";
            label5.Size = new Size(58, 15);
            label5.TabIndex = 10;
            label5.Text = "Gross Pay";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(448, 198);
            label6.Name = "label6";
            label6.Size = new Size(82, 15);
            label6.TabIndex = 11;
            label6.Text = "UIF Deduction";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(444, 230);
            label7.Name = "label7";
            label7.Size = new Size(91, 15);
            label7.TabIndex = 12;
            label7.Text = "PAYE Deduction";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(435, 263);
            label8.Name = "label8";
            label8.Size = new Size(95, 15);
            label8.TabIndex = 13;
            label8.Text = "Membership Fee";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(435, 299);
            label9.Name = "label9";
            label9.Size = new Size(95, 15);
            label9.TabIndex = 14;
            label9.Text = "Total Deductions";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(478, 338);
            label10.Name = "label10";
            label10.Size = new Size(48, 15);
            label10.TabIndex = 15;
            label10.Text = "Net Pay";
            // 
            // txtGross
            // 
            txtGross.Location = new Point(589, 160);
            txtGross.Name = "txtGross";
            txtGross.Size = new Size(119, 23);
            txtGross.TabIndex = 16;
            // 
            // txtUIF
            // 
            txtUIF.Location = new Point(589, 195);
            txtUIF.Name = "txtUIF";
            txtUIF.Size = new Size(119, 23);
            txtUIF.TabIndex = 17;
            txtUIF.TextChanged += textBox2_TextChanged;
            // 
            // txtPAYE
            // 
            txtPAYE.Location = new Point(589, 227);
            txtPAYE.Name = "txtPAYE";
            txtPAYE.Size = new Size(119, 23);
            txtPAYE.TabIndex = 18;
            // 
            // txtMembership
            // 
            txtMembership.Location = new Point(589, 260);
            txtMembership.Name = "txtMembership";
            txtMembership.Size = new Size(119, 23);
            txtMembership.TabIndex = 19;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(589, 296);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(119, 23);
            txtTotal.TabIndex = 20;
            // 
            // txtNet
            // 
            txtNet.Location = new Point(589, 335);
            txtNet.Name = "txtNet";
            txtNet.Size = new Size(119, 23);
            txtNet.TabIndex = 21;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(txtNet);
            Controls.Add(txtTotal);
            Controls.Add(txtMembership);
            Controls.Add(txtPAYE);
            Controls.Add(txtUIF);
            Controls.Add(txtGross);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnCalculate);
            Controls.Add(btnReset);
            Controls.Add(btnExit);
            Controls.Add(txtDependents);
            Controls.Add(txtHours);
            Controls.Add(txtName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "Form1";
            Text = "Mzantsi Tech Contractors Payroll System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtName;
        private TextBox txtHours;
        private TextBox txtDependents;
        private Button btnExit;
        private Button btnReset;
        private Button btnCalculate;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtGross;
        private TextBox txtUIF;
        private TextBox txtPAYE;
        private TextBox txtMembership;
        private TextBox txtTotal;
        private TextBox txtNet;
    }
}
