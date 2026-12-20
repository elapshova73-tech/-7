using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab7_WPF_Graphics
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // VisualBrush задаётся программно
            visualEllipse.Fill = new VisualBrush(sourcePanel) { Stretch = Stretch.Uniform };

            AddProgrammaticShapes();
        }

        private void AddProgrammaticShapes()
        {
            // Программный Ellipse с TranslateTransform + RotateTransform
            Ellipse progEllipse = new Ellipse();
            progEllipse.Width = 80;
            progEllipse.Height = 60;
            progEllipse.Stroke = Brushes.DarkMagenta;
            progEllipse.StrokeThickness = 3;
            progEllipse.Fill = new SolidColorBrush(Color.FromRgb(255, 228, 225));
            progEllipse.StrokeDashArray = new DoubleCollection() { 4, 2 };

            progEllipse.RenderTransformOrigin = new Point(0.5, 0.5);
            var progTransform = new TransformGroup();
            progTransform.Children.Add(new TranslateTransform(10, 10));
            progTransform.Children.Add(new RotateTransform(15));
            progEllipse.RenderTransform = progTransform;

            Canvas.SetLeft(progEllipse, 40);
            Canvas.SetTop(progEllipse, 500);

            // Программная Line
            Line progLine = new Line();
            progLine.X1 = 150;
            progLine.Y1 = 530;
            progLine.X2 = 350;
            progLine.Y2 = 500;
            progLine.Stroke = Brushes.DarkCyan;
            progLine.StrokeThickness = 5;
            progLine.StrokeStartLineCap = PenLineCap.Round;
            progLine.StrokeEndLineCap = PenLineCap.Triangle;
            progLine.StrokeDashArray = new DoubleCollection() { 2, 1 };

            canvasVariantA.Children.Add(progEllipse);
            canvasVariantA.Children.Add(progLine);
        }

        // ==================== Интерактивные трансформации (Translate + Rotate) ====================

        private void btnMoveLeft_Click(object sender, RoutedEventArgs e)
        {
            interactiveTranslate.X -= 15;
        }

        private void btnMoveRight_Click(object sender, RoutedEventArgs e)
        {
            interactiveTranslate.X += 15;
        }

        private void btnRotate_Click(object sender, RoutedEventArgs e)
        {
            interactiveRotate.Angle += 15;
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            interactiveTranslate.X = 0;
            interactiveTranslate.Y = 0;
            interactiveRotate.Angle = 0;
        }
    }
}
