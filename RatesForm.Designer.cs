namespace CurrencyConverter
{
    partial class RatesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle styleAlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbRateDate = new System.Windows.Forms.ComboBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)this.dgvRates).BeginInit();
            this.lblCurrencyCount = new System.Windows.Forms.Label();
            this.lblDataDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.Location = new System.Drawing.Point(28, 16);
            this.lblTitle.Size = new System.Drawing.Size(784, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "أسعار العملات اليومية";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDate.Location = new System.Drawing.Point(710, 91);
            this.lblDate.Size = new System.Drawing.Size(102, 30);
            this.lblDate.TabIndex = 1;
            this.lblDate.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblDate.Name = "lblDate";
            this.lblDate.Text = "التاريخ";
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmbRateDate.Location = new System.Drawing.Point(472, 91);
            this.cmbRateDate.Size = new System.Drawing.Size(222, 32);
            this.cmbRateDate.TabIndex = 2;
            this.cmbRateDate.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.cmbRateDate.Name = "cmbRateDate";
            this.cmbRateDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRateDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.cmbRateDate.FormattingEnabled = true;
            this.cmbRateDate.FormatString = "dd-MM-yyyy";
            this.btnImport.Location = new System.Drawing.Point(28, 84);
            this.btnImport.Size = new System.Drawing.Size(212, 44);
            this.btnImport.TabIndex = 3;
            this.btnImport.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.btnImport.Name = "btnImport";
            this.btnImport.Text = "استيراد ملفات JSON";
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(12, 103, 156);
            this.btnImport.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.FlatAppearance.BorderSize = 0;
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImport.UseVisualStyleBackColor = false;
            this.colCode.Name = "colCode";
            this.colCode.HeaderText = "الرمز";
            this.colCode.ReadOnly = true;
            this.colCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCurrency.Name = "colCurrency";
            this.colCurrency.HeaderText = "العملة";
            this.colCurrency.ReadOnly = true;
            this.colCurrency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRate.Name = "colRate";
            this.colRate.HeaderText = "لكل دولار";
            this.colRate.ReadOnly = true;
            this.colRate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            styleColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(22, 49, 78);
            styleColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            styleColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            styleColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(224, 242, 242);
            styleColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(0, 119, 112);
            styleDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            styleDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            styleDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            styleDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(224, 242, 242);
            styleDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(0, 119, 112);
            styleAlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(242, 246, 250);
            styleAlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            styleAlternatingRowsDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            styleAlternatingRowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(224, 242, 242);
            styleAlternatingRowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(0, 119, 112);
            this.dgvRates.Location = new System.Drawing.Point(28, 152);
            this.dgvRates.Size = new System.Drawing.Size(784, 376);
            this.dgvRates.TabIndex = 4;
            this.dgvRates.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ColumnHeadersDefaultCellStyle = styleColumnHeadersDefaultCellStyle;
            this.dgvRates.DefaultCellStyle = styleDefaultCellStyle;
            this.dgvRates.AlternatingRowsDefaultCellStyle = styleAlternatingRowsDefaultCellStyle;
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.ReadOnly = true;
            this.dgvRates.MultiSelect = false;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.EnableHeadersVisualStyles = false;
            this.dgvRates.ColumnHeadersHeight = 42;
            this.dgvRates.RowTemplate.Height = 34;
            this.dgvRates.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvRates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRates.GridColor = System.Drawing.Color.FromArgb(242, 246, 250);
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCode, this.colCurrency, this.colRate });
            this.colRate.DefaultCellStyle.Format = "F4";
            this.lblCurrencyCount.Location = new System.Drawing.Point(512, 542);
            this.lblCurrencyCount.Size = new System.Drawing.Size(300, 34);
            this.lblCurrencyCount.TabIndex = 5;
            this.lblCurrencyCount.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.lblCurrencyCount.Name = "lblCurrencyCount";
            this.lblCurrencyCount.Text = "عدد العملات   —";
            this.lblCurrencyCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCurrencyCount.ForeColor = System.Drawing.Color.FromArgb(0, 119, 112);
            this.lblCurrencyCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDataDate.Location = new System.Drawing.Point(28, 542);
            this.lblDataDate.Size = new System.Drawing.Size(300, 34);
            this.lblDataDate.TabIndex = 6;
            this.lblDataDate.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.lblDataDate.Name = "lblDataDate";
            this.lblDataDate.Text = "تاريخ البيانات   —";
            this.lblDataDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblDataDate.ForeColor = System.Drawing.Color.FromArgb(75, 98, 121);
            this.lblDataDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(242, 246, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ClientSize = new System.Drawing.Size(840, 600);
            this.Name = "RatesForm";
            this.Text = "أسعار العملات اليومية";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbRateDate);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.lblCurrencyCount);
            this.Controls.Add(this.lblDataDate);
            ((System.ComponentModel.ISupportInitialize)this.dgvRates).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbRateDate;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.Label lblCurrencyCount;
        private System.Windows.Forms.Label lblDataDate;
    }
}
