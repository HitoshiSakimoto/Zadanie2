using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        ComboBox cmbFilter = new ComboBox();
        NumericUpDown numStep = new NumericUpDown();
        NumericUpDown numStart = new NumericUpDown();
        NumericUpDown numEnd = new NumericUpDown();
        ListBox listResults = new ListBox();
        Button btnGenerate = new Button();

        // Добавим метки (Label), чтобы знать, где какое поле
        Label lblStart = new Label();
        Label lblEnd = new Label();
        Label lblStep = new Label();
        public Form1()
        {
            InitializeComponent();
            //Настройка Label (Имена)
            lblStart.Text = "От:";
            lblEnd.Text = "До:";
            lblStep.Text = "Шаг:";
            // Настройка NumericUpDown (Начало)
            numStart.Location = new Point(50, 20);
            numStart.Maximum = 1000;
            // Настройка NumericUpDown (Конец)
            numEnd.Location = new Point(50, 50);
            numEnd.Maximum = 1000;
            numEnd.Value = 100;
            // Настройка NumericUpDown (Шаг)
            numStep.Location = new Point(50, 80);
            numStep.Minimum = 1;
            numStep.Value = 1;
            // Метки (подписи к полям)
            lblStart.Location = new Point(15, 22);
            lblEnd.Location = new Point(15, 52);
            lblStep.Location = new Point(10, 82);
            // Настройка ComboBox (Фильтр)
            cmbFilter.Location = new Point(180, 20);
            cmbFilter.Width = 150;
            cmbFilter.Items.AddRange(new string[] { "Все числа", "Только четные", "Только нечетные", "Кратные 5" });
            cmbFilter.SelectedIndex = 0; // По умолчанию первый пункт
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList; // Запрет ручного ввода
            // Настройка Button (Кнопка)
            btnGenerate.Text = "Сгенерировать";
            btnGenerate.Location = new Point(180, 50);
            btnGenerate.Size = new Size(150, 50);
            // ПРИВЯЗКА СОБЫТИЯ: говорим кнопке, какой метод вызывать при клике
            btnGenerate.Click += new EventHandler(btnGenerate_Click);
            // Настройка ListBox (Список результатов)
            listResults.Location = new Point(15, 120);
            listResults.Size = new Size(350, 250);
            // 2. ВАЖНО: Добавляем созданные элементы на форму
            this.Controls.Add(numStart);
            this.Controls.Add(numEnd);
            this.Controls.Add(numStep);
            this.Controls.Add(lblStart);
            this.Controls.Add(lblEnd);
            this.Controls.Add(lblStep);
            this.Controls.Add(cmbFilter);
            this.Controls.Add(btnGenerate);
            this.Controls.Add(listResults);
        }
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // 1. Очистка списка перед каждым новым циклом
            listResults.Items.Clear();
            // 2. Получение данных из UI (пользовательский ввод)
            // Приводим decimal (из NumericUpDown) к int
            int start = (int)numStart.Value;
            int end = (int)numEnd.Value;
            int step = (int)numStep.Value;
            string filter = cmbFilter.Text;
            // 3. Проверка логики (защита от бесконечного цикла)
            if (start > end)
            {
                MessageBox.Show("Начальное значение не может быть больше конечного!",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 4. Основной цикл: от СТАРТА до КОНЦА с заданным ШАГОМ
            for (int i = start; i <= end; i += step)
            {
                bool shouldAdd = false; // Флаг: добавлять ли число в список?
                // 5. Логика фильтрации (выбор правила)
                switch (filter)
                {
                    case "Только четные":
                        if (i % 2 == 0) shouldAdd = true;
                        break;
                    case "Только нечетные":
                        if (i % 2 != 0) shouldAdd = true;
                        break;
                    case "Кратные 5":
                        if (i % 5 == 0) shouldAdd = true;
                        break;
                    case "Простые числа":
                        if (IsPrime(i)) shouldAdd = true;
                        break;
                    default: // "Все числа"
                        shouldAdd = true;
                        break;
                }
                // 6. Вывод результата
                if (shouldAdd)
                {
                    listResults.Items.Add($"Число: {i}");
                }
            }
            // 7. Итог в заголовке окна
            this.Text = $"Найдено элементов: {listResults.Items.Count}";
        }
        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            // Цикл от 2 до корня из числа — стандартный алгоритм проверки
            for (int d = 2; d * d <= number; d++)
            {
                if (number % d == 0) return false;
            }
            return true;
        }
    }
}