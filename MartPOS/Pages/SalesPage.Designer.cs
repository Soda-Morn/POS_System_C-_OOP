namespace MartPOS
{
    partial class SalesPage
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnVoid = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchIcon = new System.Windows.Forms.Label();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.pnlList = new System.Windows.Forms.Panel();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCashier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlListHead = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.pnlToolbar.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.pnlListHead.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlToolbar
            //
            this.pnlToolbar.Controls.Add(this.btnVoid);
            this.pnlToolbar.Controls.Add(this.btnRefresh);
            this.pnlToolbar.Controls.Add(this.btnView);
            this.pnlToolbar.Controls.Add(this.cboFilter);
            this.pnlToolbar.Controls.Add(this.pnlSearch);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1128, 46);
            this.pnlToolbar.TabIndex = 0;
            //
            // pnlSearch
            //
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.Controls.Add(this.lblHint);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblSearchIcon);
            this.pnlSearch.Location = new System.Drawing.Point(0, 0);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(340, 46);
            this.pnlSearch.TabIndex = 0;
            //
            // lblSearchIcon
            //
            this.lblSearchIcon.Location = new System.Drawing.Point(8, 0);
            this.lblSearchIcon.Name = "lblSearchIcon";
            this.lblSearchIcon.Size = new System.Drawing.Size(32, 46);
            this.lblSearchIcon.TabIndex = 0;
            //
            // lblHint
            //
            this.lblHint.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblHint.Location = new System.Drawing.Point(44, 11);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(284, 24);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "Search receipt no, customer or cashier...";
            this.lblHint.Click += new System.EventHandler(this.lblHint_Click);
            //
            // txtSearch
            //
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(44, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(284, 24);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // cboFilter
            //
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFilter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboFilter.FormattingEnabled = true;
            this.cboFilter.Location = new System.Drawing.Point(356, 7);
            this.cboFilter.Name = "cboFilter";
            this.cboFilter.Size = new System.Drawing.Size(200, 32);
            this.cboFilter.TabIndex = 1;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            //
            // btnView
            //
            this.btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnView.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.White;
            this.btnView.Location = new System.Drawing.Point(968, 0);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(160, 46);
            this.btnView.TabIndex = 4;
            this.btnView.Text = " View Receipt";
            this.btnView.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnRefresh.Location = new System.Drawing.Point(846, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 46);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = " Refresh";
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnVoid
            //
            this.btnVoid.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVoid.BackColor = System.Drawing.Color.White;
            this.btnVoid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVoid.FlatAppearance.BorderSize = 0;
            this.btnVoid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoid.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnVoid.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnVoid.Location = new System.Drawing.Point(724, 0);
            this.btnVoid.Name = "btnVoid";
            this.btnVoid.Size = new System.Drawing.Size(110, 46);
            this.btnVoid.TabIndex = 2;
            this.btnVoid.Text = " Void Sale";
            this.btnVoid.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVoid.UseVisualStyleBackColor = false;
            this.btnVoid.Click += new System.EventHandler(this.btnVoid_Click);
            //
            // pnlGap
            //
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap.Location = new System.Drawing.Point(0, 46);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.Size = new System.Drawing.Size(1128, 16);
            this.pnlGap.TabIndex = 1;
            //
            // pnlList
            //
            this.pnlList.BackColor = System.Drawing.Color.White;
            this.pnlList.Controls.Add(this.dgvSales);
            this.pnlList.Controls.Add(this.pnlListHead);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlList.Location = new System.Drawing.Point(0, 62);
            this.pnlList.Name = "pnlList";
            this.pnlList.Padding = new System.Windows.Forms.Padding(16, 12, 16, 16);
            this.pnlList.Size = new System.Drawing.Size(1128, 672);
            this.pnlList.TabIndex = 2;
            //
            // pnlListHead
            //
            this.pnlListHead.Controls.Add(this.lblCount);
            this.pnlListHead.Controls.Add(this.lblListTitle);
            this.pnlListHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlListHead.Location = new System.Drawing.Point(16, 12);
            this.pnlListHead.Name = "pnlListHead";
            this.pnlListHead.Size = new System.Drawing.Size(1096, 46);
            this.pnlListHead.TabIndex = 0;
            //
            // lblListTitle
            //
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblListTitle.Location = new System.Drawing.Point(-2, 4);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(130, 30);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "Sales History";
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCount.Location = new System.Drawing.Point(546, 8);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(550, 24);
            this.lblCount.TabIndex = 1;
            this.lblCount.Text = "Showing 0 receipts";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dgvSales
            //
            this.dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colDate,
            this.colCustomer,
            this.colCashier,
            this.colItems,
            this.colPayment,
            this.colDiscount,
            this.colTotal,
            this.colStatus});
            this.dgvSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSales.Location = new System.Drawing.Point(16, 58);
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.RowHeadersWidth = 51;
            this.dgvSales.Size = new System.Drawing.Size(1096, 598);
            this.dgvSales.TabIndex = 1;
            this.dgvSales.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSales_CellDoubleClick);
            //
            // colId
            //
            this.colId.FillWeight = 55F;
            this.colId.HeaderText = "Receipt";
            this.colId.Name = "colId";
            //
            // colDate
            //
            this.colDate.FillWeight = 110F;
            this.colDate.HeaderText = "Date & Time";
            this.colDate.Name = "colDate";
            //
            // colCustomer
            //
            this.colCustomer.FillWeight = 160F;
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "colCustomer";
            //
            // colCashier
            //
            this.colCashier.FillWeight = 95F;
            this.colCashier.HeaderText = "Cashier";
            this.colCashier.Name = "colCashier";
            //
            // colItems
            //
            this.colItems.FillWeight = 65F;
            this.colItems.HeaderText = "Items";
            this.colItems.Name = "colItems";
            //
            // colPayment
            //
            this.colPayment.FillWeight = 65F;
            this.colPayment.HeaderText = "Payment";
            this.colPayment.Name = "colPayment";
            //
            // colDiscount
            //
            this.colDiscount.FillWeight = 55F;
            this.colDiscount.HeaderText = "Discount";
            this.colDiscount.Name = "colDiscount";
            //
            // colTotal
            //
            this.colTotal.FillWeight = 110F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            //
            // colStatus
            //
            this.colStatus.FillWeight = 85F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            //
            // SalesPage
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.pnlToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "SalesPage";
            this.Size = new System.Drawing.Size(1128, 734);
            this.Load += new System.EventHandler(this.SalesPage_Load);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.pnlListHead.ResumeLayout(false);
            this.pnlListHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnVoid;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Panel pnlListHead;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCashier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
