using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Timers;
using System.Windows;

namespace WpfApp6
{
    public partial class MainWindow : Window
    {
        Timer t;

        public MainWindow()
        {
            InitializeComponent();

            t = new Timer(1000);
            t.Elapsed += U;
            t.Start();

            R();
        }
        private void U(object s, ElapsedEventArgs e)
        {
            Dispatcher.Invoke(() => R());
        }
        private void R()
        {
            List<P> a = new List<P>();
            var ps = Process.GetProcesses();

            foreach (var p in ps)
            {
                try
                {
                    P x = new P();
                    x.id = p.Id;
                    x.n = p.ProcessName;
                    x.m = Math.Round(p.WorkingSet64 / 1024.0 / 1024.0, 1);
                    x.th = p.Threads.Count;

                    a.Add(x);
                }
                catch
                {
                }
            }
            a.Sort((q, w) => q.n.CompareTo(w.n));

            dg.ItemsSource = a;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            P x = dg.SelectedItem as P;

            if (x != null)
            {
                try
                {
                    Process.GetProcessById(x.id).Kill();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
    public class P
    {
        public int id { get; set; }
        public string n { get; set; }
        public double m { get; set; }
        public int th { get; set; }
    }
}
