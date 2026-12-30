namespace CurrencyConverter
{
    partial class FavoritesForm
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
            this.btnUsePair = new System.Windows.Forms.Button();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.colFromCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colToCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)this.dgvFavorites).BeginInit();
            this.lblHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.Location = new System.Drawing.Point(28, 16);
            this.lblTitle.Size = new System.Drawing.Size(784, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "التحويلات المفضلة";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 49, 78);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsePair.Location = new System.Drawing.Point(610, 84);
            this.btnUsePair.Size = new System.Drawing.Size(202, 44);
            this.btnUsePair.TabIndex = 1;
            this.btnUsePair.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.BackColor = System.Drawing.Color.FromArgb(12, 103, 156);
            this.btnUsePair.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnUsePair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsePair.FlatAppearance.BorderSize = 0;
            this.btnUsePair.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnUsePair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsePair.UseVisualStyleBackColor = false;
            this.btnDeleteSelected.Location = new System.Drawing.Point(408, 84);
            this.btnDeleteSelected.Size = new System.Drawing.Size(186, 44);
            this.btnDeleteSelected.TabIndex = 2;
            this.btnDeleteSelected.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Text = "حذف المحدد";
            this.btnDeleteSelected.BackColor = System.Drawing.Color.FromArgb(255, 232, 232);
            this.btnDeleteSelected.ForeColor = System.Drawing.Color.FromArgb(154, 44, 56);
            this.btnDeleteSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSelected.FlatAppearance.BorderSize = 0;
            this.btnDeleteSelected.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSelected.UseVisualStyleBackColor = false;
            this.colFromCurrency.Name = "colFromCurrency";
            this.colFromCurrency.HeaderText = "من عملة";
            this.colFromCurrency.ReadOnly = true;
            this.colFromCurrency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colToCurrency.Name = "colToCurrency";
            this.colToCurrency.HeaderText = "إلى عملة";
            this.colToCurrency.ReadOnly = true;
            this.colToCurrency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.dgvFavorites.Location = new System.Drawing.Point(28, 152);
            this.dgvFavorites.Size = new System.Drawing.Size(784, 376);
            this.dgvFavorites.TabIndex = 3;
            this.dgvFavorites.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ColumnHeadersDefaultCellStyle = styleColumnHeadersDefaultCellStyle;
            this.dgvFavorites.DefaultCellStyle = styleDefaultCellStyle;
            this.dgvFavorites.AlternatingRowsDefaultCellStyle = styleAlternatingRowsDefaultCellStyle;
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AllowUserToResizeRows = false;
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.EnableHeadersVisualStyles = false;
            this.dgvFavorites.ColumnHeadersHeight = 42;
            this.dgvFavorites.RowTemplate.Height = 34;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvFavorites.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFavorites.GridColor = System.Drawing.Color.FromArgb(242, 246, 250);
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFromCurrency, this.colToCurrency });
            this.lblHint.Location = new System.Drawing.Point(28, 542);
            this.lblHint.Size = new System.Drawing.Size(784, 34);
            this.lblHint.TabIndex = 4;
            this.lblHint.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "انقر مرتين على صف لاستخدام الزوج في شاشة التحويل.";
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(75, 98, 121);
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(242, 246, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ClientSize = new System.Drawing.Size(840, 600);
            this.Name = "FavoritesForm";
            this.Text = "التحويلات المفضلة";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnUsePair);
            this.Controls.Add(this.btnDeleteSelected);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblHint);
            ((System.ComponentModel.ISupportInitialize)this.dgvFavorites).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnUsePair;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFromCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colToCurrency;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.Label lblHint;
    }
}
