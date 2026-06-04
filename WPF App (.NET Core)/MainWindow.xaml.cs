using System.Windows;
using System.Windows.Input;

namespace WpfDrawingApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                Point point = e.GetPosition((UIElement)sender);
                vm.StartDrawing(point);
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && DataContext is MainViewModel vm)
            {
                Point point = e.GetPosition((UIElement)sender);
                vm.AddPoint(point);
            }
        }

        private void Canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.FinishDrawing();
            }
        }
    }
}