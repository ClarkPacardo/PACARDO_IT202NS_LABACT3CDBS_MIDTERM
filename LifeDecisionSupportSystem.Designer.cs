namespace PACARDO_IT202NS_LABACT3CDBS_MIDTERM
{
    partial class LifeDecisionSupportSystem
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblImportanceValue = new System.Windows.Forms.Label();
            this.cboRisk = new System.Windows.Forms.ComboBox();
            this.lblRisk = new System.Windows.Forms.Label();
            this.lblImportance = new System.Windows.Forms.Label();
            this.tkbImportance = new System.Windows.Forms.TrackBar();
            this.cboUrgency = new System.Windows.Forms.ComboBox();
            this.txtEstCost = new System.Windows.Forms.TextBox();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.lblEstCost = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rtbExplanation = new System.Windows.Forms.RichTextBox();
            this.txtFinalDec = new System.Windows.Forms.TextBox();
            this.txtRiskLevelEval = new System.Windows.Forms.TextBox();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.lblFinalDec = new System.Windows.Forms.Label();
            this.txtPriority = new System.Windows.Forms.TextBox();
            this.txtAfford = new System.Windows.Forms.TextBox();
            this.lblRiskLevelEval = new System.Windows.Forms.Label();
            this.lblPriority = new System.Windows.Forms.Label();
            this.lblAfford = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbImportance)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblImportanceValue);
            this.groupBox1.Controls.Add(this.cboRisk);
            this.groupBox1.Controls.Add(this.lblRisk);
            this.groupBox1.Controls.Add(this.lblImportance);
            this.groupBox1.Controls.Add(this.tkbImportance);
            this.groupBox1.Controls.Add(this.cboUrgency);
            this.groupBox1.Controls.Add(this.txtEstCost);
            this.groupBox1.Controls.Add(this.txtBudget);
            this.groupBox1.Controls.Add(this.lblUrgency);
            this.groupBox1.Controls.Add(this.lblEstCost);
            this.groupBox1.Controls.Add(this.lblBudget);
            this.groupBox1.Location = new System.Drawing.Point(12, 28);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(333, 234);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // lblImportanceValue
            // 
            this.lblImportanceValue.AutoSize = true;
            this.lblImportanceValue.Location = new System.Drawing.Point(304, 122);
            this.lblImportanceValue.Name = "lblImportanceValue";
            this.lblImportanceValue.Size = new System.Drawing.Size(13, 13);
            this.lblImportanceValue.TabIndex = 10;
            this.lblImportanceValue.Text = "0";
            // 
            // cboRisk
            // 
            this.cboRisk.FormattingEnabled = true;
            this.cboRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cboRisk.Location = new System.Drawing.Point(123, 160);
            this.cboRisk.Name = "cboRisk";
            this.cboRisk.Size = new System.Drawing.Size(194, 21);
            this.cboRisk.TabIndex = 9;
            // 
            // lblRisk
            // 
            this.lblRisk.AutoSize = true;
            this.lblRisk.Location = new System.Drawing.Point(6, 163);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(60, 13);
            this.lblRisk.TabIndex = 8;
            this.lblRisk.Text = "Risk Level:";
            // 
            // lblImportance
            // 
            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(6, 125);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(119, 13);
            this.lblImportance.TabIndex = 7;
            this.lblImportance.Text = "Impotance Level (1-10):";
            // 
            // tkbImportance
            // 
            this.tkbImportance.Location = new System.Drawing.Point(125, 117);
            this.tkbImportance.Name = "tkbImportance";
            this.tkbImportance.Size = new System.Drawing.Size(174, 45);
            this.tkbImportance.TabIndex = 6;
            this.tkbImportance.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // cboUrgency
            // 
            this.cboUrgency.FormattingEnabled = true;
            this.cboUrgency.Items.AddRange(new object[] {
            "Low ",
            "Medium ",
            "High"});
            this.cboUrgency.Location = new System.Drawing.Point(123, 80);
            this.cboUrgency.Name = "cboUrgency";
            this.cboUrgency.Size = new System.Drawing.Size(194, 21);
            this.cboUrgency.TabIndex = 5;
            // 
            // txtEstCost
            // 
            this.txtEstCost.Location = new System.Drawing.Point(123, 49);
            this.txtEstCost.Name = "txtEstCost";
            this.txtEstCost.Size = new System.Drawing.Size(194, 20);
            this.txtEstCost.TabIndex = 4;
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(123, 16);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(194, 20);
            this.txtBudget.TabIndex = 3;
            // 
            // lblUrgency
            // 
            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(6, 88);
            this.lblUrgency.Name = "lblUrgency";
            this.lblUrgency.Size = new System.Drawing.Size(79, 13);
            this.lblUrgency.TabIndex = 2;
            this.lblUrgency.Text = "Urgency Level:";
            // 
            // lblEstCost
            // 
            this.lblEstCost.AutoSize = true;
            this.lblEstCost.Location = new System.Drawing.Point(6, 52);
            this.lblEstCost.Name = "lblEstCost";
            this.lblEstCost.Size = new System.Drawing.Size(111, 13);
            this.lblEstCost.TabIndex = 1;
            this.lblEstCost.Text = "Estimated Cost (PHP):";
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(6, 19);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(75, 13);
            this.lblBudget.TabIndex = 0;
            this.lblBudget.Text = "Budget (PHP):";
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.Location = new System.Drawing.Point(508, 269);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(96, 32);
            this.btnEvaluate.TabIndex = 1;
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rtbExplanation);
            this.groupBox2.Controls.Add(this.txtFinalDec);
            this.groupBox2.Controls.Add(this.txtRiskLevelEval);
            this.groupBox2.Controls.Add(this.lblExplanation);
            this.groupBox2.Controls.Add(this.lblFinalDec);
            this.groupBox2.Controls.Add(this.txtPriority);
            this.groupBox2.Controls.Add(this.txtAfford);
            this.groupBox2.Controls.Add(this.lblRiskLevelEval);
            this.groupBox2.Controls.Add(this.lblPriority);
            this.groupBox2.Controls.Add(this.lblAfford);
            this.groupBox2.Location = new System.Drawing.Point(351, 28);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(355, 234);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            // 
            // rtbExplanation
            // 
            this.rtbExplanation.Location = new System.Drawing.Point(128, 162);
            this.rtbExplanation.Name = "rtbExplanation";
            this.rtbExplanation.ReadOnly = true;
            this.rtbExplanation.Size = new System.Drawing.Size(210, 55);
            this.rtbExplanation.TabIndex = 12;
            this.rtbExplanation.Text = "";
            // 
            // txtFinalDec
            // 
            this.txtFinalDec.Location = new System.Drawing.Point(128, 126);
            this.txtFinalDec.Name = "txtFinalDec";
            this.txtFinalDec.ReadOnly = true;
            this.txtFinalDec.Size = new System.Drawing.Size(210, 20);
            this.txtFinalDec.TabIndex = 11;
            // 
            // txtRiskLevelEval
            // 
            this.txtRiskLevelEval.Location = new System.Drawing.Point(128, 87);
            this.txtRiskLevelEval.Name = "txtRiskLevelEval";
            this.txtRiskLevelEval.ReadOnly = true;
            this.txtRiskLevelEval.Size = new System.Drawing.Size(210, 20);
            this.txtRiskLevelEval.TabIndex = 10;
            // 
            // lblExplanation
            // 
            this.lblExplanation.AutoSize = true;
            this.lblExplanation.Location = new System.Drawing.Point(6, 165);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(65, 13);
            this.lblExplanation.TabIndex = 8;
            this.lblExplanation.Text = "Explanation:";
            // 
            // lblFinalDec
            // 
            this.lblFinalDec.AutoSize = true;
            this.lblFinalDec.Location = new System.Drawing.Point(6, 129);
            this.lblFinalDec.Name = "lblFinalDec";
            this.lblFinalDec.Size = new System.Drawing.Size(76, 13);
            this.lblFinalDec.TabIndex = 7;
            this.lblFinalDec.Text = "Final Decision:";
            // 
            // txtPriority
            // 
            this.txtPriority.Location = new System.Drawing.Point(128, 51);
            this.txtPriority.Name = "txtPriority";
            this.txtPriority.ReadOnly = true;
            this.txtPriority.Size = new System.Drawing.Size(210, 20);
            this.txtPriority.TabIndex = 4;
            // 
            // txtAfford
            // 
            this.txtAfford.Location = new System.Drawing.Point(128, 18);
            this.txtAfford.Name = "txtAfford";
            this.txtAfford.ReadOnly = true;
            this.txtAfford.Size = new System.Drawing.Size(210, 20);
            this.txtAfford.TabIndex = 3;
            // 
            // lblRiskLevelEval
            // 
            this.lblRiskLevelEval.AutoSize = true;
            this.lblRiskLevelEval.Location = new System.Drawing.Point(6, 90);
            this.lblRiskLevelEval.Name = "lblRiskLevelEval";
            this.lblRiskLevelEval.Size = new System.Drawing.Size(116, 13);
            this.lblRiskLevelEval.TabIndex = 2;
            this.lblRiskLevelEval.Text = "Risk Level Evaluation: ";
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(6, 54);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(74, 13);
            this.lblPriority.TabIndex = 1;
            this.lblPriority.Text = "Prioritiy Score:";
            // 
            // lblAfford
            // 
            this.lblAfford.AutoSize = true;
            this.lblAfford.Location = new System.Drawing.Point(6, 21);
            this.lblAfford.Name = "lblAfford";
            this.lblAfford.Size = new System.Drawing.Size(64, 13);
            this.lblAfford.TabIndex = 0;
            this.lblAfford.Text = "Affordability:";
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(610, 269);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(96, 32);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 11;
            this.label1.Text = "Input Data";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(351, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(202, 20);
            this.label2.TabIndex = 13;
            this.label2.Text = "Evaluation and Decision";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 311);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "LifeDecisionSupportSystem";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkbImportance)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblImportanceValue;
        private System.Windows.Forms.ComboBox cboRisk;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.TrackBar tkbImportance;
        private System.Windows.Forms.ComboBox cboUrgency;
        private System.Windows.Forms.TextBox txtEstCost;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.Label lblEstCost;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RichTextBox rtbExplanation;
        private System.Windows.Forms.TextBox txtFinalDec;
        private System.Windows.Forms.TextBox txtRiskLevelEval;
        private System.Windows.Forms.Label lblExplanation;
        private System.Windows.Forms.Label lblFinalDec;
        private System.Windows.Forms.TextBox txtPriority;
        private System.Windows.Forms.TextBox txtAfford;
        private System.Windows.Forms.Label lblRiskLevelEval;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Label lblAfford;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

