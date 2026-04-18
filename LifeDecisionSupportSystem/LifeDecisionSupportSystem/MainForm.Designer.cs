namespace LifeDecisionSupportSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle            = new System.Windows.Forms.Label();
            this.grpInputs           = new System.Windows.Forms.GroupBox();
            this.lblBudget           = new System.Windows.Forms.Label();
            this.txtBudget           = new System.Windows.Forms.TextBox();
            this.lblCost             = new System.Windows.Forms.Label();
            this.txtCost             = new System.Windows.Forms.TextBox();
            this.lblUrgency          = new System.Windows.Forms.Label();
            this.cmbUrgency          = new System.Windows.Forms.ComboBox();
            this.lblImportance       = new System.Windows.Forms.Label();
            this.txtImportance       = new System.Windows.Forms.TextBox();
            this.lblRiskLevel        = new System.Windows.Forms.Label();
            this.cmbRiskLevel        = new System.Windows.Forms.ComboBox();
            this.btnEvaluate         = new System.Windows.Forms.Button();
            this.btnReset            = new System.Windows.Forms.Button();
            this.grpResults          = new System.Windows.Forms.GroupBox();
            this.lblAffordabilityLbl = new System.Windows.Forms.Label();
            this.lblAffordabilityResult = new System.Windows.Forms.Label();
            this.lblPriorityLbl      = new System.Windows.Forms.Label();
            this.lblPriorityResult   = new System.Windows.Forms.Label();
            this.lblRiskLbl          = new System.Windows.Forms.Label();
            this.lblRiskResult       = new System.Windows.Forms.Label();
            this.lblDecisionLbl      = new System.Windows.Forms.Label();
            this.lblDecisionResult   = new System.Windows.Forms.Label();
            this.lblExplanationLbl   = new System.Windows.Forms.Label();
            this.lblExplanation      = new System.Windows.Forms.Label();

            this.grpInputs.SuspendLayout();
            this.grpResults.SuspendLayout();
            this.SuspendLayout();

            this.lblTitle.AutoSize  = false;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location  = new System.Drawing.Point(12, 12);
            this.lblTitle.Size      = new System.Drawing.Size(560, 32);
            this.lblTitle.Name      = "lblTitle";
            this.lblTitle.Text      = "Life Decision Support System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.TabIndex  = 0;

            this.grpInputs.Location = new System.Drawing.Point(12, 52);
            this.grpInputs.Name     = "grpInputs";
            this.grpInputs.Size     = new System.Drawing.Size(560, 200);
            this.grpInputs.TabIndex = 1;
            this.grpInputs.Text     = "Input Fields";

            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(12, 28);
            this.lblBudget.Name     = "lblBudget";
            this.lblBudget.Text     = "Budget:";
            this.lblBudget.TabIndex = 0;

            this.txtBudget.Location = new System.Drawing.Point(160, 25);
            this.txtBudget.Name     = "txtBudget";
            this.txtBudget.Size     = new System.Drawing.Size(150, 23);
            this.txtBudget.TabIndex = 1;

            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(12, 62);
            this.lblCost.Name     = "lblCost";
            this.lblCost.Text     = "Estimated Cost:";
            this.lblCost.TabIndex = 2;

            this.txtCost.Location = new System.Drawing.Point(160, 59);
            this.txtCost.Name     = "txtCost";
            this.txtCost.Size     = new System.Drawing.Size(150, 23);
            this.txtCost.TabIndex = 3;

            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(12, 96);
            this.lblUrgency.Name     = "lblUrgency";
            this.lblUrgency.Text     = "Urgency Level:";
            this.lblUrgency.TabIndex = 4;

            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.Items.AddRange(new object[] { "Low", "Medium", "High" });
            this.cmbUrgency.Location      = new System.Drawing.Point(160, 93);
            this.cmbUrgency.Name          = "cmbUrgency";
            this.cmbUrgency.Size          = new System.Drawing.Size(150, 23);
            this.cmbUrgency.TabIndex      = 5;
            this.cmbUrgency.SelectedIndex = 0;

            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(12, 130);
            this.lblImportance.Name     = "lblImportance";
            this.lblImportance.Text     = "Importance Level (1-10):";
            this.lblImportance.TabIndex = 6;

            this.txtImportance.Location = new System.Drawing.Point(160, 127);
            this.txtImportance.Name     = "txtImportance";
            this.txtImportance.Size     = new System.Drawing.Size(150, 23);
            this.txtImportance.TabIndex = 7;

            this.lblRiskLevel.AutoSize = true;
            this.lblRiskLevel.Location = new System.Drawing.Point(12, 164);
            this.lblRiskLevel.Name     = "lblRiskLevel";
            this.lblRiskLevel.Text     = "Risk Level:";
            this.lblRiskLevel.TabIndex = 8;

            this.cmbRiskLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRiskLevel.Items.AddRange(new object[] { "Low", "Medium", "High" });
            this.cmbRiskLevel.Location      = new System.Drawing.Point(160, 161);
            this.cmbRiskLevel.Name          = "cmbRiskLevel";
            this.cmbRiskLevel.Size          = new System.Drawing.Size(150, 23);
            this.cmbRiskLevel.TabIndex      = 9;
            this.cmbRiskLevel.SelectedIndex = 0;

            this.grpInputs.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblBudget, this.txtBudget,
                this.lblCost, this.txtCost,
                this.lblUrgency, this.cmbUrgency,
                this.lblImportance, this.txtImportance,
                this.lblRiskLevel, this.cmbRiskLevel
            });

            this.btnEvaluate.Location = new System.Drawing.Point(12, 262);
            this.btnEvaluate.Name     = "btnEvaluate";
            this.btnEvaluate.Size     = new System.Drawing.Size(100, 30);
            this.btnEvaluate.TabIndex = 2;
            this.btnEvaluate.Text     = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click   += new System.EventHandler(this.btnEvaluate_Click);

            this.btnReset.Location = new System.Drawing.Point(122, 262);
            this.btnReset.Name     = "btnReset";
            this.btnReset.Size     = new System.Drawing.Size(100, 30);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text     = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click   += new System.EventHandler(this.btnReset_Click);

            this.grpResults.Location = new System.Drawing.Point(12, 302);
            this.grpResults.Name     = "grpResults";
            this.grpResults.Size     = new System.Drawing.Size(560, 200);
            this.grpResults.TabIndex = 4;
            this.grpResults.Text     = "Evaluation Results";

            this.lblAffordabilityLbl.AutoSize = true;
            this.lblAffordabilityLbl.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAffordabilityLbl.Location = new System.Drawing.Point(12, 28);
            this.lblAffordabilityLbl.Name     = "lblAffordabilityLbl";
            this.lblAffordabilityLbl.Text     = "Affordability:";
            this.lblAffordabilityLbl.TabIndex = 0;

            this.lblAffordabilityResult.AutoSize = true;
            this.lblAffordabilityResult.Location = new System.Drawing.Point(200, 28);
            this.lblAffordabilityResult.Name     = "lblAffordabilityResult";
            this.lblAffordabilityResult.Text     = "-";
            this.lblAffordabilityResult.TabIndex = 1;

            this.lblPriorityLbl.AutoSize = true;
            this.lblPriorityLbl.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPriorityLbl.Location = new System.Drawing.Point(12, 58);
            this.lblPriorityLbl.Name     = "lblPriorityLbl";
            this.lblPriorityLbl.Text     = "Priority Score:";
            this.lblPriorityLbl.TabIndex = 2;

            this.lblPriorityResult.AutoSize = true;
            this.lblPriorityResult.Location = new System.Drawing.Point(200, 58);
            this.lblPriorityResult.Name     = "lblPriorityResult";
            this.lblPriorityResult.Text     = "-";
            this.lblPriorityResult.TabIndex = 3;

            this.lblRiskLbl.AutoSize = true;
            this.lblRiskLbl.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRiskLbl.Location = new System.Drawing.Point(12, 88);
            this.lblRiskLbl.Name     = "lblRiskLbl";
            this.lblRiskLbl.Text     = "Risk Level:";
            this.lblRiskLbl.TabIndex = 4;

            this.lblRiskResult.AutoSize = true;
            this.lblRiskResult.Location = new System.Drawing.Point(200, 88);
            this.lblRiskResult.Name     = "lblRiskResult";
            this.lblRiskResult.Text     = "-";
            this.lblRiskResult.TabIndex = 5;

            this.lblDecisionLbl.AutoSize = true;
            this.lblDecisionLbl.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDecisionLbl.Location = new System.Drawing.Point(12, 118);
            this.lblDecisionLbl.Name     = "lblDecisionLbl";
            this.lblDecisionLbl.Text     = "Final Decision:";
            this.lblDecisionLbl.TabIndex = 6;

            this.lblDecisionResult.AutoSize = true;
            this.lblDecisionResult.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDecisionResult.Location = new System.Drawing.Point(200, 118);
            this.lblDecisionResult.Name     = "lblDecisionResult";
            this.lblDecisionResult.Text     = "-";
            this.lblDecisionResult.TabIndex = 7;

            this.lblExplanationLbl.AutoSize = true;
            this.lblExplanationLbl.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblExplanationLbl.Location = new System.Drawing.Point(12, 148);
            this.lblExplanationLbl.Name     = "lblExplanationLbl";
            this.lblExplanationLbl.Text     = "Explanation:";
            this.lblExplanationLbl.TabIndex = 8;

            this.lblExplanation.AutoSize  = false;
            this.lblExplanation.Location  = new System.Drawing.Point(200, 145);
            this.lblExplanation.Name      = "lblExplanation";
            this.lblExplanation.Size      = new System.Drawing.Size(348, 46);
            this.lblExplanation.Text      = "-";
            this.lblExplanation.TabIndex  = 9;

            this.grpResults.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblAffordabilityLbl, this.lblAffordabilityResult,
                this.lblPriorityLbl,      this.lblPriorityResult,
                this.lblRiskLbl,          this.lblRiskResult,
                this.lblDecisionLbl,      this.lblDecisionResult,
                this.lblExplanationLbl,   this.lblExplanation
            });

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(584, 520);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpInputs);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.grpResults);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.Name                = "MainForm";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Life Decision Support System";
            this.grpInputs.ResumeLayout(false);
            this.grpInputs.PerformLayout();
            this.grpResults.ResumeLayout(false);
            this.grpResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label     lblTitle;
        private System.Windows.Forms.GroupBox  grpInputs;
        private System.Windows.Forms.Label     lblBudget;
        private System.Windows.Forms.TextBox   txtBudget;
        private System.Windows.Forms.Label     lblCost;
        private System.Windows.Forms.TextBox   txtCost;
        private System.Windows.Forms.Label     lblUrgency;
        private System.Windows.Forms.ComboBox  cmbUrgency;
        private System.Windows.Forms.Label     lblImportance;
        private System.Windows.Forms.TextBox   txtImportance;
        private System.Windows.Forms.Label     lblRiskLevel;
        private System.Windows.Forms.ComboBox  cmbRiskLevel;
        private System.Windows.Forms.Button    btnEvaluate;
        private System.Windows.Forms.Button    btnReset;
        private System.Windows.Forms.GroupBox  grpResults;
        private System.Windows.Forms.Label     lblAffordabilityLbl;
        private System.Windows.Forms.Label     lblAffordabilityResult;
        private System.Windows.Forms.Label     lblPriorityLbl;
        private System.Windows.Forms.Label     lblPriorityResult;
        private System.Windows.Forms.Label     lblRiskLbl;
        private System.Windows.Forms.Label     lblRiskResult;
        private System.Windows.Forms.Label     lblDecisionLbl;
        private System.Windows.Forms.Label     lblDecisionResult;
        private System.Windows.Forms.Label     lblExplanationLbl;
        private System.Windows.Forms.Label     lblExplanation;
    }
}
