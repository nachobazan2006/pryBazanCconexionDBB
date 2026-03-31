namespace pryBazanCconexionDBB
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblEstadoConexion = new System.Windows.Forms.Label();
            this.dgvBD = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBD)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEstadoConexion
            // 
            this.lblEstadoConexion.AutoSize = true;
            this.lblEstadoConexion.ForeColor = System.Drawing.SystemColors.Window;
            this.lblEstadoConexion.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoConexion.Location = new System.Drawing.Point(246, 20);
            this.lblEstadoConexion.Name = "lblEstadoConexion";
            this.lblEstadoConexion.Size = new System.Drawing.Size(19, 19);
            this.lblEstadoConexion.TabIndex = 0;
            this.lblEstadoConexion.Text = "..";
            // 
            // dgvBD
            // 
            this.dgvBD.AllowUserToAddRows = false;
            this.dgvBD.AllowUserToDeleteRows = false;
            this.dgvBD.AllowUserToOrderColumns = true;
            this.dgvBD.AllowUserToResizeColumns = false;
            this.dgvBD.AllowUserToResizeRows = false;
            this.dgvBD.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvBD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBD.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgvBD.DefaultCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            this.dgvBD.DefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvBD.Location = new System.Drawing.Point(38, 119);
            this.dgvBD.Name = "dgvBD";
            this.dgvBD.RowHeadersDefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgvBD.RowsDefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgvBD.Size = new System.Drawing.Size(698, 214);
            this.dgvBD.TabIndex = 1;
            this.dgvBD.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvBD);
            this.Controls.Add(this.lblEstadoConexion);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "frmPrincipal";
            this.Text = "Principal";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEstadoConexion;
        private System.Windows.Forms.DataGridView dgvBD;
    }
}

