namespace MartPOS
{
    partial class ProductForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.btnPhoto = new System.Windows.Forms.Button();
            this.lnkRemovePhoto = new System.Windows.Forms.LinkLabel();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlName = new System.Windows.Forms.Panel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.pnlBarcode = new System.Windows.Forms.Panel();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.pnlPrice = new System.Windows.Forms.Panel();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.pnlStock = new System.Windows.Forms.Panel();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblExtra = new System.Windows.Forms.Label();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.pnlSize = new System.Windows.Forms.Panel();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.pnlName.SuspendLayout();
            this.pnlBarcode.SuspendLayout();
            this.pnlPrice.SuspendLayout();
            this.pnlStock.SuspendLayout();
            this.pnlSize.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTitle.Location = new System.Drawing.Point(22, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add Product";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSub.Location = new System.Drawing.Point(25, 52);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(240, 21);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Fill in the new product information.";
            //
            // picPreview
            //
            this.picPreview.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.picPreview.Location = new System.Drawing.Point(24, 90);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(124, 124);
            this.picPreview.TabIndex = 2;
            this.picPreview.TabStop = false;
            //
            // btnPhoto
            //
            this.btnPhoto.BackColor = System.Drawing.Color.White;
            this.btnPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPhoto.FlatAppearance.BorderSize = 0;
            this.btnPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhoto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPhoto.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnPhoto.Location = new System.Drawing.Point(24, 222);
            this.btnPhoto.Name = "btnPhoto";
            this.btnPhoto.Size = new System.Drawing.Size(124, 34);
            this.btnPhoto.TabIndex = 10;
            this.btnPhoto.Text = " Photo...";
            this.btnPhoto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPhoto.UseVisualStyleBackColor = false;
            this.btnPhoto.Click += new System.EventHandler(this.btnPhoto_Click);
            //
            // lnkRemovePhoto
            //
            this.lnkRemovePhoto.ActiveLinkColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lnkRemovePhoto.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lnkRemovePhoto.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkRemovePhoto.LinkColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lnkRemovePhoto.Location = new System.Drawing.Point(24, 260);
            this.lnkRemovePhoto.Name = "lnkRemovePhoto";
            this.lnkRemovePhoto.Size = new System.Drawing.Size(124, 20);
            this.lnkRemovePhoto.TabIndex = 11;
            this.lnkRemovePhoto.TabStop = true;
            this.lnkRemovePhoto.Text = "Remove photo";
            this.lnkRemovePhoto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkRemovePhoto.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRemovePhoto_LinkClicked);
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblName.Location = new System.Drawing.Point(166, 88);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(114, 21);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Product Name";
            //
            // pnlName
            //
            this.pnlName.BackColor = System.Drawing.Color.White;
            this.pnlName.Controls.Add(this.txtName);
            this.pnlName.Location = new System.Drawing.Point(166, 112);
            this.pnlName.Name = "pnlName";
            this.pnlName.Size = new System.Drawing.Size(330, 40);
            this.pnlName.TabIndex = 0;
            //
            // txtName
            //
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtName.Location = new System.Drawing.Point(12, 9);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(306, 24);
            this.txtName.TabIndex = 0;
            //
            // lblBarcode
            //
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBarcode.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblBarcode.Location = new System.Drawing.Point(166, 164);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(140, 21);
            this.lblBarcode.TabIndex = 4;
            this.lblBarcode.Text = "Barcode (optional)";
            //
            // pnlBarcode
            //
            this.pnlBarcode.BackColor = System.Drawing.Color.White;
            this.pnlBarcode.Controls.Add(this.txtBarcode);
            this.pnlBarcode.Location = new System.Drawing.Point(166, 188);
            this.pnlBarcode.Name = "pnlBarcode";
            this.pnlBarcode.Size = new System.Drawing.Size(330, 40);
            this.pnlBarcode.TabIndex = 1;
            //
            // txtBarcode
            //
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBarcode.Location = new System.Drawing.Point(12, 9);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(306, 24);
            this.txtBarcode.TabIndex = 0;
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblCategory.Location = new System.Drawing.Point(22, 296);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(77, 21);
            this.lblCategory.TabIndex = 5;
            this.lblCategory.Text = "Category";
            //
            // cboCategory
            //
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(24, 321);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(228, 33);
            this.cboCategory.TabIndex = 2;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.cboCategory_SelectedIndexChanged);
            //
            // lblPrice
            //
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblPrice.Location = new System.Drawing.Point(266, 296);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(70, 21);
            this.lblPrice.TabIndex = 6;
            this.lblPrice.Text = "Price ($)";
            //
            // pnlPrice
            //
            this.pnlPrice.BackColor = System.Drawing.Color.White;
            this.pnlPrice.Controls.Add(this.txtPrice);
            this.pnlPrice.Location = new System.Drawing.Point(268, 318);
            this.pnlPrice.Name = "pnlPrice";
            this.pnlPrice.Size = new System.Drawing.Size(228, 40);
            this.pnlPrice.TabIndex = 3;
            //
            // txtPrice
            //
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPrice.Location = new System.Drawing.Point(12, 9);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(204, 24);
            this.txtPrice.TabIndex = 0;
            //
            // lblStock
            //
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblStock.Location = new System.Drawing.Point(22, 372);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(93, 21);
            this.lblStock.TabIndex = 7;
            this.lblStock.Text = "Stock (Qty)";
            //
            // pnlStock
            //
            this.pnlStock.BackColor = System.Drawing.Color.White;
            this.pnlStock.Controls.Add(this.txtStock);
            this.pnlStock.Location = new System.Drawing.Point(24, 396);
            this.pnlStock.Name = "pnlStock";
            this.pnlStock.Size = new System.Drawing.Size(228, 40);
            this.pnlStock.TabIndex = 4;
            //
            // txtStock
            //
            this.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStock.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtStock.Location = new System.Drawing.Point(12, 9);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(204, 24);
            this.txtStock.TabIndex = 0;
            //
            // lblExtra
            //
            this.lblExtra.AutoSize = true;
            this.lblExtra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblExtra.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblExtra.Location = new System.Drawing.Point(266, 372);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(97, 21);
            this.lblExtra.TabIndex = 8;
            this.lblExtra.Text = "Expiry Date";
            //
            // dtpExpiry
            //
            this.dtpExpiry.CustomFormat = "dd MMM yyyy";
            this.dtpExpiry.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExpiry.Location = new System.Drawing.Point(268, 399);
            this.dtpExpiry.Name = "dtpExpiry";
            this.dtpExpiry.Size = new System.Drawing.Size(228, 32);
            this.dtpExpiry.TabIndex = 5;
            //
            // pnlSize
            //
            this.pnlSize.BackColor = System.Drawing.Color.White;
            this.pnlSize.Controls.Add(this.txtSize);
            this.pnlSize.Location = new System.Drawing.Point(268, 396);
            this.pnlSize.Name = "pnlSize";
            this.pnlSize.Size = new System.Drawing.Size(228, 40);
            this.pnlSize.TabIndex = 6;
            //
            // txtSize
            //
            this.txtSize.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSize.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSize.Location = new System.Drawing.Point(12, 9);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(204, 24);
            this.txtSize.TabIndex = 0;
            //
            // lblType
            //
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblType.Location = new System.Drawing.Point(24, 446);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(472, 22);
            this.lblType.TabIndex = 9;
            this.lblType.Text = "Type: General product";
            //
            // lblError
            //
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(24, 474);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(472, 24);
            this.lblError.TabIndex = 12;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnCancel.Location = new System.Drawing.Point(24, 510);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(140, 48);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(176, 510);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(320, 48);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "  Save Product";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // ProductForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 580);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.pnlSize);
            this.Controls.Add(this.dtpExpiry);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.pnlStock);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.pnlPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.pnlBarcode);
            this.Controls.Add(this.lblBarcode);
            this.Controls.Add(this.pnlName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lnkRemovePhoto);
            this.Controls.Add(this.btnPhoto);
            this.Controls.Add(this.picPreview);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Product";
            this.Load += new System.EventHandler(this.ProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.pnlName.ResumeLayout(false);
            this.pnlName.PerformLayout();
            this.pnlBarcode.ResumeLayout(false);
            this.pnlBarcode.PerformLayout();
            this.pnlPrice.ResumeLayout(false);
            this.pnlPrice.PerformLayout();
            this.pnlStock.ResumeLayout(false);
            this.pnlStock.PerformLayout();
            this.pnlSize.ResumeLayout(false);
            this.pnlSize.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Button btnPhoto;
        private System.Windows.Forms.LinkLabel lnkRemovePhoto;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Panel pnlName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.Panel pnlBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Panel pnlPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Panel pnlStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Panel pnlSize;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}
