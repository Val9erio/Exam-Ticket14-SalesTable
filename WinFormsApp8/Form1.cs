using System;
using System.Globalization;
using System.Windows.Forms;

namespace WinFormsApp8
{
    public partial class Form1 : Form
    {
        private readonly DataGridView _dgvSales = new();
        private readonly Label _lblProduct = new();
        private readonly Label _lblPrice = new();

        public Form1()
        {
            SetupControls();
            LoadSalesData();
            UpdateSelectionLabels();
        }

        private void SetupControls()
        {
            Text = "Таблиця продажів";
            Width = 600;
            Height = 400;

            _dgvSales.Location = new System.Drawing.Point(16, 16);
            _dgvSales.Size = new System.Drawing.Size(550, 240);
            _dgvSales.ReadOnly = true;
            _dgvSales.AllowUserToAddRows = false;
            _dgvSales.AllowUserToDeleteRows = false;
            _dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvSales.MultiSelect = false;
            _dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            _dgvSales.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdColumn",
                HeaderText = "ID",
                FillWeight = 20
            });
            _dgvSales.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductColumn",
                HeaderText = "Товар",
                FillWeight = 50
            });
            _dgvSales.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PriceColumn",
                HeaderText = "Ціна",
                FillWeight = 30
            });

            _dgvSales.SelectionChanged += DgvSales_SelectionChanged;

            _lblProduct.Location = new System.Drawing.Point(16, 275);
            _lblProduct.Size = new System.Drawing.Size(550, 28);
            _lblProduct.Text = "Не вибрано";

            _lblPrice.Location = new System.Drawing.Point(16, 310);
            _lblPrice.Size = new System.Drawing.Size(550, 28);
            _lblPrice.Text = "Не вибрано";

            Controls.Add(_dgvSales);
            Controls.Add(_lblProduct);
            Controls.Add(_lblPrice);
        }

        private void LoadSalesData()
        {
            var sales = new (int Id, string Product, decimal Amount)[]
            {
                (1, "Кава", 80m),
                (2, "Чай", 60m),
                (3, "Сік", 45m)
            };

            _dgvSales.Rows.Clear();
            foreach (var item in sales)
            {
                _dgvSales.Rows.Add(item.Id, item.Product, item.Amount);
            }

            _dgvSales.ClearSelection();
            _dgvSales.CurrentCell = null;
        }

        private void DgvSales_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateSelectionLabels();
        }

        private void UpdateSelectionLabels()
        {
            if (_dgvSales.SelectedRows.Count == 0 && _dgvSales.CurrentRow == null)
            {
                _lblProduct.Text = "Не вибрано";
                _lblPrice.Text = "Не вибрано";
                return;
            }

            DataGridViewRow? row = _dgvSales.SelectedRows.Count > 0
                ? _dgvSales.SelectedRows[0]
                : _dgvSales.CurrentRow;

            if (row == null || row.IsNewRow)
            {
                _lblProduct.Text = "Не вибрано";
                _lblPrice.Text = "Не вибрано";
                return;
            }

            string product = row.Cells["ProductColumn"].Value?.ToString() ?? "Не вибрано";
            string priceText = row.Cells["PriceColumn"].Value is decimal price
                ? price.ToString("0.##", CultureInfo.CurrentCulture)
                : row.Cells["PriceColumn"].Value?.ToString() ?? "Не вибрано";

            _lblProduct.Text = $"Товар: {product}";
            _lblPrice.Text = $"Ціна: {priceText}";
        }
    }
}