using System;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            return double.TryParse(input, out _);
        }

        private bool ValidateAllInputs()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsNumeric(txtBudget.Text))
            {
                MessageBox.Show("Budget must be a valid number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBudget.Focus();
                return false;
            }

            if (!IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Estimated Cost must be a valid number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCost.Focus();
                return false;
            }

            if (!IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Importance Level must be a number from 1 to 10.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtImportance.Focus();
                return false;
            }

            int importance = int.Parse(txtImportance.Text);
            if (importance < 1 || importance > 10)
            {
                MessageBox.Show("Importance Level must be between 1 and 10.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtImportance.Focus();
                return false;
            }

            return true;
        }

        private string CheckAffordability(double budget, double cost)
        {
            double ratio = cost / budget;

            if (ratio <= 0.5)
                return "Affordable";
            else if (ratio <= 1.0)
                return "Affordable";
            else if (ratio <= 1.3)
                return "Critical";
            else
                return "Not Affordable";
        }

        private int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight;

            switch (urgency)
            {
                case "High":   urgencyWeight = 3; break;
                case "Medium": urgencyWeight = 2; break;
                default:       urgencyWeight = 1; break; // Low
            }

            return importance * urgencyWeight;
        }

        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "Low":    return "Safe";
                case "Medium": return "Moderate";
                case "High":   return "High Risk";
                default:       return "Unknown";
            }
        }

        private string GenerateDecision(string affordability, int priorityScore, string riskEval)
        {
            if (affordability == "Not Affordable")
                return "Not Recommended";

            if (affordability == "Critical" || riskEval == "High Risk")
                return "Delay Decision";

            if (priorityScore >= 20 && riskEval == "Safe")
                return "Proceed Immediately";

            if (priorityScore >= 10 || riskEval == "Moderate")
                return "Proceed with Caution";

            return "Delay Decision";
        }

        private string GenerateExplanation(string affordability, int priorityScore,
                                           string riskEval, string decision)
        {
            string explanation = "";

            switch (affordability)
            {
                case "Not Affordable":
                    explanation += "The estimated cost exceeds your budget significantly. ";
                    break;
                case "Critical":
                    explanation += "The cost is close to or slightly above your budget. ";
                    break;
                default:
                    explanation += "The cost is within an acceptable budget range. ";
                    break;
            }

            if (priorityScore >= 20)
                explanation += "This decision has a high priority score, indicating urgency and importance. ";
            else if (priorityScore >= 10)
                explanation += "This decision has a moderate priority score. ";
            else
                explanation += "This decision has a low priority score. ";

            switch (riskEval)
            {
                case "Safe":
                    explanation += "The risk level is low and manageable.";
                    break;
                case "Moderate":
                    explanation += "There is a moderate level of risk involved.";
                    break;
                case "High Risk":
                    explanation += "The risk level is high — consider reducing risk before proceeding.";
                    break;
            }

            return explanation;
        }

        private void DisplayResult(string affordability, int priorityScore,
                                   string riskEval, string decision, string explanation)
        {
            lblAffordabilityResult.Text = affordability;
            lblPriorityResult.Text      = priorityScore.ToString();
            lblRiskResult.Text          = riskEval;
            lblDecisionResult.Text      = decision;
            lblExplanation.Text         = explanation;
        }

        private void ResetAll()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();
            cmbUrgency.SelectedIndex  = 0;
            cmbRiskLevel.SelectedIndex = 0;

            lblAffordabilityResult.Text = "-";
            lblPriorityResult.Text      = "-";
            lblRiskResult.Text          = "-";
            lblDecisionResult.Text      = "-";
            lblExplanation.Text         = "-";

            txtBudget.Focus();
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (!ValidateAllInputs()) return;

            double budget     = double.Parse(txtBudget.Text);
            double cost       = double.Parse(txtCost.Text);
            int    importance = int.Parse(txtImportance.Text);
            string urgency    = cmbUrgency.SelectedItem.ToString();
            string risk       = cmbRiskLevel.SelectedItem.ToString();

            string affordability  = CheckAffordability(budget, cost);
            int    priorityScore  = ComputePriority(importance, urgency);
            string riskEval       = EvaluateRisk(risk);
            string decision       = GenerateDecision(affordability, priorityScore, riskEval);
            string explanation    = GenerateExplanation(affordability, priorityScore, riskEval, decision);

            DisplayResult(affordability, priorityScore, riskEval, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetAll();
        }
    }
}
