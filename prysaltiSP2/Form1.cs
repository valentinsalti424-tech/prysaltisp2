using System;
using System.Globalization;
using System.Windows.Forms;

namespace prysaltiSP2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            const double pricePerKm = 5.0;
            const double discountRate = 0.5; // 50%

            // Validar y leer distancia (ida)
            string input = txtDistance.Text.Trim();
            if (!double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double oneWayKm))
            {
                MessageBox.Show("Ingrese una distancia válida en kilómetros.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDistance.Focus();
                return;
            }

            if (oneWayKm < 0)
            {
                MessageBox.Show("La distancia no puede ser negativa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDistance.Focus();
                return;
            }

            int days = (int)dias.Value;

            double totalKm = oneWayKm * 2.0; // ida y vuelta
            double subtotal = totalKm * pricePerKm;

            bool hasDiscount = (oneWayKm >= 100.0 && days >= 7);
            double finalPrice = hasDiscount ? subtotal * (1.0 - discountRate) : subtotal;

            string discountText = hasDiscount ? "Se aplica descuento del 50%." : "No aplica descuento.";

            string message = string.Format(CultureInfo.CurrentCulture,
                "Distancia ida y vuelta: {0:0.##} km\nDías de estancia: {1}\nPrecio por km: {2:C}\nSubtotal: {3:C}\n{4}\nPrecio final: {5:C}",
                totalKm, days, pricePerKm, subtotal, discountText, finalPrice);

            MessageBox.Show(message, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
