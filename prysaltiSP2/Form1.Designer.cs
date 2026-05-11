namespace prysaltiSP2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown dias;
        private System.Windows.Forms.Button btnCalculate;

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
            this.lblDistance = new System.Windows.Forms.Label();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.dias = new System.Windows.Forms.NumericUpDown();
            this.btnCalculate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dias)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDistance
            // 
            this.lblDistance.AutoSize = true;
            this.lblDistance.Location = new System.Drawing.Point(12, 49);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(142, 13);
            this.lblDistance.TabIndex = 0;
            this.lblDistance.Text = "Distancia a la localidad (km):";
            // 
            // txtDistance
            // 
            this.txtDistance.Location = new System.Drawing.Point(177, 49);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Size = new System.Drawing.Size(100, 20);
            this.txtDistance.TabIndex = 1;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Location = new System.Drawing.Point(12, 102);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(121, 13);
            this.lblDays.TabIndex = 2;
            this.lblDays.Text = "Días de estancia (1-30):";
            // 
            // dias
            // 
            this.dias.Location = new System.Drawing.Point(177, 102);
            this.dias.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.dias.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.dias.Name = "dias";
            this.dias.Size = new System.Drawing.Size(100, 20);
            this.dias.TabIndex = 3;
            this.dias.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(15, 154);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(262, 30);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "Calcular precio de boleto ida y vuelta";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(338, 301);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.dias);
            this.Controls.Add(this.lblDays);
            this.Controls.Add(this.txtDistance);
            this.Controls.Add(this.lblDistance);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Calculadora de boletos - Ferro";
            ((System.ComponentModel.ISupportInitialize)(this.dias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

