using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace пр11_2_кощеев
{
    public partial class Form1 : Form
    {
        private Triangle triangle;
        public Form1()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {

            
                try
                {
                    double x1 = (double)numericUpDown1.Value;
                    double x2 = (double)numericUpDown2.Value;
                    double x3 = (double)numericUpDown3.Value;
                    double y1 = (double)numericUpDown4.Value;
                    double y2 = (double)numericUpDown5.Value;
                    double y3 = (double)numericUpDown6.Value;
                    triangle = new Triangle(x1, y1, x2, y2, x3, y3);
                    ShowResults();
                }
                catch
                {
                    MessageBox.Show("ошибка");
                }
            
        }
        private void ShowResults()
        {
            MessageBox.Show($"{triangle.GetInfo()}\r\n" + $"периметр: {triangle.Perimetr()}\r\n" + $"площадь: {triangle.Area()}\r\n" + $"пересечение медиан: {triangle.MedianPoint()}");
        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {
        }
    }
}
