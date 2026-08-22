using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Task3.Drawing;
using Task3.Math3D;
using Task3.Rendering;
using Task3.Scene;

namespace Task3
{
    public partial class MainWindow : Window
    {
        private const int CanvasWidth = 800;
        private const int CanvasHeight = 600;

        private WriteableBitmap bitmap;
        private LineDrawing lineDrawing;
        private Renderer sceneRenderer;

        private Scene.Scene scene = new Scene.Scene();

        private bool drawTriangles = true;

        private double cameraDistance = 8.0;
        private double cameraRotationX = 0.0;
        private double cameraRotationY = 0.0;

        private bool isDragging = false;
        private Point lastMousePosition;
        public MainWindow()
        {
            InitializeComponent();
            bitmap = new WriteableBitmap(CanvasWidth,CanvasHeight,96,96,PixelFormats.Bgra32, null);

            lineDrawing = new LineDrawing(PutPixel);
            sceneRenderer = new Renderer(CanvasWidth, CanvasHeight, lineDrawing);

            CanvasImage.Source = bitmap;
            CanvasImage.Width = CanvasWidth;
            CanvasImage.Height = CanvasHeight;

            ClearCanvas();
        }
        private void PutPixel(int x, int y, Color color)
        {
            if (x < 0 || x >= CanvasWidth || y < 0 || y >= CanvasHeight)
                return;

            byte[] pixel = {color.B, color.G, color.R, color.A};

            bitmap.WritePixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);
        }
        private void ClearCanvas()
        {
            int stride = CanvasWidth * 4;
            byte[] pixels = new byte[CanvasHeight * stride];

            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = Colors.White.B;
                pixels[i + 1] = Colors.White.G;
                pixels[i + 2] = Colors.White.R;
                pixels[i + 3] = Colors.White.A;
            }

            bitmap.WritePixels(new Int32Rect(0, 0, CanvasWidth, CanvasHeight),pixels, stride, 0);
        }
        private void Redraw()
        {
            ClearCanvas();

            Vec4 cameraPosition = Vec4.GetCameraPosition(cameraDistance, cameraRotationX, cameraRotationY);
            Vec4 cameraTarget = new Vec4(0, -1, 0, 1);

            // derivative over vertical direction (camera position)
            double x = -Math.Sin(cameraRotationX) * Math.Cos(cameraRotationY);
            double y = Math.Cos(cameraRotationX);
            double z = Math.Sin(cameraRotationX) * Math.Sin(cameraRotationY);
            Vec4 cameraUp = new Vec4(x, y, z, 0);

            sceneRenderer.DrawScene(scene, cameraPosition, cameraTarget, cameraUp, drawTriangles);
        }
        private void LoadScene_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON files (*json)|*.json|All files (*.*)|*.*";

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                scene = SceneLoader.Load(dialog.FileName);
                Redraw();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Scene loading error.");
            }
        }
        private void CanvasImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDragging = true;
            lastMousePosition = e.GetPosition(CanvasImage);

            CanvasImage.CaptureMouse();
        }
        private void CanvasImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging)
                return;

            Point currentPosition = e.GetPosition(CanvasImage);

            double dx = currentPosition.X - lastMousePosition.X;
            double dy = currentPosition.Y - lastMousePosition.Y;

            cameraRotationY += dx * 0.01;
            cameraRotationX += dy * 0.01;

            lastMousePosition = currentPosition;
            Redraw();
        }
        private void CanvasImage_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
                cameraDistance -= 0.5;
            else
                cameraDistance += 0.5;

            if (cameraDistance < 1)
                cameraDistance = 1;

            Redraw();
        }
        private void CanvasImage_MouseLeftButtonUp(object sender, RoutedEventArgs e)
        {
            isDragging = false;
            CanvasImage.ReleaseMouseCapture();
        }
    }
}