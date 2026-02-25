using System;
using System.Windows.Forms;

namespace ArrayMinMax
{
    public partial class Form1 : Form
    {
        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                int N = Convert.ToInt32(textBoxSize.Text);

                if (N <= 0)
                {
                    MessageBox.Show("Размер массива должен быть больше 0!");
                    return;
                }

                int[] array = new int[N];
                for (int i = 0; i < N; i++)
                {
                    array[i] = random.Next(1, 101);
                }
                
                int min = array[0];
                int max = array[0];
                int minIndex = 0;
                int maxIndex = 0;

                for (int i = 1; i < N; i++)
                {
                    if (array[i] < min)
                    {
                        min = array[i];
                        minIndex = i;
                    }
                    if (array[i] > max)
                    {
                        max = array[i];
                        maxIndex = i;
                    }
                }
                
                labelMin.Text = $"Минимум: {min} (индекс {minIndex})";
                labelMax.Text = $"Максимум: {max} (индекс {maxIndex})";
            }
            catch
            {
                MessageBox.Show("Введите целое число!");
            }
        }
    }
}