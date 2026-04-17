namespace CSHARP26041702
{
    partial class FrmMachCalculator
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
            lblUi001 = new Label();
            btnCalculate = new Button();
            lsxResults = new ListBox();
            lblUi002 = new Label();
            lblUi003 = new Label();
            txtImpactPressure = new TextBox();
            txtStaticPressure = new TextBox();
            SuspendLayout();
            // 
            // lblUi001
            // 
            lblUi001.AutoSize = true;
            lblUi001.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUi001.Location = new Point(12, 42);
            lblUi001.Name = "lblUi001";
            lblUi001.Size = new Size(130, 25);
            lblUi001.TabIndex = 0;
            lblUi001.Text = "torlónyomás:";
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnCalculate.Location = new Point(316, 39);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(131, 93);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Számol";
            btnCalculate.UseVisualStyleBackColor = true;
            // 
            // lsxResults
            // 
            lsxResults.Font = new Font("Arial Narrow", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lsxResults.FormattingEnabled = true;
            lsxResults.ItemHeight = 23;
            lsxResults.Location = new Point(12, 194);
            lsxResults.Name = "lsxResults";
            lsxResults.Size = new Size(435, 395);
            lsxResults.TabIndex = 4;
            lsxResults.TabStop = false;
            // 
            // lblUi002
            // 
            lblUi002.AutoSize = true;
            lblUi002.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUi002.Location = new Point(12, 103);
            lblUi002.Name = "lblUi002";
            lblUi002.Size = new Size(159, 25);
            lblUi002.TabIndex = 0;
            lblUi002.Text = "statikus nyomás:";
            // 
            // lblUi003
            // 
            lblUi003.AutoSize = true;
            lblUi003.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUi003.Location = new Point(12, 166);
            lblUi003.Name = "lblUi003";
            lblUi003.Size = new Size(128, 25);
            lblUi003.TabIndex = 0;
            lblUi003.Text = "eredmények:";
            // 
            // txtImpactPressure
            // 
            txtImpactPressure.Location = new Point(197, 39);
            txtImpactPressure.Name = "txtImpactPressure";
            txtImpactPressure.Size = new Size(100, 32);
            txtImpactPressure.TabIndex = 5;
            // 
            // txtStaticPressure
            // 
            txtStaticPressure.Location = new Point(197, 100);
            txtStaticPressure.Name = "txtStaticPressure";
            txtStaticPressure.Size = new Size(100, 32);
            txtStaticPressure.TabIndex = 5;
            // 
            // FrmMachCalculator
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 635);
            Controls.Add(txtStaticPressure);
            Controls.Add(txtImpactPressure);
            Controls.Add(lsxResults);
            Controls.Add(btnCalculate);
            Controls.Add(lblUi003);
            Controls.Add(lblUi002);
            Controls.Add(lblUi001);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmMachCalculator";
            Text = "Mach-szám kalkulátor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblUi001;
        private Button btnCalculate;
        private ListBox lsxResults;
        private Label lblUi002;
        private Label lblUi003;
        private TextBox txtImpactPressure;
        private TextBox txtStaticPressure;
    }
}
