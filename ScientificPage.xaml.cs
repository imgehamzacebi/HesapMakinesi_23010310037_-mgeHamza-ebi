using System.Globalization;
namespace HesapMakinesi
{
    public partial class ScientificPage : ContentPage
    {
        /// Ekranda gösterilen mevcut sayısal değeri veya işlem sonucunu tutar.
        private string currentInput = "0";

        /// Seçilen ikili operatörü (+, −, ×, ÷) saklar.
        private string mathOperator = string.Empty;

        /// İkili işlemlerdeki ilk sayıyı tutar (örn: 5 + 3 işlemindeki '5').
        private double? firstNumber = null;

        public ScientificPage()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void OnScientificFunctionClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            string function = button.Text;

            if (function == "π")
            {
                
                currentInput = Math.PI.ToString(CultureInfo.InvariantCulture);
                UpdateDisplay();
                return;
            }

            // Diğer fonksiyonlar için mevcut girdiyi sayıya dönüştürmeye çalış.
            // Başarısız olursa (örn: geçersiz bir format varsa) metottan çık.
            if (!double.TryParse(currentInput, NumberStyles.Any, CultureInfo.InvariantCulture, out double number)) return;

            double result = 0;
            // Tıklanan butonun metnine göre ilgili matematiksel işlemi uygula.
            switch (function)
            {
                case "√":
                    if (number < 0) { DisplayAlert("Hata", "Negatif sayının kökü alınamaz.", "Tamam"); return; }
                    result = Math.Sqrt(number);
                    break;
                case "x²":
                    result = Math.Pow(number, 2);
                    break;
                case "sin":
                    result = Math.Sin(Math.PI / 180 * number);
                    break;
                case "cos":
                    result = Math.Cos(Math.PI / 180 * number);
                    break;
                case "tan":
                    result = Math.Tan(Math.PI / 180 * number);
                    break;
                case "cot":
                    // Kotanjant, 1 / tanjant olarak hesaplanır.
                    double tanValue = Math.Tan(Math.PI / 180 * number);
                    // Tanjant 0 ise (90, 270 derece gibi durumlarda) kotanjant tanımsızdır.
                    // Bu durumu kontrol ederek sıfıra bölme hatasını engelliyoruz
                    if (tanValue == 0)
                    {
                        DisplayAlert("Hata", "Tanımsız işlem.", "Tamam");
                        return;
                    }
                    result = 1 / tanValue;
                    break;
                case "log":
                    if (number <= 0) { DisplayAlert("Hata", "Sayı pozitif olmalıdır.", "Tamam"); return; }
                    result = Math.Log10(number);
                    break;
            }
            currentInput = result.ToString(CultureInfo.InvariantCulture);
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
        /// Temizle (C) butonuna tıklandığında tüm hesap durumunu sıfırlar
        private void OnClearClicked(object sender, EventArgs e)
        {
            currentInput = "0";
            firstNumber = null;
            mathOperator = string.Empty;
            UpdateDisplay();
        }
        /// Geri al (Backspace) butonuna tıklandığında son girilen karakteri siler.
        private void OnBackspaceClicked(object sender, EventArgs e)
        {
            currentInput = currentInput.Length > 1 ? currentInput.Substring(0, currentInput.Length - 1) : "0";
            UpdateDisplay();
        }
        /// İki sayı arasında temel dört işlemi (+, −, ×, ÷) gerçekleştirir.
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
                    if (secondNumber == 0)
                    {
                        DisplayAlert("Hata", "Sıfıra bölme hatası!", "Tamam");
                        OnClearClicked(this, null);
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