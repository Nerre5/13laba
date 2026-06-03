using System;
using System.Windows.Forms;

namespace laba13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxX.Text = "2,5";
            labelResult.Text = "РЕЗУЛЬТАТ: ";
            labelDetail.Text = "ПОДРОБНОСТИ ВЫЧИСЛЕНИЙ:\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            this.Text = "Калькулятор суммы ряда";
        }

        // Метод вычисления n / x^n
        private double CalculateMember(int index, double value)
        {
            // Формула: index / value^index
            if (value == 0) return 0;
            return index / Math.Pow(value, index);
        }

        // Метод вычисления суммы от 1 до N (теперь до 10)
        private double CalculateTotalSum(double x, int maxN = 10)
        {
            double total = 0;
            for (int n = 1; n <= maxN; n++)
            {
                total += CalculateMember(n, x);
            }
            return total;
        }

        // Метод для получения строки с деталями вычислений
        private string GenerateDetailReport(double x, int maxN = 10)
        {
            string report = $"АРГУМЕНТ: X = {x:F4}\n";
            report += $"КОЛИЧЕСТВО ЧЛЕНОВ: {maxN}\n";
            report += "ПОЧЛЕННЫЙ РАСЧЕТ:\n";
            report += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";

            for (int n = 1; n <= maxN; n++)
            {
                double term = CalculateMember(n, x);
                double denominator = Math.Pow(x, n);
                report += $"│ {n,2} │ {n} / {x:F2}^{n} = {n} / {denominator:F6} = {term,10:F8} │\n";
            }

            report += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            return report;
        }

        // Метод для проверки корректности ввода
        private bool ValidateInput(double x, out string errorMessage)
        {
            if (double.IsNaN(x) || double.IsInfinity(x))
            {
                errorMessage = "Значение X не является допустимым числом!";
                return false;
            }

            if (x == 0)
            {
                errorMessage = "X не может быть равен нулю!\nВозникает деление на ноль в знаменателе.";
                return false;
            }

            if (Math.Abs(x) < 0.1 && Math.Abs(x) > 0)
            {
                DialogResult warning = MessageBox.Show(
                    "Внимание! X очень маленькое число.\n" +
                    "Это может привести к очень большим значениям членов ряда.\n\n" +
                    "Продолжить вычисления?",
                    "Предупреждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (warning == DialogResult.No)
                {
                    errorMessage = "Вычисления отменены пользователем.";
                    return false;
                }
            }

            errorMessage = "";
            return true;
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {
                // Считываем значение X с учетом культурных особенностей
                string inputText = textBoxX.Text.Trim().Replace(',', '.');
                double x = double.Parse(inputText, System.Globalization.CultureInfo.InvariantCulture);

                // Валидация ввода
                if (!ValidateInput(x, out string errorMsg))
                {
                    MessageBox.Show(errorMsg, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Получаем количество членов ряда (можно добавить NumericUpDown)
                int numberOfTerms = 10; // Можно изменить на любое число от 1 до 20

                // Вычисляем сумму
                double result = CalculateTotalSum(x, numberOfTerms);

                // Формула в читаемом виде
                string formula = "";
                for (int i = 1; i <= numberOfTerms; i++)
                {
                    formula += $"{i}/x^{i}";
                    if (i < numberOfTerms) formula += " + ";
                }

                // Выводим результат
                labelResult.Text = $"РЕЗУЛЬТАТ: {formula}\n" +
                                  $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                  $"Сумма ряда = {result:F8}\n" +
                                  $"Экспоненциальная запись: {result:E6}";

                // Выводим детали вычислений
                labelDetail.Text = GenerateDetailReport(x, numberOfTerms);
                labelDetail.Text += $"ИТОГОВАЯ СУММА: {result:F10}\n";
                labelDetail.Text += $"Округленный результат: {Math.Round(result, 6):F6}\n";

                // Дополнительная аналитика
                if (Math.Abs(x) > 1)
                {
                    labelDetail.Text += $"Ряд быстро сходится (|x| > 1)\n";
                }
                else if (Math.Abs(x) < 1 && Math.Abs(x) > 0)
                {
                    labelDetail.Text += $"Ряд сходится медленно (|x| < 1)\n";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка формата!\n\n" +
                               "Пожалуйста, введите корректное число.\n" +
                               "Примеры правильного ввода:\n" +
                               "• 2.5\n" +
                               "• 3,14\n" +
                               "• -1.5\n" +
                               "• 0.5",
                               "Ошибка ввода данных",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
            catch (OverflowException)
            {
                MessageBox.Show("Число слишком большое или слишком маленькое!\n\n" +
                               "Пожалуйста, введите число в диапазоне от -1e308 до 1e308.",
                               "Переполнение",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка:\n{ex.Message}\n\n" +
                               "Проверьте правильность ввода данных.",
                               "Критическая ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        // Обработчик для кнопки очистки (опционально)
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxX.Text = "2,5";
            labelResult.Text = "РЕЗУЛЬТАТ: ";
            labelDetail.Text = "ПОДРОБНОСТИ ВЫЧИСЛЕНИЙ:\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            MessageBox.Show("Все поля очищены!\n\nМожете начинать новые вычисления.",
                           "Очистка выполнена",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }

        // Обработчик для кнопки информации (опционально)
        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "ИНФОРМАЦИЯ О ПРОГРАММЕ\n\n" +
                "Формула: S = Σ(n / xⁿ) от n=1 до N\n\n" +
                "Функциональность:\n" +
                "• Вычисление суммы ряда\n" +
                "• Пошаговый расчет каждого члена\n" +
                "• Подробный отчет с форматированием\n" +
                "• Проверка корректности ввода\n" +
                "• Анализ сходимости ряда\n\n" +
                "Примечание:\n" +
                "• X не может быть равен 0\n" +
                "• При |x| > 1 ряд сходится быстрее\n" +
                "• При |x| < 1 значения могут быть большими\n\n" +
                "Количество членов ряда: 10 (можно изменить в коде)",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}