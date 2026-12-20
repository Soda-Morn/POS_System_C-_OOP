namespace MartPOS
{
    partial class SellPage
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
            this.pnlCart = new System.Windows.Forms.Panel();
            this.flpCart = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCartBottom = new System.Windows.Forms.Panel();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlDiscountBox = new System.Windows.Forms.Panel();
            this.lblDiscountNote = new System.Windows.Forms.Label();
            this.lblDiscountTitle = new System.Windows.Forms.Label();
            this.lblGift = new System.Windows.Forms.Label();
            this.lblRiel = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.pnlLine2 = new System.Windows.Forms.Panel();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblTaxText = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblDiscountText = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblSubtotalText = new System.Windows.Forms.Label();
            this.pnlLine1 = new System.Windows.Forms.Panel();
            this.pnlCustomer = new System.Windows.Forms.Panel();
            this.btnNewCustomer = new System.Windows.Forms.Button();
            this.pnlCustomerBox = new System.Windows.Forms.Panel();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlCartHead = new System.Windows.Forms.Panel();
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.lblItemCount = new System.Windows.Forms.Label();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.pnlGapRight = new System.Windows.Forms.Panel();
            this.pnlBar = new System.Windows.Forms.Panel();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchIcon = new System.Windows.Forms.Label();
            this.pnlBarGap = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlGap1 = new System.Windows.Forms.Panel();
            this.flpCategory = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnDrinks = new System.Windows.Forms.Button();
            this.btnSnacks = new System.Windows.Forms.Button();
            this.btnFood = new System.Windows.Forms.Button();
            this.btnHousehold = new System.Windows.Forms.Button();
            this.btnPersonal = new System.Windows.Forms.Button();
            this.pnlGap2 = new System.Windows.Forms.Panel();
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCart.SuspendLayout();
            this.pnlCartBottom.SuspendLayout();
            this.pnlDiscountBox.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.pnlCartHead.SuspendLayout();
            this.pnlBar.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.flpCategory.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCart
            //
            this.pnlCart.BackColor = System.Drawing.Color.White;
            this.pnlCart.Controls.Add(this.flpCart);
            this.pnlCart.Controls.Add(this.pnlCartBottom);
            this.pnlCart.Controls.Add(this.pnlCustomer);
            this.pnlCart.Controls.Add(this.pnlCartHead);
            this.pnlCart.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCart.Location = new System.Drawing.Point(748, 0);
            this.pnlCart.Name = "pnlCart";
            this.pnlCart.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCart.Size = new System.Drawing.Size(380, 734);
            this.pnlCart.TabIndex = 0;
            //
            // pnlCartHead
            //
            this.pnlCartHead.Controls.Add(this.lblOrderNo);
            this.pnlCartHead.Controls.Add(this.lblItemCount);
            this.pnlCartHead.Controls.Add(this.lblOrderTitle);
            this.pnlCartHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCartHead.Location = new System.Drawing.Point(16, 16);
            this.pnlCartHead.Name = "pnlCartHead";
            this.pnlCartHead.Size = new System.Drawing.Size(348, 58);
            this.pnlCartHead.TabIndex = 0;
            //
            // lblOrderTitle
            //
            this.lblOrderTitle.AutoSize = true;
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblOrderTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblOrderTitle.Location = new System.Drawing.Point(-2, 0);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(160, 30);
            this.lblOrderTitle.TabIndex = 0;
            this.lblOrderTitle.Text = "Order Summary";
            //
            // lblItemCount
            //
            this.lblItemCount.AutoSize = true;
            this.lblItemCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemCount.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblItemCount.Location = new System.Drawing.Point(0, 30);
            this.lblItemCount.Name = "lblItemCount";
            this.lblItemCount.Size = new System.Drawing.Size(52, 20);
            this.lblItemCount.TabIndex = 1;
            this.lblItemCount.Text = "0 items";
            //
            // lblOrderNo
            //
            this.lblOrderNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOrderNo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderNo.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblOrderNo.Location = new System.Drawing.Point(198, 3);
            this.lblOrderNo.Name = "lblOrderNo";
            this.lblOrderNo.Size = new System.Drawing.Size(150, 26);
            this.lblOrderNo.TabIndex = 2;
            this.lblOrderNo.Text = "#S0001";
            this.lblOrderNo.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // pnlCustomer
            //
            this.pnlCustomer.Controls.Add(this.btnNewCustomer);
            this.pnlCustomer.Controls.Add(this.pnlCustomerBox);
            this.pnlCustomer.Controls.Add(this.lblCustomer);
            this.pnlCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustomer.Location = new System.Drawing.Point(16, 74);
            this.pnlCustomer.Name = "pnlCustomer";
            this.pnlCustomer.Size = new System.Drawing.Size(348, 68);
            this.pnlCustomer.TabIndex = 1;
            //
            // lblCustomer
            //
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblCustomer.Location = new System.Drawing.Point(0, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(73, 20);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer";
            //
            // cboCustomer
            //
            this.cboCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCustomer.BackColor = System.Drawing.Color.White;
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(8, 4);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(286, 31);
            this.cboCustomer.TabIndex = 0;
            //
            // pnlCustomerBox
            //
            this.pnlCustomerBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCustomerBox.BackColor = System.Drawing.Color.White;
            this.pnlCustomerBox.Controls.Add(this.cboCustomer);
            this.pnlCustomerBox.Location = new System.Drawing.Point(0, 23);
            this.pnlCustomerBox.Name = "pnlCustomerBox";
            this.pnlCustomerBox.Size = new System.Drawing.Size(302, 38);
            this.pnlCustomerBox.TabIndex = 1;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);
            //
            // btnNewCustomer
            //
            this.btnNewCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewCustomer.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnNewCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewCustomer.FlatAppearance.BorderSize = 0;
            this.btnNewCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewCustomer.Location = new System.Drawing.Point(310, 23);
            this.btnNewCustomer.Name = "btnNewCustomer";
            this.btnNewCustomer.Size = new System.Drawing.Size(38, 38);
            this.btnNewCustomer.TabIndex = 2;
            this.btnNewCustomer.UseVisualStyleBackColor = false;
            this.btnNewCustomer.Click += new System.EventHandler(this.btnNewCustomer_Click);
            //
            // flpCart
            //
            this.flpCart.AutoScroll = true;
            this.flpCart.BackColor = System.Drawing.Color.White;
            this.flpCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpCart.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpCart.Location = new System.Drawing.Point(16, 142);
            this.flpCart.Name = "flpCart";
            this.flpCart.Size = new System.Drawing.Size(348, 276);
            this.flpCart.TabIndex = 2;
            this.flpCart.WrapContents = false;
            this.flpCart.Resize += new System.EventHandler(this.flpCart_Resize);
            //
            // pnlCartBottom
            //
            this.pnlCartBottom.Controls.Add(this.btnPay);
            this.pnlCartBottom.Controls.Add(this.btnClear);
            this.pnlCartBottom.Controls.Add(this.pnlDiscountBox);
            this.pnlCartBottom.Controls.Add(this.lblRiel);
            this.pnlCartBottom.Controls.Add(this.lblTotal);
            this.pnlCartBottom.Controls.Add(this.lblTotalText);
            this.pnlCartBottom.Controls.Add(this.pnlLine2);
            this.pnlCartBottom.Controls.Add(this.lblTax);
            this.pnlCartBottom.Controls.Add(this.lblTaxText);
            this.pnlCartBottom.Controls.Add(this.lblDiscount);
            this.pnlCartBottom.Controls.Add(this.lblDiscountText);
            this.pnlCartBottom.Controls.Add(this.lblSubtotal);
            this.pnlCartBottom.Controls.Add(this.lblSubtotalText);
            this.pnlCartBottom.Controls.Add(this.pnlLine1);
            this.pnlCartBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartBottom.Location = new System.Drawing.Point(16, 418);
            this.pnlCartBottom.Name = "pnlCartBottom";
            this.pnlCartBottom.Size = new System.Drawing.Size(348, 300);
            this.pnlCartBottom.TabIndex = 3;
            //
            // pnlLine1
            //
            this.pnlLine1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLine1.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.pnlLine1.Location = new System.Drawing.Point(0, 4);
            this.pnlLine1.Name = "pnlLine1";
            this.pnlLine1.Size = new System.Drawing.Size(348, 1);
            this.pnlLine1.TabIndex = 0;
            //
            // lblSubtotalText
            //
            this.lblSubtotalText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtotalText.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblSubtotalText.Location = new System.Drawing.Point(0, 14);
            this.lblSubtotalText.Name = "lblSubtotalText";
            this.lblSubtotalText.Size = new System.Drawing.Size(150, 24);
            this.lblSubtotalText.TabIndex = 1;
            this.lblSubtotalText.Text = "Subtotal";
            //
            // lblSubtotal
            //
            this.lblSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtotal.Location = new System.Drawing.Point(198, 14);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(150, 24);
            this.lblSubtotal.TabIndex = 2;
            this.lblSubtotal.Text = "$0.00";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // lblDiscountText
            //
            this.lblDiscountText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscountText.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblDiscountText.Location = new System.Drawing.Point(0, 42);
            this.lblDiscountText.Name = "lblDiscountText";
            this.lblDiscountText.Size = new System.Drawing.Size(150, 24);
            this.lblDiscountText.TabIndex = 3;
            this.lblDiscountText.Text = "Discount";
            //
            // lblDiscount
            //
            this.lblDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblDiscount.Location = new System.Drawing.Point(198, 42);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(150, 24);
            this.lblDiscount.TabIndex = 4;
            this.lblDiscount.Text = "-$0.00";
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // lblTaxText
            //
            this.lblTaxText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTaxText.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblTaxText.Location = new System.Drawing.Point(0, 70);
            this.lblTaxText.Name = "lblTaxText";
            this.lblTaxText.Size = new System.Drawing.Size(150, 24);
            this.lblTaxText.TabIndex = 5;
            this.lblTaxText.Text = "VAT (10%)";
            //
            // lblTax
            //
            this.lblTax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTax.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTax.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTax.Location = new System.Drawing.Point(198, 70);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(150, 24);
            this.lblTax.TabIndex = 6;
            this.lblTax.Text = "$0.00";
            this.lblTax.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // pnlLine2
            //
            this.pnlLine2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLine2.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.pnlLine2.Location = new System.Drawing.Point(0, 102);
            this.pnlLine2.Name = "pnlLine2";
            this.pnlLine2.Size = new System.Drawing.Size(348, 1);
            this.pnlLine2.TabIndex = 7;
            //
            // lblTotalText
            //
            this.lblTotalText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalText.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTotalText.Location = new System.Drawing.Point(0, 114);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(160, 30);
            this.lblTotalText.TabIndex = 8;
            this.lblTotalText.Text = "Total Payment";
            //
            // lblTotal
            //
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTotal.Location = new System.Drawing.Point(158, 108);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(190, 36);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "$0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // lblRiel
            //
            this.lblRiel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRiel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRiel.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRiel.Location = new System.Drawing.Point(158, 143);
            this.lblRiel.Name = "lblRiel";
            this.lblRiel.Size = new System.Drawing.Size(190, 20);
            this.lblRiel.TabIndex = 10;
            this.lblRiel.Text = "0 Riel";
            this.lblRiel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // pnlDiscountBox
            //
            this.pnlDiscountBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDiscountBox.BackColor = System.Drawing.Color.White;
            this.pnlDiscountBox.Controls.Add(this.lblDiscountNote);
            this.pnlDiscountBox.Controls.Add(this.lblDiscountTitle);
            this.pnlDiscountBox.Controls.Add(this.lblGift);
            this.pnlDiscountBox.Location = new System.Drawing.Point(0, 174);
            this.pnlDiscountBox.Name = "pnlDiscountBox";
            this.pnlDiscountBox.Size = new System.Drawing.Size(348, 54);
            this.pnlDiscountBox.TabIndex = 11;
            //
            // lblGift
            //
            this.lblGift.Location = new System.Drawing.Point(12, 13);
            this.lblGift.Name = "lblGift";
            this.lblGift.Size = new System.Drawing.Size(28, 28);
            this.lblGift.TabIndex = 0;
            //
            // lblDiscountTitle
            //
            this.lblDiscountTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiscountTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDiscountTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblDiscountTitle.Location = new System.Drawing.Point(48, 8);
            this.lblDiscountTitle.Name = "lblDiscountTitle";
            this.lblDiscountTitle.Size = new System.Drawing.Size(290, 21);
            this.lblDiscountTitle.TabIndex = 1;
            this.lblDiscountTitle.Text = "Member Discount";
            //
            // lblDiscountNote
            //
            this.lblDiscountNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiscountNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDiscountNote.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDiscountNote.Location = new System.Drawing.Point(48, 28);
            this.lblDiscountNote.Name = "lblDiscountNote";
            this.lblDiscountNote.Size = new System.Drawing.Size(290, 19);
            this.lblDiscountNote.TabIndex = 2;
            this.lblDiscountNote.Text = "Choose a member to get 5% or VIP 10% off";
            //
            // btnClear
            //
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnClear.Location = new System.Drawing.Point(0, 242);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 48);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnPay
            //
            this.btnPay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Location = new System.Drawing.Point(110, 242);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(238, 48);
            this.btnPay.TabIndex = 13;
            this.btnPay.Text = "  Confirm Payment";
            this.btnPay.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            //
            // pnlGapRight
            //
            this.pnlGapRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGapRight.Location = new System.Drawing.Point(730, 0);
            this.pnlGapRight.Name = "pnlGapRight";
            this.pnlGapRight.Size = new System.Drawing.Size(18, 734);
            this.pnlGapRight.TabIndex = 1;
            //
            // pnlBar
            //
            this.pnlBar.Controls.Add(this.pnlSearch);
            this.pnlBar.Controls.Add(this.pnlBarGap);
            this.pnlBar.Controls.Add(this.btnRefresh);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Location = new System.Drawing.Point(0, 0);
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.Size = new System.Drawing.Size(730, 46);
            this.pnlBar.TabIndex = 2;
            //
            // pnlSearch
            //
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.Controls.Add(this.lblHint);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblSearchIcon);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearch.Location = new System.Drawing.Point(0, 0);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(606, 46);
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
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblHint.Location = new System.Drawing.Point(44, 11);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(548, 24);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "Search product name, or scan barcode and press Enter...";
            this.lblHint.Click += new System.EventHandler(this.lblHint_Click);
            //
            // txtSearch
            //
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(44, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(548, 24);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            //
            // pnlBarGap
            //
            this.pnlBarGap.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBarGap.Location = new System.Drawing.Point(606, 0);
            this.pnlBarGap.Name = "pnlBarGap";
            this.pnlBarGap.Size = new System.Drawing.Size(12, 46);
            this.pnlBarGap.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnRefresh.Location = new System.Drawing.Point(618, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(112, 46);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = " Refresh";
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // pnlGap1
            //
            this.pnlGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap1.Location = new System.Drawing.Point(0, 46);
            this.pnlGap1.Name = "pnlGap1";
            this.pnlGap1.Size = new System.Drawing.Size(730, 14);
            this.pnlGap1.TabIndex = 3;
            //
            // flpCategory
            //
            this.flpCategory.Controls.Add(this.btnAll);
            this.flpCategory.Controls.Add(this.btnDrinks);
            this.flpCategory.Controls.Add(this.btnSnacks);
            this.flpCategory.Controls.Add(this.btnFood);
            this.flpCategory.Controls.Add(this.btnHousehold);
            this.flpCategory.Controls.Add(this.btnPersonal);
            this.flpCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpCategory.Location = new System.Drawing.Point(0, 60);
            this.flpCategory.Name = "flpCategory";
            this.flpCategory.Size = new System.Drawing.Size(730, 42);
            this.flpCategory.TabIndex = 4;
            this.flpCategory.WrapContents = false;
            //
            // btnAll
            //
            this.btnAll.AutoSize = true;
            this.btnAll.BackColor = System.Drawing.Color.White;
            this.btnAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAll.FlatAppearance.BorderSize = 0;
            this.btnAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAll.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnAll.Location = new System.Drawing.Point(0, 0);
            this.btnAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAll.MinimumSize = new System.Drawing.Size(0, 40);
            this.btnAll.Name = "btnAll";
            this.btnAll.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnAll.Size = new System.Drawing.Size(80, 40);
            this.btnAll.TabIndex = 0;
            this.btnAll.Tag = "All";
            this.btnAll.Text = "All";
            this.btnAll.UseVisualStyleBackColor = false;
            this.btnAll.Click += new System.EventHandler(this.btnCategory_Click);
            //
            // btnDrinks
            //
            this.btnDrinks.AutoSize = true;
            this.btnDrinks.BackColor = System.Drawing.Color.White;
            this.btnDrinks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDrinks.FlatAppearance.BorderSize = 0;
            this.btnDrinks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDrinks.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnDrinks.Location = new System.Drawing.Point(88, 0);
            this.btnDrinks.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDrinks.MinimumSize = new System.Drawing.Size(0, 40);
            this.btnDrinks.Name = "btnDrinks";
            this.btnDrinks.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnDrinks.Size = new System.Drawing.Size(90, 40);
            this.btnDrinks.TabIndex = 1;
            this.btnDrinks.Tag = "Drinks";
            this.btnDrinks.Text = "Drinks";
            this.btnDrinks.UseVisualStyleBackColor = false;
            this.btnDrinks.Click += new System.EventHandler(this.btnCategory_Click);
            //
            // btnSnacks
            //
            this.btnSnacks.AutoSize = true;
            this.btnSnacks.BackColor = System.Drawing.Color.White;
            this.btnSnacks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSnacks.FlatAppearance.BorderSize = 0;
            this.btnSnacks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSnacks.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSnacks.Location = new System.Drawing.Point(186, 0);
            this.btnSnacks.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSnacks.MinimumSize = new System.Drawing.Size(0, 40);
            this.btnSnacks.Name = "btnSnacks";
            this.btnSnacks.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnSnacks.Size = new System.Drawing.Size(90, 40);
            this.btnSnacks.TabIndex = 2;
            this.btnSnacks.Tag = "Snacks";
            this.btnSnacks.Text = "Snacks";
            this.btnSnacks.UseVisualStyleBackColor = false;
            this.btnSnacks.Click += new System.EventHandler(this.btnCategory_Click);
            //
            // btnFood
            //
            this.btnFood.AutoSize = true;
            this.btnFood.BackColor = System.Drawing.Color.White;
            this.btnFood.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFood.FlatAppearance.BorderSize = 0;
            this.btnFood.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnFood.Location = new System.Drawing.Point(284, 0);
            this.btnFood.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnFood.MinimumSize = new System.Drawing.Size(0, 40);
            this.btnFood.Name = "btnFood";
            this.btnFood.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnFood.Size = new System.Drawing.Size(80, 40);
            this.btnFood.TabIndex = 3;
            this.btnFood.Tag = "Food";
            this.btnFood.Text = "Food";
            this.btnFood.UseVisualStyleBackColor = false;
            this.btnFood.Click += new System.EventHandler(this.btnCategory_Click);
            //
            // btnHousehold
            //
            this.btnHousehold.AutoSize = true;
            this.btnHousehold.BackColor = System.Drawing.Color.White;
            this.btnHousehold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHousehold.FlatAppearance.BorderSize = 0;
            this.btnHousehold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHousehold.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnHousehold.Location = new System.Drawing.Point(372, 0);
            this.btnHousehold.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnHousehold.MinimumSize = new System.Drawing.Size(0, 40);
            this.btnHousehold.Name = "btnHousehold";
            this.btnHousehold.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnHousehold.Size = new System.Drawing.Size(110, 40);
            this.btnHousehold.TabIndex = 4;
            this.btnHousehold.Tag = "Household";
            this.btnHousehold.Text = "Household";
            this.btnHousehold.UseVisualStyleBackColor = false;
            this.btnHousehold.Click += new System.EventHandler(this.btnCategory_Click);
            //
            // btnPersonal
            //
            this.btnPersonal.AutoSize = true;
            this.btnPersonal.BackColor = System.Drawing.Color.White;
            this.btnPersonal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPersonal.FlatAppearance.BorderSize = 0;
            this.btnPersonal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonal.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnPersonal.Location = new System.Drawing.Point(490, 0);
            this.btnPersonal.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnPersonal.MinimumSize = new System.Drawing.Size(0, 40);
            this.btnPersonal.Name = "btnPersonal";
            this.btnPersonal.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnPersonal.Size = new System.Drawing.Size(130, 40);
            this.btnPersonal.TabIndex = 5;
            this.btnPersonal.Tag = "Personal Care";
            this.btnPersonal.Text = "Personal Care";
            this.btnPersonal.UseVisualStyleBackColor = false;
            this.btnPersonal.Click += new System.EventHandler(this.btnCategory_Click);
            //
            // pnlGap2
            //
            this.pnlGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap2.Location = new System.Drawing.Point(0, 102);
            this.pnlGap2.Name = "pnlGap2";
            this.pnlGap2.Size = new System.Drawing.Size(730, 16);
            this.pnlGap2.TabIndex = 5;
            //
            // flpProducts
            //
            this.flpProducts.AutoScroll = true;
            this.flpProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpProducts.Location = new System.Drawing.Point(0, 118);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Size = new System.Drawing.Size(730, 616);
            this.flpProducts.TabIndex = 6;
            this.flpProducts.Resize += new System.EventHandler(this.flpProducts_Resize);
            //
            // SellPage
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.flpProducts);
            this.Controls.Add(this.pnlGap2);
            this.Controls.Add(this.flpCategory);
            this.Controls.Add(this.pnlGap1);
            this.Controls.Add(this.pnlBar);
            this.Controls.Add(this.pnlGapRight);
            this.Controls.Add(this.pnlCart);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "SellPage";
            this.Size = new System.Drawing.Size(1128, 734);
            this.Load += new System.EventHandler(this.SellPage_Load);
            this.pnlCart.ResumeLayout(false);
            this.pnlCartBottom.ResumeLayout(false);
            this.pnlDiscountBox.ResumeLayout(false);
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.pnlCartHead.ResumeLayout(false);
            this.pnlCartHead.PerformLayout();
            this.pnlBar.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.flpCategory.ResumeLayout(false);
            this.flpCategory.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCart;
        private System.Windows.Forms.Panel pnlCartHead;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Label lblItemCount;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.Panel pnlCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Panel pnlCustomerBox;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Button btnNewCustomer;
        private System.Windows.Forms.FlowLayoutPanel flpCart;
        private System.Windows.Forms.Panel pnlCartBottom;
        private System.Windows.Forms.Panel pnlLine1;
        private System.Windows.Forms.Label lblSubtotalText;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscountText;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblTaxText;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Panel pnlLine2;
        private System.Windows.Forms.Label lblTotalText;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblRiel;
        private System.Windows.Forms.Panel pnlDiscountBox;
        private System.Windows.Forms.Label lblGift;
        private System.Windows.Forms.Label lblDiscountTitle;
        private System.Windows.Forms.Label lblDiscountNote;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Panel pnlGapRight;
        private System.Windows.Forms.Panel pnlBar;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlBarGap;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlGap1;
        private System.Windows.Forms.FlowLayoutPanel flpCategory;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnDrinks;
        private System.Windows.Forms.Button btnSnacks;
        private System.Windows.Forms.Button btnFood;
        private System.Windows.Forms.Button btnHousehold;
        private System.Windows.Forms.Button btnPersonal;
        private System.Windows.Forms.Panel pnlGap2;
        private System.Windows.Forms.FlowLayoutPanel flpProducts;
    }
}
