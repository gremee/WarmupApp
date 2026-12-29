using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MathLib;
using System.IO;

namespace WarmupApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Trace.Listeners.Add(new TextWriterTraceListener("trace.log"));
            Trace.AutoFlush = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("Нажата кнопка (только в дебуг)");
            Trace.WriteLine($"{DateTime.Now}: Старт расчета");

            try
            {
                var calc = new Calculator();
                double res = calc.Divide(10, 2);
                string text = File.ReadAllText("missing.txt");
                MessageBox.Show($"Результат: {res}\n{text}");
            }
            catch (FileNotFoundException ex)
            {
                Trace.WriteLine($"Файл не найден: {ex.Message}");
                MessageBox.Show("Файл не найден!");
            }
            catch (IOException ex)
            {
                Trace.WriteLine($"Ошибка ввода-вывода:  {ex.Message}");
                MessageBox.Show("Ошибка ввода-вывода!");
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Trace.WriteLine("Блок finally отработал");
            }
        }
    }
}
