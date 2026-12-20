namespace MartPOS
{
    partial class PaymentForm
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
            this.pnlTotalBox = new System.Windows.Forms.Panel();
            this.lblTotalRiel = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.lblMethod = new System.Windows.Forms.Label();
            this.rdoCash = new System.Windows.Forms.RadioButton();
            this.rdoQR = new System.Windows.Forms.RadioButton();
            this.rdoCard = new System.Windows.Forms.RadioButton();
            this.pnlCash = new System.Windows.Forms.Panel();
            this.lblChangeRiel = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblChangeText = new System.Windows.Forms.Label();
            this.btn100 = new System.Windows.Forms.Button();
            this.btn50 = new System.Windows.Forms.Button();
            this.btn20 = new System.Windows.Forms.Button();
            this.btn10 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btnExact = new System.Windows.Forms.Button();
            this.pnlCashBox = new System.Windows.Forms.Panel();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.lblCash = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.pnlTotalBox.SuspendLayout();
            this.pnlCash.SuspendLayout();
            this.pnlCashBox.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTitle.Location = new System.Drawing.Point(22, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(104, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Payment";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSub.Location = new System.Drawing.Point(25, 52);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(220, 21);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Choose how the customer pays.";
            //
            // pnlTotalBox
            //
            this.pnlTotalBox.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlTotalBox.Controls.Add(this.lblTotalRiel);
            this.pnlTotalBox.Controls.Add(this.lblTotal);
            this.pnlTotalBox.Controls.Add(this.lblTotalText);
            this.pnlTotalBox.Location = new System.Drawing.Point(24, 88);
            this.pnlTotalBox.Name = "pnlTotalBox";
            this.pnlTotalBox.Size = new System.Drawing.Size(432, 92);
            this.pnlTotalBox.TabIndex = 2;
            //
            // lblTotalText
            //
            this.lblTotalText.AutoSize = true;
            this.lblTotalText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTotalText.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblTotalText.Location = new System.Drawing.Point(18, 14);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(83, 21);
            this.lblTotalText.TabIndex = 0;
            this.lblTotalText.Text = "Total to pay";
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(13, 36);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(104, 50);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "$0.00";
            //
            // lblTotalRiel
            //
            this.lblTotalRiel.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTotalRiel.ForeColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.lblTotalRiel.Location = new System.Drawing.Point(216, 52);
            this.lblTotalRiel.Name = "lblTotalRiel";
            this.lblTotalRiel.Size = new System.Drawing.Size(200, 26);
            this.lblTotalRiel.TabIndex = 2;
            this.lblTotalRiel.Text = "0 Riel";
            this.lblTotalRiel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblMethod
            //
            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblMethod.Location = new System.Drawing.Point(22, 196);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(128, 23);
            this.lblMethod.TabIndex = 3;
            this.lblMethod.Text = "Payment Method";
            //
            // rdoCash
            //
            this.rdoCash.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoCash.BackColor = System.Drawing.Color.White;
            this.rdoCash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoCash.FlatAppearance.BorderSize = 0;
            this.rdoCash.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.rdoCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoCash.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdoCash.Location = new System.Drawing.Point(24, 224);
            this.rdoCash.Name = "rdoCash";
            this.rdoCash.Size = new System.Drawing.Size(136, 50);
            this.rdoCash.TabIndex = 4;
            this.rdoCash.Text = " Cash";
            this.rdoCash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoCash.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.rdoCash.UseVisualStyleBackColor = false;
            this.rdoCash.CheckedChanged += new System.EventHandler(this.rdoMethod_CheckedChanged);
            //
            // rdoQR
            //
            this.rdoQR.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoQR.BackColor = System.Drawing.Color.White;
            this.rdoQR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoQR.FlatAppearance.BorderSize = 0;
            this.rdoQR.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.rdoQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoQR.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdoQR.Location = new System.Drawing.Point(172, 224);
            this.rdoQR.Name = "rdoQR";
            this.rdoQR.Size = new System.Drawing.Size(136, 50);
            this.rdoQR.TabIndex = 5;
            this.rdoQR.Text = " ABA KHQR";
            this.rdoQR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoQR.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.rdoQR.UseVisualStyleBackColor = false;
            this.rdoQR.CheckedChanged += new System.EventHandler(this.rdoMethod_CheckedChanged);
            //
            // rdoCard
            //
            this.rdoCard.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoCard.BackColor = System.Drawing.Color.White;
            this.rdoCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoCard.FlatAppearance.BorderSize = 0;
            this.rdoCard.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.rdoCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoCard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdoCard.Location = new System.Drawing.Point(320, 224);
            this.rdoCard.Name = "rdoCard";
            this.rdoCard.Size = new System.Drawing.Size(136, 50);
            this.rdoCard.TabIndex = 6;
            this.rdoCard.Text = " Card";
            this.rdoCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoCard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.rdoCard.UseVisualStyleBackColor = false;
            this.rdoCard.CheckedChanged += new System.EventHandler(this.rdoMethod_CheckedChanged);
            //
            // pnlCash
            //
            this.pnlCash.Controls.Add(this.lblChangeRiel);
            this.pnlCash.Controls.Add(this.lblChange);
            this.pnlCash.Controls.Add(this.lblChangeText);
            this.pnlCash.Controls.Add(this.btn100);
            this.pnlCash.Controls.Add(this.btn50);
            this.pnlCash.Controls.Add(this.btn20);
            this.pnlCash.Controls.Add(this.btn10);
            this.pnlCash.Controls.Add(this.btn5);
            this.pnlCash.Controls.Add(this.btnExact);
            this.pnlCash.Controls.Add(this.pnlCashBox);
            this.pnlCash.Controls.Add(this.lblCash);
            this.pnlCash.Location = new System.Drawing.Point(24, 290);
            this.pnlCash.Name = "pnlCash";
            this.pnlCash.Size = new System.Drawing.Size(432, 184);
            this.pnlCash.TabIndex = 7;
            //
            // lblCash
            //
            this.lblCash.AutoSize = true;
            this.lblCash.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCash.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblCash.Location = new System.Drawing.Point(-2, 0);
            this.lblCash.Name = "lblCash";
            this.lblCash.Size = new System.Drawing.Size(143, 23);
            this.lblCash.TabIndex = 0;
            this.lblCash.Text = "Cash Received ($)";
            //
            // pnlCashBox
            //
            this.pnlCashBox.BackColor = System.Drawing.Color.White;
            this.pnlCashBox.Controls.Add(this.txtCash);
            this.pnlCashBox.Location = new System.Drawing.Point(0, 26);
            this.pnlCashBox.Name = "pnlCashBox";
            this.pnlCashBox.Size = new System.Drawing.Size(432, 48);
            this.pnlCashBox.TabIndex = 1;
            //
            // txtCash
            //
            this.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCash.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtCash.Location = new System.Drawing.Point(14, 9);
            this.txtCash.Name = "txtCash";
            this.txtCash.Size = new System.Drawing.Size(404, 32);
            this.txtCash.TabIndex = 0;
            this.txtCash.TextChanged += new System.EventHandler(this.txtCash_TextChanged);
            //
            // btnExact
            //
            this.btnExact.BackColor = System.Drawing.Color.White;
            this.btnExact.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExact.FlatAppearance.BorderSize = 0;
            this.btnExact.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExact.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExact.Location = new System.Drawing.Point(0, 84);
            this.btnExact.Name = "btnExact";
            this.btnExact.Size = new System.Drawing.Size(66, 36);
            this.btnExact.TabIndex = 2;
            this.btnExact.Tag = "Exact";
            this.btnExact.Text = "Exact";
            this.btnExact.UseVisualStyleBackColor = false;
            this.btnExact.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btn5
            //
            this.btn5.BackColor = System.Drawing.Color.White;
            this.btn5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn5.FlatAppearance.BorderSize = 0;
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn5.Location = new System.Drawing.Point(73, 84);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(66, 36);
            this.btn5.TabIndex = 3;
            this.btn5.Tag = "5";
            this.btn5.Text = "$5";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btn10
            //
            this.btn10.BackColor = System.Drawing.Color.White;
            this.btn10.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn10.FlatAppearance.BorderSize = 0;
            this.btn10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn10.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn10.Location = new System.Drawing.Point(146, 84);
            this.btn10.Name = "btn10";
            this.btn10.Size = new System.Drawing.Size(66, 36);
            this.btn10.TabIndex = 4;
            this.btn10.Tag = "10";
            this.btn10.Text = "$10";
            this.btn10.UseVisualStyleBackColor = false;
            this.btn10.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btn20
            //
            this.btn20.BackColor = System.Drawing.Color.White;
            this.btn20.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn20.FlatAppearance.BorderSize = 0;
            this.btn20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn20.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn20.Location = new System.Drawing.Point(219, 84);
            this.btn20.Name = "btn20";
            this.btn20.Size = new System.Drawing.Size(66, 36);
            this.btn20.TabIndex = 5;
            this.btn20.Tag = "20";
            this.btn20.Text = "$20";
            this.btn20.UseVisualStyleBackColor = false;
            this.btn20.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btn50
            //
            this.btn50.BackColor = System.Drawing.Color.White;
            this.btn50.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn50.FlatAppearance.BorderSize = 0;
            this.btn50.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn50.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn50.Location = new System.Drawing.Point(292, 84);
            this.btn50.Name = "btn50";
            this.btn50.Size = new System.Drawing.Size(66, 36);
            this.btn50.TabIndex = 6;
            this.btn50.Tag = "50";
            this.btn50.Text = "$50";
            this.btn50.UseVisualStyleBackColor = false;
            this.btn50.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btn100
            //
            this.btn100.BackColor = System.Drawing.Color.White;
            this.btn100.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn100.FlatAppearance.BorderSize = 0;
            this.btn100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn100.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn100.Location = new System.Drawing.Point(366, 84);
            this.btn100.Name = "btn100";
            this.btn100.Size = new System.Drawing.Size(66, 36);
            this.btn100.TabIndex = 7;
            this.btn100.Tag = "100";
            this.btn100.Text = "$100";
            this.btn100.UseVisualStyleBackColor = false;
            this.btn100.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // lblChangeText
            //
            this.lblChangeText.AutoSize = true;
            this.lblChangeText.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChangeText.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblChangeText.Location = new System.Drawing.Point(-2, 138);
            this.lblChangeText.Name = "lblChangeText";
            this.lblChangeText.Size = new System.Drawing.Size(71, 25);
            this.lblChangeText.TabIndex = 8;
            this.lblChangeText.Text = "Change";
            //
            // lblChange
            //
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblChange.Location = new System.Drawing.Point(132, 130);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(300, 34);
            this.lblChange.TabIndex = 9;
            this.lblChange.Text = "$0.00";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblChangeRiel
            //
            this.lblChangeRiel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChangeRiel.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblChangeRiel.Location = new System.Drawing.Point(132, 162);
            this.lblChangeRiel.Name = "lblChangeRiel";
            this.lblChangeRiel.Size = new System.Drawing.Size(300, 20);
            this.lblChangeRiel.TabIndex = 10;
            this.lblChangeRiel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblNote
            //
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblNote.Location = new System.Drawing.Point(24, 300);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(432, 70);
            this.lblNote.TabIndex = 8;
            this.lblNote.Text = "Note";
            this.lblNote.Visible = false;
            //
            // lblError
            //
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(24, 480);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(432, 24);
            this.lblError.TabIndex = 9;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnCancel.Location = new System.Drawing.Point(24, 512);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(140, 48);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnConfirm
            //
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(176, 512);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(280, 48);
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "  Confirm Payment";
            this.btnConfirm.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            //
            // PaymentForm
            //
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 584);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.pnlCash);
            this.Controls.Add(this.rdoCard);
            this.Controls.Add(this.rdoQR);
            this.Controls.Add(this.rdoCash);
            this.Controls.Add(this.lblMethod);
            this.Controls.Add(this.pnlTotalBox);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.PaymentForm_Load);
            this.pnlTotalBox.ResumeLayout(false);
            this.pnlTotalBox.PerformLayout();
            this.pnlCash.ResumeLayout(false);
            this.pnlCash.PerformLayout();
            this.pnlCashBox.ResumeLayout(false);
            this.pnlCashBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlTotalBox;
        private System.Windows.Forms.Label lblTotalText;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalRiel;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.RadioButton rdoCash;
        private System.Windows.Forms.RadioButton rdoQR;
        private System.Windows.Forms.RadioButton rdoCard;
        private System.Windows.Forms.Panel pnlCash;
        private System.Windows.Forms.Label lblCash;
        private System.Windows.Forms.Panel pnlCashBox;
        private System.Windows.Forms.TextBox txtCash;
        private System.Windows.Forms.Button btnExact;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn10;
        private System.Windows.Forms.Button btn20;
        private System.Windows.Forms.Button btn50;
        private System.Windows.Forms.Button btn100;
        private System.Windows.Forms.Label lblChangeText;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Label lblChangeRiel;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnConfirm;
    }
}
