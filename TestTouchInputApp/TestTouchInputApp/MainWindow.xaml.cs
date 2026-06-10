using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TestTouchInputApp
{
    public partial class MainWindow : Window
    {
        // Track active touches
        private Dictionary<int, Ellipse> activeTouches = new Dictionary<int, Ellipse>();
        private Ellipse referenceCircle;

        public MainWindow()
        {
            InitializeComponent();
            AddReferenceCircle(600); // example diameter in pixels
        }

        private void AddReferenceCircle(double diameter)
        {
            referenceCircle = new Ellipse();
            referenceCircle.Width = diameter;
            referenceCircle.Height = diameter;
            referenceCircle.Stroke = Brushes.White;
            referenceCircle.StrokeThickness = 3;
            referenceCircle.Opacity = 0.2;

            MainCanvas.Children.Add(referenceCircle);
            CenterReferenceCircle();
        }

        private void CenterReferenceCircle()
        {
            if (referenceCircle != null)
            {
                double x = (MainCanvas.ActualWidth - referenceCircle.Width) / 2;
                double y = (MainCanvas.ActualHeight - referenceCircle.Height) / 2;
                Canvas.SetLeft(referenceCircle, x);
                Canvas.SetTop(referenceCircle, y);
            }
        }

        // Update reference circle when window resizes
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            CenterReferenceCircle();
        }

        private void Window_TouchDown(object sender, TouchEventArgs e)
        {
            int touchId = e.TouchDevice.Id;
            Point position = e.GetTouchPoint(MainCanvas).Position;

            Ellipse circle = new Ellipse();
            circle.Width = 50;
            circle.Height = 50;
            circle.Fill = Brushes.DeepSkyBlue;
            circle.Opacity = 0.7;

            Canvas.SetLeft(circle, position.X - circle.Width / 2);
            Canvas.SetTop(circle, position.Y - circle.Height / 2);

            MainCanvas.Children.Add(circle);
            activeTouches[touchId] = circle;
        }

        private void Window_TouchMove(object sender, TouchEventArgs e)
        {
            int touchId = e.TouchDevice.Id;
            if (activeTouches.ContainsKey(touchId))
            {
                Point position = e.GetTouchPoint(MainCanvas).Position;
                Ellipse circle = activeTouches[touchId];

                Canvas.SetLeft(circle, position.X - circle.Width / 2);
                Canvas.SetTop(circle, position.Y - circle.Height / 2);
            }
        }

        private void Window_TouchUp(object sender, TouchEventArgs e)
        {
            int touchId = e.TouchDevice.Id;
            if (activeTouches.ContainsKey(touchId))
            {
                MainCanvas.Children.Remove(activeTouches[touchId]);
                activeTouches.Remove(touchId);
            }
        }
    }
}