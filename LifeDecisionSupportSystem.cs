using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PACARDO_IT202NS_LABACT3CDBS_MIDTERM
{
    public partial class LifeDecisionSupportSystem : Form
    {
        public LifeDecisionSupportSystem()
        {
            InitializeComponent();
            lblImportanceValue.Text = tkbImportance.Value.ToString();
            txtFinalDec.BackColor = Color.White;
            txtAfford.BackColor = Color.White;
            txtPriority.BackColor = Color.White;
            txtRiskLevelEval.BackColor = Color.White;
            rtbExplanation.BackColor = Color.White;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblImportanceValue.Text = tkbImportance.Value.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private bool IsEmpty(string input) => string.IsNullOrWhiteSpace(input);

        private bool IsNumeric(string input) => double.TryParse(input, out _);

        private string CheckAffordability(double budget, double cost)
        {
            if (cost > budget) return "Not Affordable";
            if (cost > (budget * 0.80)) return "Critical"; 
            return "Affordable";
        }
        private int ComputePriority(int importance, string urgency)
        {
            int weight = 1;
            if (urgency == "High") weight = 3;
            else if (urgency == "Medium") weight = 2;   
            return importance * weight;
        }
        private string EvaluateRisk(string riskLevel)
        {
            return riskLevel + " Risk";
        }
        private string GenerateDecision(string affordability, int priority, string risk)
        {
            if (affordability == "Not Affordable") return "Not Recommended";
            if (risk == "High Risk" && priority < 15) return "Delay Decision";
            if (priority >= 20 && affordability != "Not Affordable") return "Proceed Immediately";

            return "Proceed with Caution";
        }

        private string GenerateExplanation(string decision, string affordability, string risk)
        {
            if (decision == "Not Recommended")
                return "The cost exceeds your available budget. Re-evaluate your finances.";
            if (decision == "Proceed Immediately")
                return "Strong importance and urgency combined with a safe budget. Go for it!";
            if (risk == "High Risk")
                return "The decision is viable but carries significant danger. Have a backup plan.";
            return "The factors are balanced. Move forward but monitor your expenses.";
        }

        private void DisplayResult(string aff, int score, string risk, string decision, string explanation)
        {
            txtAfford.Text = aff;
            txtPriority.Text = score.ToString();
            txtRiskLevelEval.Text = risk;
            txtFinalDec.Text = decision;
            rtbExplanation.Text = explanation;

            if (decision == "Not Recommended")
            {
                txtFinalDec.ForeColor = Color.Red;
            }
            else if (decision == "Delay Decision")
            {
                txtFinalDec.ForeColor = Color.DarkOrange; 
            }
            else if (decision == "Proceed Immediately")
            {
                txtFinalDec.ForeColor = Color.DarkGreen; 
            }
            else if (decision == "Proceed with Caution")
            {
                txtFinalDec.ForeColor = Color.Blue;
            }
        }
        private void EvaluateSystem()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtEstCost.Text) ||
                IsEmpty(cboUrgency.Text) || IsEmpty(cboRisk.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtEstCost.Text))
            {
                MessageBox.Show("Please enter valid numeric amounts for Budget and Cost.",
                    "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtEstCost.Text);
            string urgency = cboUrgency.Text;
            int importance = tkbImportance.Value;
            string riskInput = cboRisk.Text;
            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string riskEvaluation = EvaluateRisk(riskInput);
            string decision = GenerateDecision(affordability, priorityScore, riskEvaluation);
            string explanation = GenerateExplanation(decision, affordability, riskEvaluation);
            DisplayResult(affordability, priorityScore, riskEvaluation, decision, explanation);
        }
        private void ResetSystem()
        {
            txtBudget.Clear();
            txtEstCost.Clear();
            cboUrgency.SelectedIndex = -1;
            cboRisk.SelectedIndex = -1;
            tkbImportance.Value = 0;
            lblImportanceValue.Text = "0";

            txtAfford.Clear();
            txtPriority.Clear();
            txtRiskLevelEval.Clear();
            txtFinalDec.Clear();
            rtbExplanation.Clear();
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            EvaluateSystem();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetSystem();
        }
    }
}
