using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MartPOS
{
    // Dashboard: today numbers, chart and lists
    public partial class DashboardPage : UserControl
    {
        private Shop shop;
        private MainForm main;

        // Constructor with parameters: the Shop data and the MainForm (to open other pages)
        public DashboardPage(Shop s, MainForm mainForm)
        {
            InitializeComponent();
            shop = s;
            main = mainForm;
            Theme.StyleGrid(dgvTop);
            Theme.StyleGrid(dgvRecent);
            Theme.StyleGrid(dgvLow);
        }

        private void DashboardPage_Load(object sender, EventArgs e)
        {
            Panel[] cards = { pnlCardSales, pnlCardOrders, pnlCardItems, pnlCardStock, pnlChart, pnlTop, pnlRecent, pnlLow };
            foreach (Panel p in cards)
            {
                Theme.MakeCard(p);
            }
            Label[] icons = { lblSalesIcon, lblOrdersIcon, lblItemsIcon, lblStockIcon };
            foreach (Label l in icons)
            {
                Theme.MakeRound(l);
            }
            lblSalesIcon.Image = Theme.Icon(Theme.IconTrend, Theme.Green, 24);
            lblOrdersIcon.Image = Theme.Icon(Theme.IconReceipt, Theme.Blue, 24);
            lblItemsIcon.Image = Theme.Icon(Theme.IconBox, Theme.Orange, 24);
            lblStockIcon.Image = Theme.Icon(Theme.IconWarning, Theme.Red, 24);

            ShowCards();
            ShowChart();
            ShowTopProducts();
            ShowRecentSales();
            ShowLowStock();
        }

        private void ShowCards()
        {
            DateTime today = DateTime.Today;
            double sales = shop.TotalSalesOnDate(today);
            double yesterday = shop.TotalSalesOnDate(today.AddDays(-1));
            int orders = shop.CountOrdersOnDate(today);

            lblSalesValue.Text = Theme.Money(sales);
            if (yesterday > 0)
            {
                double percent = (sales - yesterday) / yesterday * 100;
                if (percent >= 0)
                {
                    lblSalesNote.Text = "+" + percent.ToString("0") + "% from yesterday";
                    lblSalesNote.ForeColor = Theme.Green;
                }
                else
                {
                    lblSalesNote.Text = percent.ToString("0") + "% from yesterday";
                    lblSalesNote.ForeColor = Theme.Red;
                }
            }
            else
            {
                lblSalesNote.Text = "No sales yesterday";
            }

            lblOrdersValue.Text = orders.ToString();
            if (orders > 0)
            {
                lblOrdersNote.Text = "Average " + Theme.Money(sales / orders) + " per order";
            }
            else
            {
                lblOrdersNote.Text = "No order yet today";
            }

            lblItemsValue.Text = shop.CountItemsOnDate(today).ToString();
            lblItemsNote.Text = shop.Products.Count + " products in the shop";

            lblStockValue.Text = shop.GetLowStock().Count.ToString();
            lblStockNote.Text = shop.GetExpired().Count + " expired product(s)";
        }

        // Column chart: sales of the last 7 days
        private void ShowChart()
        {
            Series s = chartWeek.Series[0];
            s.Points.Clear();
            double max = 0;
            for (int i = 6; i >= 0; i--)
            {
                DateTime day = DateTime.Today.AddDays(-i);
                double amount = Math.Round(shop.TotalSalesOnDate(day), 2);
                string name = day.ToString("ddd");
                if (i == 0)
                {
                    name = "Today";
                }
                int index = s.Points.AddXY(name, amount);
                if (i == 0)
                {
                    s.Points[index].Color = Theme.Green; // today is green
                }
                if (amount > max)
                {
                    max = amount;
                }
            }
            // Make the chart a bit taller, so the $ text fits above the biggest bar
            chartWeek.ChartAreas[0].AxisY.Maximum = Math.Ceiling(max * 1.25 / 10) * 10 + 10;
            double week = 0;
            for (int i = 0; i < 7; i++)
            {
                week = week + shop.TotalSalesOnDate(DateTime.Today.AddDays(-i));
            }
            lblChartSub.Text = "Total 7 days: " + Theme.Money(week);
        }

        private void ShowTopProducts()
        {
            dgvTop.Rows.Clear();
            int rank = 1;
            foreach (TopProduct t in shop.GetTopProducts(6))
            {
                dgvTop.Rows.Add(rank + ". " + t.Name, t.Qty, Theme.Money(t.Amount));
                rank++;
            }
            dgvTop.ClearSelection();
        }

        private void ShowRecentSales()
        {
            dgvRecent.Rows.Clear();
            foreach (Sale s in shop.GetRecentSales(6))
            {
                int index = dgvRecent.Rows.Add(s.SaleId, s.Date.ToString("dd MMM, hh:mm tt"), s.GetCustomerName(), s.PaymentMethod, Theme.Money(s.Total), s.GetStatus());
                Theme.StatusCell(dgvRecent.Rows[index].Cells[colRStatus.Index], s.GetStatus());
            }
            dgvRecent.ClearSelection();
        }

        // Low stock and expired products
        private void ShowLowStock()
        {
            dgvLow.Rows.Clear();
            foreach (Product p in shop.GetExpired())
            {
                int index = dgvLow.Rows.Add(p.Name, p.Stock, p.GetStatus());
                Theme.StatusCell(dgvLow.Rows[index].Cells[colLStatus.Index], p.GetStatus());
            }
            foreach (Product p in shop.GetLowStock())
            {
                int index = dgvLow.Rows.Add(p.Name, p.Stock, p.GetStatus());
                Theme.StatusCell(dgvLow.Rows[index].Cells[colLStatus.Index], p.GetStatus());
            }
            dgvLow.ClearSelection();
        }

        private void lnkViewAll_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            main.ShowSales();
        }

        private void lnkProducts_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            main.ShowProducts();
        }
    }
}
