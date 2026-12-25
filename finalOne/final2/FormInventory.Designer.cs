<<<<<<< HEAD
namespace test1
{
    partial class FormInventory
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.chkInStockOnly = new System.Windows.Forms.CheckBox();
            this.cmbTypeFilter = new System.Windows.Forms.ComboBox();
            this.lblTypeFilter = new System.Windows.Forms.Label();
            this.cmbBrandFilter = new System.Windows.Forms.ComboBox();
            this.lblBrandFilter = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.colItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInverter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSerial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCashPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLowThreshold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBottomEdit = new System.Windows.Forms.Panel();
            this.lblSelectedProduct = new System.Windows.Forms.Label();
            this.lblEditThreshold = new System.Windows.Forms.Label();
            this.nudEditThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblEditCashPrice = new System.Windows.Forms.Label();
            this.nudEditCashPrice = new System.Windows.Forms.NumericUpDown();
            this.btnSaveProductSettings = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.pnlBottomEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditCashPrice)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnExcel);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.chkInStockOnly);
            this.pnlTop.Controls.Add(this.cmbTypeFilter);
            this.pnlTop.Controls.Add(this.lblTypeFilter);
            this.pnlTop.Controls.Add(this.cmbBrandFilter);
            this.pnlTop.Controls.Add(this.lblBrandFilter);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1076, 80);
            this.pnlTop.TabIndex = 0;
            // 
            // btnExcel
            // 
            this.btnExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnExcel.FlatAppearance.BorderSize = 0;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcel.ForeColor = System.Drawing.Color.White;
            this.btnExcel.Location = new System.Drawing.Point(854, 43);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 25);
            this.btnExcel.TabIndex = 9;
            this.btnExcel.Text = "Export Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(974, 43);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 25);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // chkInStockOnly
            // 
            this.chkInStockOnly.AutoSize = true;
            this.chkInStockOnly.Location = new System.Drawing.Point(600, 47);
            this.chkInStockOnly.Name = "chkInStockOnly";
            this.chkInStockOnly.Size = new System.Drawing.Size(120, 17);
            this.chkInStockOnly.TabIndex = 7;
            this.chkInStockOnly.Text = "Show In-Stock Only";
            this.chkInStockOnly.UseVisualStyleBackColor = true;
            this.chkInStockOnly.CheckedChanged += new System.EventHandler(this.chkInStockOnly_CheckedChanged);
            // 
            // cmbTypeFilter
            // 
            this.cmbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeFilter.FormattingEnabled = true;
            this.cmbTypeFilter.Items.AddRange(new object[] {
            "All Types",
            "Split Type",
            "Window Type",
            "Floor Mounted"});
            this.cmbTypeFilter.Location = new System.Drawing.Point(460, 45);
            this.cmbTypeFilter.Name = "cmbTypeFilter";
            this.cmbTypeFilter.Size = new System.Drawing.Size(120, 21);
            this.cmbTypeFilter.TabIndex = 6;
            this.cmbTypeFilter.SelectedIndexChanged += new System.EventHandler(this.cmbTypeFilter_SelectedIndexChanged);
            // 
            // lblTypeFilter
            // 
            this.lblTypeFilter.AutoSize = true;
            this.lblTypeFilter.Location = new System.Drawing.Point(420, 48);
            this.lblTypeFilter.Name = "lblTypeFilter";
            this.lblTypeFilter.Size = new System.Drawing.Size(34, 13);
            this.lblTypeFilter.TabIndex = 5;
            this.lblTypeFilter.Text = "Type:";
            // 
            // cmbBrandFilter
            // 
            this.cmbBrandFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrandFilter.FormattingEnabled = true;
            this.cmbBrandFilter.Items.AddRange(new object[] {
            "All Brands",
            "Carrier",
            "Daikin",
            "Panasonic",
            "TCL",
            "Condura"});
            this.cmbBrandFilter.Location = new System.Drawing.Point(284, 45);
            this.cmbBrandFilter.Name = "cmbBrandFilter";
            this.cmbBrandFilter.Size = new System.Drawing.Size(120, 21);
            this.cmbBrandFilter.TabIndex = 4;
            this.cmbBrandFilter.SelectedIndexChanged += new System.EventHandler(this.cmbBrandFilter_SelectedIndexChanged);
            // 
            // lblBrandFilter
            // 
            this.lblBrandFilter.AutoSize = true;
            this.lblBrandFilter.Location = new System.Drawing.Point(240, 48);
            this.lblBrandFilter.Name = "lblBrandFilter";
            this.lblBrandFilter.Size = new System.Drawing.Size(38, 13);
            this.lblBrandFilter.TabIndex = 3;
            this.lblBrandFilter.Text = "Brand:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(65, 45);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(160, 20);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(14, 48);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(44, 13);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search:";
            // 
            // dgvInventory
            // 
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.AllowUserToDeleteRows = false;
            this.dgvInventory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemID,
            this.colBrand,
            this.colModel,
            this.colUnitType,
            this.colHP,
            this.colInverter,
            this.colSerial,
            this.colCashPrice,
            this.colStockQty,
            this.colLowThreshold});
            this.dgvInventory.Location = new System.Drawing.Point(12, 86);
            this.dgvInventory.MultiSelect = false;
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.Size = new System.Drawing.Size(1052, 434);
            this.dgvInventory.TabIndex = 1;
            this.dgvInventory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventory_CellClick);
            this.dgvInventory.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvInventory_CellFormatting);
            // 
            // colItemID
            // 
            this.colItemID.FillWeight = 40F;
            this.colItemID.HeaderText = "ID";
            this.colItemID.Name = "colItemID";
            this.colItemID.ReadOnly = true;
            // 
            // colBrand
            // 
            this.colBrand.HeaderText = "Brand";
            this.colBrand.Name = "colBrand";
            this.colBrand.ReadOnly = true;
            // 
            // colModel
            // 
            this.colModel.HeaderText = "Model";
            this.colModel.Name = "colModel";
            this.colModel.ReadOnly = true;
            // 
            // colUnitType
            // 
            this.colUnitType.HeaderText = "Type";
            this.colUnitType.Name = "colUnitType";
            this.colUnitType.ReadOnly = true;
            // 
            // colHP
            // 
            this.colHP.FillWeight = 60F;
            this.colHP.HeaderText = "HP";
            this.colHP.Name = "colHP";
            this.colHP.ReadOnly = true;
            // 
            // colInverter
            // 
            this.colInverter.FillWeight = 80F;
            this.colInverter.HeaderText = "Inverter";
            this.colInverter.Name = "colInverter";
            this.colInverter.ReadOnly = true;
            // 
            // colSerial
            // 
            this.colSerial.HeaderText = "Serial Number";
            this.colSerial.Name = "colSerial";
            this.colSerial.ReadOnly = true;
            // 
            // colCashPrice
            // 
            this.colCashPrice.HeaderText = "Selling Price (₱)";
            this.colCashPrice.Name = "colCashPrice";
            this.colCashPrice.ReadOnly = true;
            // 
            // colStockQty
            // 
            this.colStockQty.FillWeight = 50F;
            this.colStockQty.HeaderText = "Stock";
            this.colStockQty.Name = "colStockQty";
            this.colStockQty.ReadOnly = true;
            // 
            // colLowThreshold
            // 
            this.colLowThreshold.FillWeight = 55F;
            this.colLowThreshold.HeaderText = "Alert At (≤)";
            this.colLowThreshold.Name = "colLowThreshold";
            this.colLowThreshold.ReadOnly = true;
            // 
            // pnlBottomEdit
            // 
            this.pnlBottomEdit.BackColor = System.Drawing.Color.White;
            this.pnlBottomEdit.Controls.Add(this.btnSaveProductSettings);
            this.pnlBottomEdit.Controls.Add(this.nudEditCashPrice);
            this.pnlBottomEdit.Controls.Add(this.lblEditCashPrice);
            this.pnlBottomEdit.Controls.Add(this.nudEditThreshold);
            this.pnlBottomEdit.Controls.Add(this.lblEditThreshold);
            this.pnlBottomEdit.Controls.Add(this.lblSelectedProduct);
            this.pnlBottomEdit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomEdit.Location = new System.Drawing.Point(0, 526);
            this.pnlBottomEdit.Name = "pnlBottomEdit";
            this.pnlBottomEdit.Size = new System.Drawing.Size(1076, 74);
            this.pnlBottomEdit.TabIndex = 2;
            // 
            // lblSelectedProduct
            // 
            this.lblSelectedProduct.AutoSize = true;
            this.lblSelectedProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectedProduct.ForeColor = System.Drawing.Color.FromArgb(28, 61, 115);
            this.lblSelectedProduct.Location = new System.Drawing.Point(14, 10);
            this.lblSelectedProduct.Name = "lblSelectedProduct";
            this.lblSelectedProduct.Text = "Select an AC product above to customize its Low-Stock Alert Threshold or Pricing";
            // 
            // lblEditThreshold
            // 
            this.lblEditThreshold.AutoSize = true;
            this.lblEditThreshold.Location = new System.Drawing.Point(14, 40);
            this.lblEditThreshold.Text = "Low-Stock Alert At (≤):";
            // 
            // nudEditThreshold
            // 
            this.nudEditThreshold.Location = new System.Drawing.Point(155, 37);
            this.nudEditThreshold.Maximum = 1000;
            this.nudEditThreshold.Minimum = 0;
            this.nudEditThreshold.Size = new System.Drawing.Size(75, 22);
            this.nudEditThreshold.Value = 5;
            // 
            // lblEditCashPrice
            // 
            this.lblEditCashPrice.AutoSize = true;
            this.lblEditCashPrice.Location = new System.Drawing.Point(255, 40);
            this.lblEditCashPrice.Text = "Selling Price (₱):";
            // 
            // nudEditCashPrice
            // 
            this.nudEditCashPrice.DecimalPlaces = 2;
            this.nudEditCashPrice.Location = new System.Drawing.Point(345, 37);
            this.nudEditCashPrice.Maximum = 1000000;
            this.nudEditCashPrice.Size = new System.Drawing.Size(120, 22);
            this.nudEditCashPrice.ThousandsSeparator = true;
            // 
            // btnSaveProductSettings
            // 
            this.btnSaveProductSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveProductSettings.BackColor = System.Drawing.Color.FromArgb(28, 61, 115);
            this.btnSaveProductSettings.FlatAppearance.BorderSize = 0;
            this.btnSaveProductSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProductSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveProductSettings.ForeColor = System.Drawing.Color.White;
            this.btnSaveProductSettings.Location = new System.Drawing.Point(880, 22);
            this.btnSaveProductSettings.Size = new System.Drawing.Size(180, 34);
            this.btnSaveProductSettings.Text = "Save Product Settings";
            this.btnSaveProductSettings.UseVisualStyleBackColor = false;
            this.btnSaveProductSettings.Click += new System.EventHandler(this.btnSaveProductSettings_Click);
            // 
            // FormInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 600);
            this.Controls.Add(this.pnlBottomEdit);
            this.Controls.Add(this.dgvInventory);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormInventory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RAC AC Inventory & Stock Management";
            this.Load += new System.EventHandler(this.FormInventory_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.pnlBottomEdit.ResumeLayout(false);
            this.pnlBottomEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditCashPrice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblBrandFilter;
        private System.Windows.Forms.ComboBox cmbBrandFilter;
        private System.Windows.Forms.Label lblTypeFilter;
        private System.Windows.Forms.ComboBox cmbTypeFilter;
        private System.Windows.Forms.CheckBox chkInStockOnly;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInverter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSerial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCashPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLowThreshold;
        private System.Windows.Forms.Panel pnlBottomEdit;
        private System.Windows.Forms.Label lblSelectedProduct;
        private System.Windows.Forms.Label lblEditThreshold;
        private System.Windows.Forms.NumericUpDown nudEditThreshold;
        private System.Windows.Forms.Label lblEditCashPrice;
        private System.Windows.Forms.NumericUpDown nudEditCashPrice;
        private System.Windows.Forms.Button btnSaveProductSettings;
        private System.Windows.Forms.Button btnExcel;
    }
}
=======
namespace test1
{
    partial class FormInventory
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.chkInStockOnly = new System.Windows.Forms.CheckBox();
            this.cmbTypeFilter = new System.Windows.Forms.ComboBox();
            this.lblTypeFilter = new System.Windows.Forms.Label();
            this.cmbBrandFilter = new System.Windows.Forms.ComboBox();
            this.lblBrandFilter = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.colItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInverter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSerial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCashPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLowThreshold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBottomEdit = new System.Windows.Forms.Panel();
            this.lblSelectedProduct = new System.Windows.Forms.Label();
            this.lblEditThreshold = new System.Windows.Forms.Label();
            this.nudEditThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblEditCashPrice = new System.Windows.Forms.Label();
            this.nudEditCashPrice = new System.Windows.Forms.NumericUpDown();
            this.btnSaveProductSettings = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.pnlBottomEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditCashPrice)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnExcel);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.chkInStockOnly);
            this.pnlTop.Controls.Add(this.cmbTypeFilter);
            this.pnlTop.Controls.Add(this.lblTypeFilter);
            this.pnlTop.Controls.Add(this.cmbBrandFilter);
            this.pnlTop.Controls.Add(this.lblBrandFilter);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1076, 80);
            this.pnlTop.TabIndex = 0;
            // 
            // btnExcel
            // 
            this.btnExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnExcel.FlatAppearance.BorderSize = 0;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcel.ForeColor = System.Drawing.Color.White;
            this.btnExcel.Location = new System.Drawing.Point(854, 43);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 25);
            this.btnExcel.TabIndex = 9;
            this.btnExcel.Text = "Export Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(974, 43);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 25);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // chkInStockOnly
            // 
            this.chkInStockOnly.AutoSize = true;
            this.chkInStockOnly.Location = new System.Drawing.Point(600, 47);
            this.chkInStockOnly.Name = "chkInStockOnly";
            this.chkInStockOnly.Size = new System.Drawing.Size(120, 17);
            this.chkInStockOnly.TabIndex = 7;
            this.chkInStockOnly.Text = "Show In-Stock Only";
            this.chkInStockOnly.UseVisualStyleBackColor = true;
            this.chkInStockOnly.CheckedChanged += new System.EventHandler(this.chkInStockOnly_CheckedChanged);
            // 
            // cmbTypeFilter
            // 
            this.cmbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeFilter.FormattingEnabled = true;
            this.cmbTypeFilter.Items.AddRange(new object[] {
            "All Types",
            "Split Type",
            "Window Type",
            "Floor Mounted"});
            this.cmbTypeFilter.Location = new System.Drawing.Point(460, 45);
            this.cmbTypeFilter.Name = "cmbTypeFilter";
            this.cmbTypeFilter.Size = new System.Drawing.Size(120, 21);
            this.cmbTypeFilter.TabIndex = 6;
            this.cmbTypeFilter.SelectedIndexChanged += new System.EventHandler(this.cmbTypeFilter_SelectedIndexChanged);
            // 
            // lblTypeFilter
            // 
            this.lblTypeFilter.AutoSize = true;
            this.lblTypeFilter.Location = new System.Drawing.Point(420, 48);
            this.lblTypeFilter.Name = "lblTypeFilter";
            this.lblTypeFilter.Size = new System.Drawing.Size(34, 13);
            this.lblTypeFilter.TabIndex = 5;
            this.lblTypeFilter.Text = "Type:";
            // 
            // cmbBrandFilter
            // 
            this.cmbBrandFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrandFilter.FormattingEnabled = true;
            this.cmbBrandFilter.Items.AddRange(new object[] {
            "All Brands",
            "Carrier",
            "Daikin",
            "Panasonic",
            "TCL",
            "Condura"});
            this.cmbBrandFilter.Location = new System.Drawing.Point(284, 45);
            this.cmbBrandFilter.Name = "cmbBrandFilter";
            this.cmbBrandFilter.Size = new System.Drawing.Size(120, 21);
            this.cmbBrandFilter.TabIndex = 4;
            this.cmbBrandFilter.SelectedIndexChanged += new System.EventHandler(this.cmbBrandFilter_SelectedIndexChanged);
            // 
            // lblBrandFilter
            // 
            this.lblBrandFilter.AutoSize = true;
            this.lblBrandFilter.Location = new System.Drawing.Point(240, 48);
            this.lblBrandFilter.Name = "lblBrandFilter";
            this.lblBrandFilter.Size = new System.Drawing.Size(38, 13);
            this.lblBrandFilter.TabIndex = 3;
            this.lblBrandFilter.Text = "Brand:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(65, 45);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(160, 20);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(14, 48);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(44, 13);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search:";
            // 
            // dgvInventory
            // 
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.AllowUserToDeleteRows = false;
            this.dgvInventory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemID,
            this.colBrand,
            this.colModel,
            this.colUnitType,
            this.colHP,
            this.colInverter,
            this.colSerial,
            this.colCashPrice,
            this.colStockQty,
            this.colLowThreshold});
            this.dgvInventory.Location = new System.Drawing.Point(12, 86);
            this.dgvInventory.MultiSelect = false;
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.Size = new System.Drawing.Size(1052, 434);
            this.dgvInventory.TabIndex = 1;
            this.dgvInventory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventory_CellClick);
            this.dgvInventory.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvInventory_CellFormatting);
            // 
            // colItemID
            // 
            this.colItemID.FillWeight = 40F;
            this.colItemID.HeaderText = "ID";
            this.colItemID.Name = "colItemID";
            this.colItemID.ReadOnly = true;
            // 
            // colBrand
            // 
            this.colBrand.HeaderText = "Brand";
            this.colBrand.Name = "colBrand";
            this.colBrand.ReadOnly = true;
            // 
            // colModel
            // 
            this.colModel.HeaderText = "Model";
            this.colModel.Name = "colModel";
            this.colModel.ReadOnly = true;
            // 
            // colUnitType
            // 
            this.colUnitType.HeaderText = "Type";
            this.colUnitType.Name = "colUnitType";
            this.colUnitType.ReadOnly = true;
            // 
            // colHP
            // 
            this.colHP.FillWeight = 60F;
            this.colHP.HeaderText = "HP";
            this.colHP.Name = "colHP";
            this.colHP.ReadOnly = true;
            // 
            // colInverter
            // 
            this.colInverter.FillWeight = 80F;
            this.colInverter.HeaderText = "Inverter";
            this.colInverter.Name = "colInverter";
            this.colInverter.ReadOnly = true;
            // 
            // colSerial
            // 
            this.colSerial.HeaderText = "Serial Number";
            this.colSerial.Name = "colSerial";
            this.colSerial.ReadOnly = true;
            // 
            // colCashPrice
            // 
            this.colCashPrice.HeaderText = "Selling Price (₱)";
            this.colCashPrice.Name = "colCashPrice";
            this.colCashPrice.ReadOnly = true;
            // 
            // colStockQty
            // 
            this.colStockQty.FillWeight = 50F;
            this.colStockQty.HeaderText = "Stock";
            this.colStockQty.Name = "colStockQty";
            this.colStockQty.ReadOnly = true;
            // 
            // colLowThreshold
            // 
            this.colLowThreshold.FillWeight = 55F;
            this.colLowThreshold.HeaderText = "Alert At (≤)";
            this.colLowThreshold.Name = "colLowThreshold";
            this.colLowThreshold.ReadOnly = true;
            // 
            // pnlBottomEdit
            // 
            this.pnlBottomEdit.BackColor = System.Drawing.Color.White;
            this.pnlBottomEdit.Controls.Add(this.btnSaveProductSettings);
            this.pnlBottomEdit.Controls.Add(this.nudEditCashPrice);
            this.pnlBottomEdit.Controls.Add(this.lblEditCashPrice);
            this.pnlBottomEdit.Controls.Add(this.nudEditThreshold);
            this.pnlBottomEdit.Controls.Add(this.lblEditThreshold);
            this.pnlBottomEdit.Controls.Add(this.lblSelectedProduct);
            this.pnlBottomEdit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomEdit.Location = new System.Drawing.Point(0, 526);
            this.pnlBottomEdit.Name = "pnlBottomEdit";
            this.pnlBottomEdit.Size = new System.Drawing.Size(1076, 74);
            this.pnlBottomEdit.TabIndex = 2;
            // 
            // lblSelectedProduct
            // 
            this.lblSelectedProduct.AutoSize = true;
            this.lblSelectedProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectedProduct.ForeColor = System.Drawing.Color.FromArgb(28, 61, 115);
            this.lblSelectedProduct.Location = new System.Drawing.Point(14, 10);
            this.lblSelectedProduct.Name = "lblSelectedProduct";
            this.lblSelectedProduct.Text = "Select an AC product above to customize its Low-Stock Alert Threshold or Pricing";
            // 
            // lblEditThreshold
            // 
            this.lblEditThreshold.AutoSize = true;
            this.lblEditThreshold.Location = new System.Drawing.Point(14, 40);
            this.lblEditThreshold.Text = "Low-Stock Alert At (≤):";
            // 
            // nudEditThreshold
            // 
            this.nudEditThreshold.Location = new System.Drawing.Point(155, 37);
            this.nudEditThreshold.Maximum = 1000;
            this.nudEditThreshold.Minimum = 0;
            this.nudEditThreshold.Size = new System.Drawing.Size(75, 22);
            this.nudEditThreshold.Value = 5;
            // 
            // lblEditCashPrice
            // 
            this.lblEditCashPrice.AutoSize = true;
            this.lblEditCashPrice.Location = new System.Drawing.Point(255, 40);
            this.lblEditCashPrice.Text = "Selling Price (₱):";
            // 
            // nudEditCashPrice
            // 
            this.nudEditCashPrice.DecimalPlaces = 2;
            this.nudEditCashPrice.Location = new System.Drawing.Point(345, 37);
            this.nudEditCashPrice.Maximum = 1000000;
            this.nudEditCashPrice.Size = new System.Drawing.Size(120, 22);
            this.nudEditCashPrice.ThousandsSeparator = true;
            // 
            // btnSaveProductSettings
            // 
            this.btnSaveProductSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveProductSettings.BackColor = System.Drawing.Color.FromArgb(28, 61, 115);
            this.btnSaveProductSettings.FlatAppearance.BorderSize = 0;
            this.btnSaveProductSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProductSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveProductSettings.ForeColor = System.Drawing.Color.White;
            this.btnSaveProductSettings.Location = new System.Drawing.Point(880, 22);
            this.btnSaveProductSettings.Size = new System.Drawing.Size(180, 34);
            this.btnSaveProductSettings.Text = "Save Product Settings";
            this.btnSaveProductSettings.UseVisualStyleBackColor = false;
            this.btnSaveProductSettings.Click += new System.EventHandler(this.btnSaveProductSettings_Click);
            // 
            // FormInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 600);
            this.Controls.Add(this.pnlBottomEdit);
            this.Controls.Add(this.dgvInventory);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormInventory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RAC AC Inventory & Stock Management";
            this.Load += new System.EventHandler(this.FormInventory_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.pnlBottomEdit.ResumeLayout(false);
            this.pnlBottomEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditCashPrice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblBrandFilter;
        private System.Windows.Forms.ComboBox cmbBrandFilter;
        private System.Windows.Forms.Label lblTypeFilter;
        private System.Windows.Forms.ComboBox cmbTypeFilter;
        private System.Windows.Forms.CheckBox chkInStockOnly;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInverter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSerial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCashPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLowThreshold;
        private System.Windows.Forms.Panel pnlBottomEdit;
        private System.Windows.Forms.Label lblSelectedProduct;
        private System.Windows.Forms.Label lblEditThreshold;
        private System.Windows.Forms.NumericUpDown nudEditThreshold;
        private System.Windows.Forms.Label lblEditCashPrice;
        private System.Windows.Forms.NumericUpDown nudEditCashPrice;
        private System.Windows.Forms.Button btnSaveProductSettings;
        private System.Windows.Forms.Button btnExcel;
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
