using System;
using System.Drawing;
using System.Windows.Forms;

namespace inteligancia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Rellenar los ComboBox con las unidades de temperatura
            cmbFrom.Items.Add("Celsius");
            cmbFrom.Items.Add("Fahrenheit");
            cmbFrom.Items.Add("Kelvin");
            cmbTo.Items.Add("Celsius");
            cmbTo.Items.Add("Fahrenheit");
            cmbTo.Items.Add("Kelvin");

            // Seleccionar valores predeterminados
            cmbFrom.SelectedIndex = 0;
            cmbTo.SelectedIndex = 1;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            // Validar que se haya ingresado un valor numérico
            if (!double.TryParse(txtFrom.Text, out double inputValue))
            {
                MessageBox.Show("Por favor, ingrese un número válido.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Obtener las unidades seleccionadas
            string fromUnit = cmbFrom.SelectedItem.ToString();
            string toUnit = cmbTo.SelectedItem.ToString();
            double convertedValue = 0;

            // Lógica de conversión
            switch (fromUnit)
            {
                case "Celsius":
                    if (toUnit == "Fahrenheit")
                        convertedValue = (inputValue * 9 / 5) + 32;
                    else if (toUnit == "Kelvin")
                        convertedValue = inputValue + 273.15;
                    else
                        convertedValue = inputValue; // Misma unidad
                    break;
                case "Fahrenheit":
                    if (toUnit == "Celsius")
                        convertedValue = (inputValue - 32) * 5 / 9;
                    else if (toUnit == "Kelvin")
                        convertedValue = (inputValue - 32) * 5 / 9 + 273.15;
                    else
                        convertedValue = inputValue;
                    break;
                case "Kelvin":
                    if (toUnit == "Celsius")
                        convertedValue = inputValue - 273.15;
                    else if (toUnit == "Fahrenheit")
                        convertedValue = (inputValue - 273.15) * 9 / 5 + 32;
                    else
                        convertedValue = inputValue;
                    break;
            }

            // Mostrar el resultado con dos decimales
            txtTo.Text = convertedValue.ToString("F2");
        }

        private void btnConvert_MouseEnter(object sender, EventArgs e)
        {
            btnConvert.BackColor = ColorTranslator.FromHtml("#E74C3C"); // Un rojo-naranja un poco más oscuro
        }

        private void btnConvert_MouseLeave(object sender, EventArgs e)
        {
            btnConvert.BackColor = ColorTranslator.FromHtml("#FF5733"); // Regresar al naranja vibrante original
        }
    }
}