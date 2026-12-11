using System;
using System.Windows.Forms;

namespace test1
{
    public partial class FormSystemSettings : Form
    {
        public event EventHandler SettingsSaved;

        public FormSystemSettings()
        {
            InitializeComponent();
        }

        private void FormSystemSettings_Load(object sender, EventArgs e)
        {
            UiStyleHelper.ApplyCardBorder(cardInstallment);
            UiStyleHelper.ApplyCardBorder(cardPolicy);
            UiStyleHelper.ApplyCardBorder(cardCompany);
            UiStyleHelper.ApplyCardBorder(pnlBottom);

            cardPolicy.Margin = new Padding(0, 14, 0, 0);
            cardCompany.Margin = new Padding(0, 14, 0, 0);

            LoadSettings();
        }

        private void LoadSettings()
        {
            DatabaseHelper.EnsureEnterpriseSchema();

            DatabaseHelper.GetInstallmentDefaults(
                out decimal dpPercent,
                out int defaultTerms);

            nudDpPercent.Value = Math.Min(nudDpPercent.Maximum, Math.Max(nudDpPercent.Minimum, dpPercent));
            cmbDefaultPlan.Items.Clear();
            var plans = DatabaseHelper.GetActiveInstallmentPlans();
            int selectedIdx = 0;
            for (int i = 0; i < plans.Count; i++)
            {
                cmbDefaultPlan.Items.Add(plans[i]);
                if (plans[i].Months == defaultTerms)
                    selectedIdx = i;
            }
            if (cmbDefaultPlan.Items.Count > 0)
                cmbDefaultPlan.SelectedIndex = selectedIdx;

            nudDefaultLowStock.Value = Math.Min(nudDefaultLowStock.Maximum, Math.Max(nudDefaultLowStock.Minimum, DatabaseHelper.GetDefaultLowStockThreshold()));

            CompanyInfo company = DatabaseHelper.GetCompanyInfo();
            txtCompanyName.Text = company.CompanyName;
            txtCompanyTagline.Text = company.CompanyTagline;
            txtCompanyAddress.Text = company.CompanyAddress;
            txtCompanyContact.Text = company.CompanyContact;
            txtReceiptFooter.Text = company.ReceiptFooterNote;
        }

        private void btnReloadSettings_Click(object sender, EventArgs e)
        {
            LoadSettings();
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Only Administrators can modify system settings.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedPlan = cmbDefaultPlan.SelectedItem as InstallmentPlanInfo;
            if (selectedPlan == null)
            {
                MessageBox.Show("Please ensure at least one active Installment Plan exists in Master Data.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int defTerm = selectedPlan.Months;

            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Company Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyName.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Apply and save these installment, inventory, and company receipt settings?",
                "Confirm Apply Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.SaveInstallmentDefaults(nudDpPercent.Value, defTerm);
                DatabaseHelper.SaveDefaultLowStockThreshold((int)nudDefaultLowStock.Value);

                CompanyInfo company = DatabaseHelper.GetCompanyInfo();
                company.CompanyName = txtCompanyName.Text.Trim();
                company.CompanyTagline = txtCompanyTagline.Text.Trim();
                company.CompanyAddress = txtCompanyAddress.Text.Trim();
                company.CompanyContact = txtCompanyContact.Text.Trim();
                company.ReceiptFooterNote = txtReceiptFooter.Text.Trim();
                DatabaseHelper.SaveCompanyInfo(company);

                DatabaseHelper.LogAudit(
                    "UPDATE_SETTINGS",
                    "SystemSettings",
                    "Global",
                    $"DP={nudDpPercent.Value:0.##}%, DefaultPlan={defTerm}mo ({selectedPlan.TotalInterestRate:0.##}% total), LowStock={nudDefaultLowStock.Value}");

                SettingsSaved?.Invoke(this, EventArgs.Empty);
                MessageBox.Show("Changes have been applied and saved successfully!", "Changes Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save settings: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
