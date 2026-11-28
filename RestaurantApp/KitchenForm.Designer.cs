namespace RestaurantApp
{
    partial class KitchenForm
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
            this.dgvKitchen = new System.Windows.Forms.DataGridView();
            this.btnRefreshKitchen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchen)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvKitchen
            // 
            this.dgvKitchen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKitchen.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvKitchen.Location = new System.Drawing.Point(0, 0);
            this.dgvKitchen.Name = "dgvKitchen";
            this.dgvKitchen.RowHeadersWidth = 51;
            this.dgvKitchen.RowTemplate.Height = 24;
            this.dgvKitchen.Size = new System.Drawing.Size(800, 150);
            this.dgvKitchen.TabIndex = 1;
            // 
            // btnRefreshKitchen
            // 
            this.btnRefreshKitchen.Location = new System.Drawing.Point(25, 180);
            this.btnRefreshKitchen.Name = "btnRefreshKitchen";
            this.btnRefreshKitchen.Size = new System.Drawing.Size(89, 23);
            this.btnRefreshKitchen.TabIndex = 0;
            this.btnRefreshKitchen.Text = "Обновить";
            this.btnRefreshKitchen.UseVisualStyleBackColor = true;
            this.btnRefreshKitchen.Click += new System.EventHandler(this.btnRefreshKitchen_Click);
            // 
            // KitchenForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRefreshKitchen);
            this.Controls.Add(this.dgvKitchen);
            this.Name = "KitchenForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кухня (KDS)";
            this.Load += new System.EventHandler(this.KitchenForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvKitchen;
        private System.Windows.Forms.Button btnRefreshKitchen;
    }
}