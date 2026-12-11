namespace test1
{
    partial class FormPurchaseOrders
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpCreatePO = new System.Windows.Forms.GroupBox();
            this.btnViewCart = new System.Windows.Forms.Button();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.btnCreatePO = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblItemTotal = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.nudUnitCost = new System.Windows.Forms.NumericUpDown();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.cmbItem = new System.Windows.Forms.ComboBox();
            this.lblItem = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.grpPOHistory = new System.Windows.Forms.GroupBox();
            this.dgvPOs = new System.Windows.Forms.DataGridView();
            this.colPOID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPONumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colACUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQtyReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlPOActions = new System.Windows.Forms.Panel();
            this.btnCancelPO = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnReceiveGoods = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.grpCreatePO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.grpPOHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPOs)).BeginInit();
            this.pnlPOActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1360, 86);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 15);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 32);
            this.lblTitle.TabIndex = 0;
            // 
            // grpCreatePO
            // 
            this.grpCreatePO.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpCreatePO.BackColor = System.Drawing.Color.White;
            this.grpCreatePO.Controls.Add(this.btnViewCart);
            this.grpCreatePO.Controls.Add(this.btnAddToCart);
            this.grpCreatePO.Controls.Add(this.btnCreatePO);
            this.grpCreatePO.Controls.Add(this.txtNotes);
            this.grpCreatePO.Controls.Add(this.lblNotes);
            this.grpCreatePO.Controls.Add(this.lblItemTotal);
            this.grpCreatePO.Controls.Add(this.lblTotalTitle);
            this.grpCreatePO.Controls.Add(this.nudUnitCost);
            this.grpCreatePO.Controls.Add(this.lblUnitCost);
            this.grpCreatePO.Controls.Add(this.nudQuantity);
            this.grpCreatePO.Controls.Add(this.lblQty);
            this.grpCreatePO.Controls.Add(this.cmbItem);
            this.grpCreatePO.Controls.Add(this.lblItem);
            this.grpCreatePO.Controls.Add(this.cmbSupplier);
            this.grpCreatePO.Controls.Add(this.lblSupplier);
            this.grpCreatePO.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCreatePO.Location = new System.Drawing.Point(16, 98);
            this.grpCreatePO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCreatePO.Name = "grpCreatePO";
            this.grpCreatePO.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpCreatePO.Size = new System.Drawing.Size(467, 640);
            this.grpCreatePO.TabIndex = 1;
            this.grpCreatePO.TabStop = false;
            this.grpCreatePO.Text = "Step 1: Create Purchase Order (P.O.)";
            // 
            // btnViewCart
            // 
            this.btnViewCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnViewCart.FlatAppearance.BorderSize = 0;
            this.btnViewCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewCart.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewCart.ForeColor = System.Drawing.Color.White;
            this.btnViewCart.Location = new System.Drawing.Point(27, 581);
            this.btnViewCart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnViewCart.Name = "btnViewCart";
            this.btnViewCart.Size = new System.Drawing.Size(413, 52);
            this.btnViewCart.TabIndex = 14;
            this.btnViewCart.Text = "View Cart (0)";
            this.btnViewCart.UseVisualStyleBackColor = false;
            this.btnViewCart.Click += new System.EventHandler(this.btnViewCart_Click);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(27, 453);
            this.btnAddToCart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(413, 52);
            this.btnAddToCart.TabIndex = 13;
            this.btnAddToCart.Text = "📑  Add to Cart";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // btnCreatePO
            // 
            this.btnCreatePO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnCreatePO.FlatAppearance.BorderSize = 0;
            this.btnCreatePO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreatePO.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreatePO.ForeColor = System.Drawing.Color.White;
            this.btnCreatePO.Location = new System.Drawing.Point(27, 512);
            this.btnCreatePO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCreatePO.Name = "btnCreatePO";
            this.btnCreatePO.Size = new System.Drawing.Size(413, 52);
            this.btnCreatePO.TabIndex = 12;
            this.btnCreatePO.Text = "📑  Create Purchase Order";
            this.btnCreatePO.UseVisualStyleBackColor = false;
            this.btnCreatePO.Click += new System.EventHandler(this.btnCreatePO_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(27, 372);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(412, 73);
            this.txtNotes.TabIndex = 11;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(27, 347);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(144, 20);
            this.lblNotes.TabIndex = 10;
            this.lblNotes.Text = "PO Terms / Remarks:";
            // 
            // lblItemTotal
            // 
            this.lblItemTotal.AutoSize = true;
            this.lblItemTotal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblItemTotal.Location = new System.Drawing.Point(27, 308);
            this.lblItemTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItemTotal.Name = "lblItemTotal";
            this.lblItemTotal.Size = new System.Drawing.Size(65, 25);
            this.lblItemTotal.TabIndex = 9;
            this.lblItemTotal.Text = "₱0.00";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Location = new System.Drawing.Point(27, 283);
            this.lblTotalTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(152, 20);
            this.lblTotalTitle.TabIndex = 8;
            this.lblTotalTitle.Text = "Estimated Item Total:";
            // 
            // nudUnitCost
            // 
            this.nudUnitCost.BackColor = System.Drawing.SystemColors.Control;
            this.nudUnitCost.DecimalPlaces = 2;
            this.nudUnitCost.Increment = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudUnitCost.InterceptArrowKeys = false;
            this.nudUnitCost.Location = new System.Drawing.Point(240, 228);
            this.nudUnitCost.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nudUnitCost.Maximum = new decimal(new int[] {
            500000,
            0,
            0,
            0});
            this.nudUnitCost.Name = "nudUnitCost";
            this.nudUnitCost.ReadOnly = true;
            this.nudUnitCost.Size = new System.Drawing.Size(200, 27);
            this.nudUnitCost.TabIndex = 7;
            this.nudUnitCost.ThousandsSeparator = true;
            this.nudUnitCost.ValueChanged += new System.EventHandler(this.nudUnitCost_ValueChanged);
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Location = new System.Drawing.Point(240, 203);
            this.lblUnitCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(95, 20);
            this.lblUnitCost.TabIndex = 6;
            this.lblUnitCost.Text = "Unit Cost (₱):";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(27, 228);
            this.nudQuantity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nudQuantity.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(187, 27);
            this.nudQuantity.TabIndex = 5;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.ValueChanged += new System.EventHandler(this.nudQuantity_ValueChanged);
            this.nudQuantity.TextChanged += new System.EventHandler(this.nudQuantity_TextChanged);
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(27, 203);
            this.lblQty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(110, 20);
            this.lblQty.TabIndex = 4;
            this.lblQty.Text = "Order Quantity:";
            // 
            // cmbItem
            // 
            this.cmbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItem.FormattingEnabled = true;
            this.cmbItem.Location = new System.Drawing.Point(27, 148);
            this.cmbItem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbItem.Name = "cmbItem";
            this.cmbItem.Size = new System.Drawing.Size(412, 28);
            this.cmbItem.TabIndex = 3;
            this.cmbItem.SelectedIndexChanged += new System.EventHandler(this.cmbItem_SelectedIndexChanged);
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.Location = new System.Drawing.Point(27, 123);
            this.lblItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(163, 20);
            this.lblItem.TabIndex = 2;
            this.lblItem.Text = "Select AC Unit / Model:";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(27, 68);
            this.cmbSupplier.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(412, 28);
            this.cmbSupplier.TabIndex = 1;
            this.cmbSupplier.DropDown += new System.EventHandler(this.cmbSupplier_DropDown);
            this.cmbSupplier.SelectedIndexChanged += new System.EventHandler(this.cmbSupplier_SelectedIndexChanged);
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(27, 43);
            this.lblSupplier.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(111, 20);
            this.lblSupplier.TabIndex = 0;
            this.lblSupplier.Text = "Select Supplier:";
            // 
            // grpPOHistory
            // 
            this.grpPOHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPOHistory.BackColor = System.Drawing.Color.White;
            this.grpPOHistory.Controls.Add(this.dgvPOs);
            this.grpPOHistory.Controls.Add(this.pnlPOActions);
            this.grpPOHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPOHistory.Location = new System.Drawing.Point(500, 98);
            this.grpPOHistory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPOHistory.Name = "grpPOHistory";
            this.grpPOHistory.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPOHistory.Size = new System.Drawing.Size(844, 640);
            this.grpPOHistory.TabIndex = 2;
            this.grpPOHistory.TabStop = false;
            this.grpPOHistory.Text = "Step 2: Purchase Orders && Goods Receipt (Stock Arrival)";
            // 
            // dgvPOs
            // 
            this.dgvPOs.AllowUserToAddRows = false;
            this.dgvPOs.AllowUserToDeleteRows = false;
            this.dgvPOs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPOs.BackgroundColor = System.Drawing.Color.White;
            this.dgvPOs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPOs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPOID,
            this.colPONumber,
            this.colSupplier,
            this.colACUnit,
            this.colQty,
            this.colQtyReceived,
            this.colCost,
            this.colTotal,
            this.colDate,
            this.colStatus,
            this.colReceived});
            this.dgvPOs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPOs.Location = new System.Drawing.Point(4, 24);
            this.dgvPOs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvPOs.MultiSelect = false;
            this.dgvPOs.Name = "dgvPOs";
            this.dgvPOs.ReadOnly = true;
            this.dgvPOs.RowHeadersWidth = 51;
            this.dgvPOs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPOs.Size = new System.Drawing.Size(836, 538);
            this.dgvPOs.TabIndex = 0;
            // 
            // colPOID
            // 
            this.colPOID.FillWeight = 40F;
            this.colPOID.HeaderText = "ID";
            this.colPOID.MinimumWidth = 6;
            this.colPOID.Name = "colPOID";
            this.colPOID.ReadOnly = true;
            // 
            // colPONumber
            // 
            this.colPONumber.FillWeight = 85F;
            this.colPONumber.HeaderText = "PO #";
            this.colPONumber.MinimumWidth = 6;
            this.colPONumber.Name = "colPONumber";
            this.colPONumber.ReadOnly = true;
            // 
            // colSupplier
            // 
            this.colSupplier.HeaderText = "Supplier";
            this.colSupplier.MinimumWidth = 6;
            this.colSupplier.Name = "colSupplier";
            this.colSupplier.ReadOnly = true;
            // 
            // colACUnit
            // 
            this.colACUnit.HeaderText = "AC Unit Ordered";
            this.colACUnit.MinimumWidth = 6;
            this.colACUnit.Name = "colACUnit";
            this.colACUnit.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.FillWeight = 50F;
            this.colQty.HeaderText = "Qty";
            this.colQty.MinimumWidth = 6;
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colQtyReceived
            // 
            this.colQtyReceived.FillWeight = 50F;
            this.colQtyReceived.HeaderText = "Rcvd";
            this.colQtyReceived.MinimumWidth = 6;
            this.colQtyReceived.Name = "colQtyReceived";
            this.colQtyReceived.ReadOnly = true;
            // 
            // colCost
            // 
            this.colCost.FillWeight = 70F;
            this.colCost.HeaderText = "Cost (₱)";
            this.colCost.MinimumWidth = 6;
            this.colCost.Name = "colCost";
            this.colCost.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.FillWeight = 75F;
            this.colTotal.HeaderText = "Total (₱)";
            this.colTotal.MinimumWidth = 6;
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.FillWeight = 70F;
            this.colDate.HeaderText = "Order Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 70F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colReceived
            // 
            this.colReceived.HeaderText = "Received Date";
            this.colReceived.MinimumWidth = 6;
            this.colReceived.Name = "colReceived";
            this.colReceived.ReadOnly = true;
            // 
            // pnlPOActions
            // 
            this.pnlPOActions.Controls.Add(this.btnCancelPO);
            this.pnlPOActions.Controls.Add(this.btnExcel);
            this.pnlPOActions.Controls.Add(this.btnReceiveGoods);
            this.pnlPOActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPOActions.Location = new System.Drawing.Point(4, 562);
            this.pnlPOActions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlPOActions.Name = "pnlPOActions";
            this.pnlPOActions.Size = new System.Drawing.Size(836, 74);
            this.pnlPOActions.TabIndex = 1;
            // 
            // btnExcel
            // 
            this.btnExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnExcel.FlatAppearance.BorderSize = 0;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcel.ForeColor = System.Drawing.Color.White;
            this.btnExcel.Location = new System.Drawing.Point(16, 12);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(155, 49);
            this.btnExcel.TabIndex = 1;
            this.btnExcel.Text = "Export Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnCancelPO
            // 
            this.btnCancelPO.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelPO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCancelPO.FlatAppearance.BorderSize = 0;
            this.btnCancelPO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelPO.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelPO.ForeColor = System.Drawing.Color.White;
            this.btnCancelPO.Location = new System.Drawing.Point(181, 12);
            this.btnCancelPO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancelPO.Name = "btnCancelPO";
            this.btnCancelPO.Size = new System.Drawing.Size(140, 49);
            this.btnCancelPO.TabIndex = 2;
            this.btnCancelPO.Text = "Cancel PO";
            this.btnCancelPO.UseVisualStyleBackColor = false;
            this.btnCancelPO.Click += new System.EventHandler(this.btnCancelPO_Click);
            // 
            // btnReceiveGoods
            // 
            this.btnReceiveGoods.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReceiveGoods.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnReceiveGoods.FlatAppearance.BorderSize = 0;
            this.btnReceiveGoods.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceiveGoods.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReceiveGoods.ForeColor = System.Drawing.Color.White;
            this.btnReceiveGoods.Location = new System.Drawing.Point(331, 12);
            this.btnReceiveGoods.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReceiveGoods.Name = "btnReceiveGoods";
            this.btnReceiveGoods.Size = new System.Drawing.Size(491, 49);
            this.btnReceiveGoods.TabIndex = 0;
            this.btnReceiveGoods.Text = "📥  Confirm Delivery Arrival and Update Stock (Goods Receipt)";
            this.btnReceiveGoods.UseVisualStyleBackColor = false;
            this.btnReceiveGoods.Click += new System.EventHandler(this.btnReceiveGoods_Click);
            // 
            // FormPurchaseOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1360, 757);
            this.Controls.Add(this.grpPOHistory);
            this.Controls.Add(this.grpCreatePO);
            this.Controls.Add(this.pnlTop);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormPurchaseOrders";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Procurement & Purchase Orders";
            this.Load += new System.EventHandler(this.FormPurchaseOrders_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpCreatePO.ResumeLayout(false);
            this.grpCreatePO.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.grpPOHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPOs)).EndInit();
            this.pnlPOActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpCreatePO;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblItem;
        private System.Windows.Forms.ComboBox cmbItem;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label lblUnitCost;
        private System.Windows.Forms.NumericUpDown nudUnitCost;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblItemTotal;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnCreatePO;
        private System.Windows.Forms.GroupBox grpPOHistory;
        private System.Windows.Forms.DataGridView dgvPOs;
        private System.Windows.Forms.Panel pnlPOActions;
        private System.Windows.Forms.Button btnReceiveGoods;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPOID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPONumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colACUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQtyReceived;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceived;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Button btnViewCart;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnCancelPO;
    }
}
