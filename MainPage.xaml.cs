using System.Globalization;
namespace HesapMakinesi
{
    public partial class MainPage : ContentPage
    {
        private string currentInput = "0";
        
        /// Kullanıcının seçtiği matematiksel operatörü (+, −, ×, ÷) tutar.
        
        private string mathOperator = string.Empty;
        private double? firstNumber = null;

        public MainPage()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void UpdateDisplay() => ResultLabel.Text = currentInput;

        private void OnNumberClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            var digit = button.Text;

            if (currentInput == "0" && digit != ".") currentInput = digit;
            else if (digit == "." && currentInput.Contains(".")) return;
            else currentInput += digit;

            UpdateDisplay();
        }
        /// Operatör (+, −, ×, ÷) butonlarına tıklandığında tetiklenir.
        private void OnOperatorClicked(object sender, EventArgs e)
        {
            if (firstNumber.HasValue) Calculate();

            var button = sender as Button;
            if (button == null) return;

            
            firstNumber = double.Parse(currentInput, CultureInfo.InvariantCulture);
            mathOperator = button.Text;
            currentInput = "0";
        }

        private void OnEqualsClicked(object sender, EventArgs e)
        {
            Calculate();
            mathOperator = string.Empty;
            firstNumber = null;
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            currentInput = "0";
            firstNumber = null;
            mathOperator = string.Empty;
            UpdateDisplay();
        }

        private void OnBackspaceClicked(object sender, EventArgs e)
        {
            currentInput = currentInput.Length > 1 ? currentInput.Substring(0, currentInput.Length - 1) : "0";
            UpdateDisplay();
        }

        private void Calculate()
        {
            if (!firstNumber.HasValue || string.IsNullOrEmpty(mathOperator)) return;

            
            double secondNumber = double.Parse(currentInput, CultureInfo.InvariantCulture);
            double result = 0;

            switch (mathOperator)
            {
                case "+": result = firstNumber.Value + secondNumber; break;
                case "−": result = firstNumber.Value - secondNumber; break;
                case "×": result = firstNumber.Value * secondNumber; break;
                case "÷":
                    // Sıfıra bölme hatasını engelle.
                    if (secondNumber == 0)
                    {
                        DisplayAlert("Hata", "Sıfıra bölme hatası!", "Tamam");
                        OnClearClicked(this, null); // Hata durumunda hesap makinesini sıfırla.
                        return;
                    }
                    result = firstNumber.Value / secondNumber;
                    break;
            }
            currentInput = result.ToString(CultureInfo.InvariantCulture);
            UpdateDisplay();
        }
    }
}