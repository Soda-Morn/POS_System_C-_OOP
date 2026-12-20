namespace MartPOS
{
    partial class DashboardPage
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardSales = new System.Windows.Forms.Panel();
            this.lblSalesNote = new System.Windows.Forms.Label();
            this.lblSalesValue = new System.Windows.Forms.Label();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.lblSalesIcon = new System.Windows.Forms.Label();
            this.pnlCardOrders = new System.Windows.Forms.Panel();
            this.lblOrdersNote = new System.Windows.Forms.Label();
            this.lblOrdersValue = new System.Windows.Forms.Label();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.lblOrdersIcon = new System.Windows.Forms.Label();
            this.pnlCardItems = new System.Windows.Forms.Panel();
            this.lblItemsNote = new System.Windows.Forms.Label();
            this.lblItemsValue = new System.Windows.Forms.Label();
            this.lblItemsTitle = new System.Windows.Forms.Label();
            this.lblItemsIcon = new System.Windows.Forms.Label();
            this.pnlCardStock = new System.Windows.Forms.Panel();
            this.lblStockNote = new System.Windows.Forms.Label();
            this.lblStockValue = new System.Windows.Forms.Label();
            this.lblStockTitle = new System.Windows.Forms.Label();
            this.lblStockIcon = new System.Windows.Forms.Label();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.chartWeek = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlChartHead = new System.Windows.Forms.Panel();
            this.lblChartSub = new System.Windows.Forms.Label();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.dgvTop = new System.Windows.Forms.DataGridView();
            this.colTName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTopHead = new System.Windows.Forms.Panel();
            this.lblTopTitle = new System.Windows.Forms.Label();
            this.pnlRecent = new System.Windows.Forms.Panel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.colRId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRecentHead = new System.Windows.Forms.Panel();
            this.lnkViewAll = new System.Windows.Forms.LinkLabel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlLow = new System.Windows.Forms.Panel();
            this.dgvLow = new System.Windows.Forms.DataGridView();
            this.colLName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlLowHead = new System.Windows.Forms.Panel();
            this.lnkProducts = new System.Windows.Forms.LinkLabel();
            this.lblLowTitle = new System.Windows.Forms.Label();
            this.tlpMain.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlCardSales.SuspendLayout();
            this.pnlCardOrders.SuspendLayout();
            this.pnlCardItems.SuspendLayout();
            this.pnlCardStock.SuspendLayout();
            this.pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartWeek)).BeginInit();
            this.pnlChartHead.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop)).BeginInit();
            this.pnlTopHead.SuspendLayout();
            this.pnlRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.pnlRecentHead.SuspendLayout();
            this.pnlLow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLow)).BeginInit();
            this.pnlLowHead.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpMain
            //
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpMain.Controls.Add(this.tlpCards, 0, 0);
            this.tlpMain.Controls.Add(this.pnlChart, 0, 1);
            this.tlpMain.Controls.Add(this.pnlTop, 1, 1);
            this.tlpMain.Controls.Add(this.pnlRecent, 0, 2);
            this.tlpMain.Controls.Add(this.pnlLow, 1, 2);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 3;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpMain.Size = new System.Drawing.Size(1128, 734);
            this.tlpMain.TabIndex = 0;
            //
            // tlpCards
            //
            this.tlpCards.ColumnCount = 4;
            this.tlpMain.SetColumnSpan(this.tlpCards, 2);
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.Controls.Add(this.pnlCardSales, 0, 0);
            this.tlpCards.Controls.Add(this.pnlCardOrders, 1, 0);
            this.tlpCards.Controls.Add(this.pnlCardItems, 2, 0);
            this.tlpCards.Controls.Add(this.pnlCardStock, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Location = new System.Drawing.Point(0, 0);
            this.tlpCards.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(1128, 124);
            this.tlpCards.TabIndex = 0;
            //
            // pnlCardSales
            //
            this.pnlCardSales.BackColor = System.Drawing.Color.White;
            this.pnlCardSales.Controls.Add(this.lblSalesNote);
            this.pnlCardSales.Controls.Add(this.lblSalesValue);
            this.pnlCardSales.Controls.Add(this.lblSalesTitle);
            this.pnlCardSales.Controls.Add(this.lblSalesIcon);
            this.pnlCardSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSales.Location = new System.Drawing.Point(0, 0);
            this.pnlCardSales.Margin = new System.Windows.Forms.Padding(0, 0, 14, 16);
            this.pnlCardSales.Name = "pnlCardSales";
            this.pnlCardSales.Size = new System.Drawing.Size(268, 108);
            this.pnlCardSales.TabIndex = 0;
            //
            // lblSalesIcon
            //
            this.lblSalesIcon.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblSalesIcon.Location = new System.Drawing.Point(18, 22);
            this.lblSalesIcon.Name = "lblSalesIcon";
            this.lblSalesIcon.Size = new System.Drawing.Size(46, 46);
            this.lblSalesIcon.TabIndex = 0;
            //
            // lblSalesTitle
            //
            this.lblSalesTitle.AutoSize = true;
            this.lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSalesTitle.Location = new System.Drawing.Point(76, 16);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(92, 20);
            this.lblSalesTitle.TabIndex = 1;
            this.lblSalesTitle.Text = "Today\'s Sales";
            //
            // lblSalesValue
            //
            this.lblSalesValue.AutoSize = true;
            this.lblSalesValue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblSalesValue.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSalesValue.Location = new System.Drawing.Point(72, 34);
            this.lblSalesValue.Name = "lblSalesValue";
            this.lblSalesValue.Size = new System.Drawing.Size(80, 40);
            this.lblSalesValue.TabIndex = 2;
            this.lblSalesValue.Text = "$0.00";
            //
            // lblSalesNote
            //
            this.lblSalesNote.AutoSize = true;
            this.lblSalesNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSalesNote.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSalesNote.Location = new System.Drawing.Point(77, 74);
            this.lblSalesNote.Name = "lblSalesNote";
            this.lblSalesNote.Size = new System.Drawing.Size(120, 20);
            this.lblSalesNote.TabIndex = 3;
            this.lblSalesNote.Text = "from yesterday";
            //
            // pnlCardOrders
            //
            this.pnlCardOrders.BackColor = System.Drawing.Color.White;
            this.pnlCardOrders.Controls.Add(this.lblOrdersNote);
            this.pnlCardOrders.Controls.Add(this.lblOrdersValue);
            this.pnlCardOrders.Controls.Add(this.lblOrdersTitle);
            this.pnlCardOrders.Controls.Add(this.lblOrdersIcon);
            this.pnlCardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardOrders.Location = new System.Drawing.Point(282, 0);
            this.pnlCardOrders.Margin = new System.Windows.Forms.Padding(0, 0, 14, 16);
            this.pnlCardOrders.Name = "pnlCardOrders";
            this.pnlCardOrders.Size = new System.Drawing.Size(268, 108);
            this.pnlCardOrders.TabIndex = 1;
            //
            // lblOrdersIcon
            //
            this.lblOrdersIcon.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblOrdersIcon.Location = new System.Drawing.Point(18, 22);
            this.lblOrdersIcon.Name = "lblOrdersIcon";
            this.lblOrdersIcon.Size = new System.Drawing.Size(46, 46);
            this.lblOrdersIcon.TabIndex = 0;
            //
            // lblOrdersTitle
            //
            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblOrdersTitle.Location = new System.Drawing.Point(76, 16);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(95, 20);
            this.lblOrdersTitle.TabIndex = 1;
            this.lblOrdersTitle.Text = "Orders Today";
            //
            // lblOrdersValue
            //
            this.lblOrdersValue.AutoSize = true;
            this.lblOrdersValue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblOrdersValue.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblOrdersValue.Location = new System.Drawing.Point(72, 34);
            this.lblOrdersValue.Name = "lblOrdersValue";
            this.lblOrdersValue.Size = new System.Drawing.Size(33, 40);
            this.lblOrdersValue.TabIndex = 2;
            this.lblOrdersValue.Text = "0";
            //
            // lblOrdersNote
            //
            this.lblOrdersNote.AutoSize = true;
            this.lblOrdersNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOrdersNote.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblOrdersNote.Location = new System.Drawing.Point(77, 74);
            this.lblOrdersNote.Name = "lblOrdersNote";
            this.lblOrdersNote.Size = new System.Drawing.Size(120, 20);
            this.lblOrdersNote.TabIndex = 3;
            this.lblOrdersNote.Text = "per order";
            //
            // pnlCardItems
            //
            this.pnlCardItems.BackColor = System.Drawing.Color.White;
            this.pnlCardItems.Controls.Add(this.lblItemsNote);
            this.pnlCardItems.Controls.Add(this.lblItemsValue);
            this.pnlCardItems.Controls.Add(this.lblItemsTitle);
            this.pnlCardItems.Controls.Add(this.lblItemsIcon);
            this.pnlCardItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardItems.Location = new System.Drawing.Point(564, 0);
            this.pnlCardItems.Margin = new System.Windows.Forms.Padding(0, 0, 14, 16);
            this.pnlCardItems.Name = "pnlCardItems";
            this.pnlCardItems.Size = new System.Drawing.Size(268, 108);
            this.pnlCardItems.TabIndex = 2;
            //
            // lblItemsIcon
            //
            this.lblItemsIcon.BackColor = System.Drawing.Color.FromArgb(255, 237, 213);
            this.lblItemsIcon.Location = new System.Drawing.Point(18, 22);
            this.lblItemsIcon.Name = "lblItemsIcon";
            this.lblItemsIcon.Size = new System.Drawing.Size(46, 46);
            this.lblItemsIcon.TabIndex = 0;
            //
            // lblItemsTitle
            //
            this.lblItemsTitle.AutoSize = true;
            this.lblItemsTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemsTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblItemsTitle.Location = new System.Drawing.Point(76, 16);
            this.lblItemsTitle.Name = "lblItemsTitle";
            this.lblItemsTitle.Size = new System.Drawing.Size(120, 20);
            this.lblItemsTitle.TabIndex = 1;
            this.lblItemsTitle.Text = "Items Sold Today";
            //
            // lblItemsValue
            //
            this.lblItemsValue.AutoSize = true;
            this.lblItemsValue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblItemsValue.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblItemsValue.Location = new System.Drawing.Point(72, 34);
            this.lblItemsValue.Name = "lblItemsValue";
            this.lblItemsValue.Size = new System.Drawing.Size(33, 40);
            this.lblItemsValue.TabIndex = 2;
            this.lblItemsValue.Text = "0";
            //
            // lblItemsNote
            //
            this.lblItemsNote.AutoSize = true;
            this.lblItemsNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblItemsNote.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblItemsNote.Location = new System.Drawing.Point(77, 74);
            this.lblItemsNote.Name = "lblItemsNote";
            this.lblItemsNote.Size = new System.Drawing.Size(120, 20);
            this.lblItemsNote.TabIndex = 3;
            this.lblItemsNote.Text = "products";
            //
            // pnlCardStock
            //
            this.pnlCardStock.BackColor = System.Drawing.Color.White;
            this.pnlCardStock.Controls.Add(this.lblStockNote);
            this.pnlCardStock.Controls.Add(this.lblStockValue);
            this.pnlCardStock.Controls.Add(this.lblStockTitle);
            this.pnlCardStock.Controls.Add(this.lblStockIcon);
            this.pnlCardStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardStock.Location = new System.Drawing.Point(846, 0);
            this.pnlCardStock.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.pnlCardStock.Name = "pnlCardStock";
            this.pnlCardStock.Size = new System.Drawing.Size(282, 108);
            this.pnlCardStock.TabIndex = 3;
            //
            // lblStockIcon
            //
            this.lblStockIcon.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.lblStockIcon.Location = new System.Drawing.Point(18, 22);
            this.lblStockIcon.Name = "lblStockIcon";
            this.lblStockIcon.Size = new System.Drawing.Size(46, 46);
            this.lblStockIcon.TabIndex = 0;
            //
            // lblStockTitle
            //
            this.lblStockTitle.AutoSize = true;
            this.lblStockTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblStockTitle.Location = new System.Drawing.Point(76, 16);
            this.lblStockTitle.Name = "lblStockTitle";
            this.lblStockTitle.Size = new System.Drawing.Size(115, 20);
            this.lblStockTitle.TabIndex = 1;
            this.lblStockTitle.Text = "Low Stock Items";
            //
            // lblStockValue
            //
            this.lblStockValue.AutoSize = true;
            this.lblStockValue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblStockValue.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblStockValue.Location = new System.Drawing.Point(72, 34);
            this.lblStockValue.Name = "lblStockValue";
            this.lblStockValue.Size = new System.Drawing.Size(33, 40);
            this.lblStockValue.TabIndex = 2;
            this.lblStockValue.Text = "0";
            //
            // lblStockNote
            //
            this.lblStockNote.AutoSize = true;
            this.lblStockNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStockNote.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblStockNote.Location = new System.Drawing.Point(77, 74);
            this.lblStockNote.Name = "lblStockNote";
            this.lblStockNote.Size = new System.Drawing.Size(120, 20);
            this.lblStockNote.TabIndex = 3;
            this.lblStockNote.Text = "expired";
            //
            // pnlChart
            //
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Controls.Add(this.chartWeek);
            this.pnlChart.Controls.Add(this.pnlChartHead);
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Location = new System.Drawing.Point(0, 124);
            this.pnlChart.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this.pnlChart.Size = new System.Drawing.Size(640, 318);
            this.pnlChart.TabIndex = 1;
            //
            // pnlChartHead
            //
            this.pnlChartHead.Controls.Add(this.lblChartSub);
            this.pnlChartHead.Controls.Add(this.lblChartTitle);
            this.pnlChartHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChartHead.Location = new System.Drawing.Point(16, 12);
            this.pnlChartHead.Name = "pnlChartHead";
            this.pnlChartHead.Size = new System.Drawing.Size(608, 52);
            this.pnlChartHead.TabIndex = 0;
            //
            // lblChartTitle
            //
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblChartTitle.Location = new System.Drawing.Point(-2, 0);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(200, 28);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "Sales - Last 7 Days";
            //
            // lblChartSub
            //
            this.lblChartSub.AutoSize = true;
            this.lblChartSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChartSub.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblChartSub.Location = new System.Drawing.Point(0, 27);
            this.lblChartSub.Name = "lblChartSub";
            this.lblChartSub.Size = new System.Drawing.Size(100, 20);
            this.lblChartSub.TabIndex = 1;
            this.lblChartSub.Text = "Total 7 days";
            //
            // chartWeek
            //
            chartArea1.AxisX.IsMarginVisible = true;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            chartArea1.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            chartArea1.AxisX.LineColor = System.Drawing.Color.FromArgb(229, 231, 235);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.MajorTickMark.Enabled = false;
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            chartArea1.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            chartArea1.AxisY.LabelStyle.Format = "$0";
            chartArea1.AxisY.LineColor = System.Drawing.Color.White;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(229, 231, 235);
            chartArea1.AxisY.MajorTickMark.Enabled = false;
            chartArea1.Name = "ChartArea1";
            this.chartWeek.ChartAreas.Add(chartArea1);
            this.chartWeek.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartWeek.Location = new System.Drawing.Point(16, 64);
            this.chartWeek.Name = "chartWeek";
            series1.ChartArea = "ChartArea1";
            series1.Color = System.Drawing.Color.FromArgb(31, 41, 55);
            series1.CustomProperties = "PointWidth=0.5";
            series1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            series1.IsValueShownAsLabel = true;
            series1.LabelForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            series1.LabelFormat = "$0";
            series1.Name = "Sales";
            this.chartWeek.Series.Add(series1);
            this.chartWeek.Size = new System.Drawing.Size(608, 244);
            this.chartWeek.TabIndex = 1;
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.dgvTop);
            this.pnlTop.Controls.Add(this.pnlTopHead);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop.Location = new System.Drawing.Point(654, 124);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlTop.Size = new System.Drawing.Size(474, 318);
            this.pnlTop.TabIndex = 2;
            //
            // pnlTopHead
            //
            this.pnlTopHead.Controls.Add(this.lblTopTitle);
            this.pnlTopHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHead.Location = new System.Drawing.Point(16, 12);
            this.pnlTopHead.Name = "pnlTopHead";
            this.pnlTopHead.Size = new System.Drawing.Size(442, 40);
            this.pnlTopHead.TabIndex = 0;
            //
            // lblTopTitle
            //
            this.lblTopTitle.AutoSize = true;
            this.lblTopTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTopTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTopTitle.Location = new System.Drawing.Point(-2, 0);
            this.lblTopTitle.Name = "lblTopTitle";
            this.lblTopTitle.Size = new System.Drawing.Size(210, 28);
            this.lblTopTitle.TabIndex = 0;
            this.lblTopTitle.Text = "Top Selling Products";
            //
            // dgvTop
            //
            this.dgvTop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTName,
            this.colTQty,
            this.colTAmount});
            this.dgvTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTop.Location = new System.Drawing.Point(16, 52);
            this.dgvTop.Name = "dgvTop";
            this.dgvTop.Size = new System.Drawing.Size(442, 254);
            this.dgvTop.TabIndex = 1;
            //
            // colTName
            //
            this.colTName.FillWeight = 170F;
            this.colTName.HeaderText = "Product";
            this.colTName.Name = "colTName";
            //
            // colTQty
            //
            this.colTQty.FillWeight = 50F;
            this.colTQty.HeaderText = "Sold";
            this.colTQty.Name = "colTQty";
            //
            // colTAmount
            //
            this.colTAmount.FillWeight = 80F;
            this.colTAmount.HeaderText = "Amount";
            this.colTAmount.Name = "colTAmount";
            //
            // pnlRecent
            //
            this.pnlRecent.BackColor = System.Drawing.Color.White;
            this.pnlRecent.Controls.Add(this.dgvRecent);
            this.pnlRecent.Controls.Add(this.pnlRecentHead);
            this.pnlRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecent.Location = new System.Drawing.Point(0, 456);
            this.pnlRecent.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlRecent.Name = "pnlRecent";
            this.pnlRecent.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlRecent.Size = new System.Drawing.Size(640, 278);
            this.pnlRecent.TabIndex = 3;
            //
            // pnlRecentHead
            //
            this.pnlRecentHead.Controls.Add(this.lnkViewAll);
            this.pnlRecentHead.Controls.Add(this.lblRecentTitle);
            this.pnlRecentHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRecentHead.Location = new System.Drawing.Point(16, 12);
            this.pnlRecentHead.Name = "pnlRecentHead";
            this.pnlRecentHead.Size = new System.Drawing.Size(608, 40);
            this.pnlRecentHead.TabIndex = 0;
            //
            // lblRecentTitle
            //
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblRecentTitle.Location = new System.Drawing.Point(-2, 0);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(140, 28);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Text = "Recent Sales";
            //
            // lnkViewAll
            //
            this.lnkViewAll.ActiveLinkColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lnkViewAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkViewAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lnkViewAll.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkViewAll.LinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lnkViewAll.Location = new System.Drawing.Point(508, 4);
            this.lnkViewAll.Name = "lnkViewAll";
            this.lnkViewAll.Size = new System.Drawing.Size(100, 24);
            this.lnkViewAll.TabIndex = 1;
            this.lnkViewAll.TabStop = true;
            this.lnkViewAll.Text = "View all";
            this.lnkViewAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lnkViewAll.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkViewAll_LinkClicked);
            //
            // dgvRecent
            //
            this.dgvRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRId,
            this.colRTime,
            this.colRCustomer,
            this.colRPayment,
            this.colRTotal,
            this.colRStatus});
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.Location = new System.Drawing.Point(16, 52);
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.Size = new System.Drawing.Size(608, 214);
            this.dgvRecent.TabIndex = 1;
            //
            // colRId
            //
            this.colRId.FillWeight = 70F;
            this.colRId.HeaderText = "Receipt";
            this.colRId.Name = "colRId";
            //
            // colRTime
            //
            this.colRTime.FillWeight = 110F;
            this.colRTime.HeaderText = "Time";
            this.colRTime.Name = "colRTime";
            //
            // colRCustomer
            //
            this.colRCustomer.FillWeight = 100F;
            this.colRCustomer.HeaderText = "Customer";
            this.colRCustomer.Name = "colRCustomer";
            //
            // colRPayment
            //
            this.colRPayment.FillWeight = 80F;
            this.colRPayment.HeaderText = "Payment";
            this.colRPayment.Name = "colRPayment";
            //
            // colRTotal
            //
            this.colRTotal.FillWeight = 70F;
            this.colRTotal.HeaderText = "Total";
            this.colRTotal.Name = "colRTotal";
            //
            // colRStatus
            //
            this.colRStatus.FillWeight = 60F;
            this.colRStatus.HeaderText = "Status";
            this.colRStatus.Name = "colRStatus";
            //
            // pnlLow
            //
            this.pnlLow.BackColor = System.Drawing.Color.White;
            this.pnlLow.Controls.Add(this.dgvLow);
            this.pnlLow.Controls.Add(this.pnlLowHead);
            this.pnlLow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLow.Location = new System.Drawing.Point(654, 456);
            this.pnlLow.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLow.Name = "pnlLow";
            this.pnlLow.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlLow.Size = new System.Drawing.Size(474, 278);
            this.pnlLow.TabIndex = 4;
            //
            // pnlLowHead
            //
            this.pnlLowHead.Controls.Add(this.lnkProducts);
            this.pnlLowHead.Controls.Add(this.lblLowTitle);
            this.pnlLowHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLowHead.Location = new System.Drawing.Point(16, 12);
            this.pnlLowHead.Name = "pnlLowHead";
            this.pnlLowHead.Size = new System.Drawing.Size(442, 40);
            this.pnlLowHead.TabIndex = 0;
            //
            // lblLowTitle
            //
            this.lblLowTitle.AutoSize = true;
            this.lblLowTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblLowTitle.Location = new System.Drawing.Point(-2, 0);
            this.lblLowTitle.Name = "lblLowTitle";
            this.lblLowTitle.Size = new System.Drawing.Size(120, 28);
            this.lblLowTitle.TabIndex = 0;
            this.lblLowTitle.Text = "Stock Alert";
            //
            // lnkProducts
            //
            this.lnkProducts.ActiveLinkColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lnkProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lnkProducts.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkProducts.LinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lnkProducts.Location = new System.Drawing.Point(312, 4);
            this.lnkProducts.Name = "lnkProducts";
            this.lnkProducts.Size = new System.Drawing.Size(130, 24);
            this.lnkProducts.TabIndex = 1;
            this.lnkProducts.TabStop = true;
            this.lnkProducts.Text = "Go to Products";
            this.lnkProducts.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lnkProducts.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkProducts_LinkClicked);
            //
            // dgvLow
            //
            this.dgvLow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLow.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLName,
            this.colLStock,
            this.colLStatus});
            this.dgvLow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLow.Location = new System.Drawing.Point(16, 52);
            this.dgvLow.Name = "dgvLow";
            this.dgvLow.Size = new System.Drawing.Size(442, 214);
            this.dgvLow.TabIndex = 1;
            //
            // colLName
            //
            this.colLName.FillWeight = 160F;
            this.colLName.HeaderText = "Product";
            this.colLName.Name = "colLName";
            //
            // colLStock
            //
            this.colLStock.FillWeight = 50F;
            this.colLStock.HeaderText = "Stock";
            this.colLStock.Name = "colLStock";
            //
            // colLStatus
            //
            this.colLStatus.FillWeight = 90F;
            this.colLStatus.HeaderText = "Status";
            this.colLStatus.Name = "colLStatus";
            //
            // DashboardPage
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DashboardPage";
            this.Size = new System.Drawing.Size(1128, 734);
            this.Load += new System.EventHandler(this.DashboardPage_Load);
            this.tlpMain.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.pnlCardSales.ResumeLayout(false);
            this.pnlCardSales.PerformLayout();
            this.pnlCardOrders.ResumeLayout(false);
            this.pnlCardOrders.PerformLayout();
            this.pnlCardItems.ResumeLayout(false);
            this.pnlCardItems.PerformLayout();
            this.pnlCardStock.ResumeLayout(false);
            this.pnlCardStock.PerformLayout();
            this.pnlChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartWeek)).EndInit();
            this.pnlChartHead.ResumeLayout(false);
            this.pnlChartHead.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop)).EndInit();
            this.pnlTopHead.ResumeLayout(false);
            this.pnlTopHead.PerformLayout();
            this.pnlRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.pnlRecentHead.ResumeLayout(false);
            this.pnlRecentHead.PerformLayout();
            this.pnlLow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLow)).EndInit();
            this.pnlLowHead.ResumeLayout(false);
            this.pnlLowHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCardSales;
        private System.Windows.Forms.Label lblSalesIcon;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.Label lblSalesValue;
        private System.Windows.Forms.Label lblSalesNote;
        private System.Windows.Forms.Panel pnlCardOrders;
        private System.Windows.Forms.Label lblOrdersIcon;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblOrdersValue;
        private System.Windows.Forms.Label lblOrdersNote;
        private System.Windows.Forms.Panel pnlCardItems;
        private System.Windows.Forms.Label lblItemsIcon;
        private System.Windows.Forms.Label lblItemsTitle;
        private System.Windows.Forms.Label lblItemsValue;
        private System.Windows.Forms.Label lblItemsNote;
        private System.Windows.Forms.Panel pnlCardStock;
        private System.Windows.Forms.Label lblStockIcon;
        private System.Windows.Forms.Label lblStockTitle;
        private System.Windows.Forms.Label lblStockValue;
        private System.Windows.Forms.Label lblStockNote;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Panel pnlChartHead;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartSub;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartWeek;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlTopHead;
        private System.Windows.Forms.Label lblTopTitle;
        private System.Windows.Forms.DataGridView dgvTop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTAmount;
        private System.Windows.Forms.Panel pnlRecent;
        private System.Windows.Forms.Panel pnlRecentHead;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.LinkLabel lnkViewAll;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRStatus;
        private System.Windows.Forms.Panel pnlLow;
        private System.Windows.Forms.Panel pnlLowHead;
        private System.Windows.Forms.Label lblLowTitle;
        private System.Windows.Forms.LinkLabel lnkProducts;
        private System.Windows.Forms.DataGridView dgvLow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLStatus;
    }
}
