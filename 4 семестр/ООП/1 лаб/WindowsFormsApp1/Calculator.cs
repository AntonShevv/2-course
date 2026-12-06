using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{

    public partial class Calculator : Form, ICalculate
    {
        public Calculator()
        {
            InitializeComponent();
        }

        public void button1_Click(object sender, EventArgs e)
        {
            try
            {
                results.Clear();

                if (widthMaterial.Text == "" || lengthMaterial.Text == "" || widthFloor.Text == "" || lengthFloor.Text == "")
                {
                    throw new ArgumentNullException();
                }

                double widthMat = Convert.ToDouble(widthMaterial.Text);
                double lengthMat = Convert.ToDouble(lengthMaterial.Text);
                double widthFl = Convert.ToDouble(widthFloor.Text);
                double lengthFl = Convert.ToDouble(lengthFloor.Text);

                double squareMaterial = widthMat * lengthMat;
                double squareFloor = widthFl * lengthFl;
                double perimeterFloor = widthFl + lengthFl;
      
                double laminateCount = widthFl * lengthFl;
                double tileCount = squareFloor / squareMaterial;
                double wallPaperCount = perimeterFloor / widthMat;



                results.BackColor = Color.SeaGreen;
                results.Text += $"Площадь материала: {squareMaterial} м²\r\n";
                results.Text += $"Площадь комнаты: {squareFloor} м²\r\n";
                results.Text += $"Количество квадратных метров (из материала): {squareMaterial}\r\n";
                results.Text += $"Количество квадратных футов (из материала): {squareMaterial * 1.3:F2}\r\n";
                results.Text += $"Количество необходимых материалов для комнаты:\r\n";
                results.Text += $"Ламината: {Math.Floor(laminateCount)} шт.\r\n";
                results.Text += $"Плиток: {Math.Ceiling(tileCount)} шт.\r\n";
                results.Text += $"Обоев: {Math.Floor(wallPaperCount)} шт.\r\n";
            }
            catch (ArgumentNullException)
            {
                results.BackColor = Color.Red;
                results.Text = "Ошибка: Введеные поля(поле) не могут быть пустыми!";
            }
            catch (FormatException)
            {
                results.BackColor = Color.Red;
                results.Text = "Ошибка: Введите корректные числовые значения!";
            }
            catch (Exception ex)
            {
                results.BackColor = Color.Red;
                results.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
