using System;
using System.Collections.Generic;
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
using System.Windows.Threading;

namespace FocusTimer
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private TimeSpan remainingTime;

        public MainWindow()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            ResetTimer();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartTimer();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ResetTimer();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (remainingTime > TimeSpan.Zero)
            {
                remainingTime = remainingTime.Add(TimeSpan.FromSeconds(-1));
                UpdateTimeDisplay();
            }
            else
            {
                timer.Stop();
                MessageBox.Show("Время вышло!", "Focus Timer");
                ResetTimer();
            }
        }

        private void StartTimer()
        {
            SetDurationFromComboBox();
            timer.Start();
        }

        private void ResetTimer()
        {
            SetDurationFromComboBox();
            UpdateTimeDisplay();
            timer.Stop();
        }

        private void UpdateTimeDisplay()
        {
            TimeTextBlock.Text = remainingTime.ToString(@"mm\:ss");
        }

        private void SetDurationFromComboBox()
        {
            int _minutes = 25; 
            if (DurationComboBox.SelectedItem is ComboBoxItem selected)
            {
                int.TryParse(selected.Content.ToString(), out _minutes);
            }
            remainingTime = TimeSpan.FromMinutes(_minutes);
        }
    }
}
