namespace DataTypesAndOperatorsDemo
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
            lblNum1 = new Label();
            lblNum2 = new Label();
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            grpOperators = new GroupBox();
            rbDivide = new RadioButton();
            rbMultiply = new RadioButton();
            rbSubtract = new RadioButton();
            rbAdd = new RadioButton();
            btnCalculate = new Button();
            lblResult = new Label();
            lblOutput = new Label();
            grpOperators.SuspendLayout();
            SuspendLayout();
            // 
            // lblNum1
            // 
            lblNum1.AutoSize = true;
            lblNum1.Location = new Point(68, 49);
            lblNum1.Name = "lblNum1";
            lblNum1.Size = new Size(109, 15);
            lblNum1.TabIndex = 0;
            lblNum1.Text = "Enter First Number:";
            // 
            // lblNum2
            // 
            lblNum2.AutoSize = true;
            lblNum2.Location = new Point(51, 80);
            lblNum2.Name = "lblNum2";
            lblNum2.Size = new Size(126, 15);
            lblNum2.TabIndex = 1;
            lblNum2.Text = "Enter Second Number:";
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(179, 46);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(100, 23);
            txtNum1.TabIndex = 2;
            txtNum1.Text = "Input for your first number";
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(179, 75);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(100, 23);
            txtNum2.TabIndex = 3;
            txtNum2.Text = "input for your second number";
            // 
            // grpOperators
            // 
            grpOperators.Controls.Add(rbDivide);
            grpOperators.Controls.Add(rbMultiply);
            grpOperators.Controls.Add(rbSubtract);
            grpOperators.Controls.Add(rbAdd);
            grpOperators.Location = new Point(85, 113);
            grpOperators.Name = "grpOperators";
            grpOperators.Size = new Size(120, 112);
            grpOperators.TabIndex = 4;
            grpOperators.TabStop = false;
            grpOperators.Text = "Select Operation";
            // 
            // rbDivide
            // 
            rbDivide.AutoSize = true;
            rbDivide.Location = new Point(37, 83);
            rbDivide.Name = "rbDivide";
            rbDivide.Size = new Size(30, 19);
            rbDivide.TabIndex = 3;
            rbDivide.TabStop = true;
            rbDivide.Text = "/";
            rbDivide.UseVisualStyleBackColor = true;
            // 
            // rbMultiply
            // 
            rbMultiply.AutoSize = true;
            rbMultiply.Location = new Point(37, 62);
            rbMultiply.Name = "rbMultiply";
            rbMultiply.Size = new Size(30, 19);
            rbMultiply.TabIndex = 2;
            rbMultiply.TabStop = true;
            rbMultiply.Text = "*";
            rbMultiply.UseVisualStyleBackColor = true;
            // 
            // rbSubtract
            // 
            rbSubtract.AutoSize = true;
            rbSubtract.Location = new Point(37, 40);
            rbSubtract.Name = "rbSubtract";
            rbSubtract.Size = new Size(30, 19);
            rbSubtract.TabIndex = 1;
            rbSubtract.TabStop = true;
            rbSubtract.Text = "-";
            rbSubtract.UseVisualStyleBackColor = true;
            // 
            // rbAdd
            // 
            rbAdd.AutoSize = true;
            rbAdd.Location = new Point(37, 19);
            rbAdd.Name = "rbAdd";
            rbAdd.Size = new Size(33, 19);
            rbAdd.TabIndex = 0;
            rbAdd.TabStop = true;
            rbAdd.Text = "+";
            rbAdd.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(220, 194);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(85, 228);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(42, 15);
            lblResult.TabIndex = 6;
            lblResult.Text = "Result:";
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(122, 228);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(121, 15);
            lblOutput.TabIndex = 7;
            lblOutput.Text = "empty, to show result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 327);
            Controls.Add(lblOutput);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(grpOperators);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Controls.Add(lblNum2);
            Controls.Add(lblNum1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            grpOperators.ResumeLayout(false);
            grpOperators.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNum1;
        private Label lblNum2;
        private TextBox txtNum1;
        private TextBox txtNum2;
        private GroupBox grpOperators;
        private RadioButton rbDivide;
        private RadioButton rbMultiply;
        private RadioButton rbSubtract;
        private RadioButton rbAdd;
        private Button btnCalculate;
        private Label lblResult;
        private Label lblOutput;
    }
}
