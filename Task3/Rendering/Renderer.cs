using System.Windows.Media;
using System.Windows;
using Task3.Geometry;
using Task3.Scene;
using Task3.Math3D;
using Task3.Drawing;

namespace Task3.Rendering
{
    public class Renderer
    {
        private int width;
        private int height;
        private LineDrawing lineDrawing;
        public Renderer(int width, int height, LineDrawing lineDrawing)
        {
            this.width = width;
            this.height = height;
            this.lineDrawing = lineDrawing;
        }

        public void DrawScene(Scene.Scene scene, Vec4 cameraPosition, Vec4 cameraTarget, Vec4 cameraUp, bool drawTriangles)
        {
            Mat4x4 cameraView = Mat4x4.CameraMatrix(cameraPosition, cameraTarget, cameraUp); // converts points from global coordinates -> camera coordinates

            foreach(SceneObject obj in scene.Objects)
            {
                // local -> global -> camera coordinates
                Mesh mesh = MeshGenerator.Generate(obj);
                Mat4x4 modelView = cameraView * obj.Transform; // obj.Transform converts local object coordinates -> global coordinates

                Point?[] projected = new Point?[mesh.Vertices.Count];

                for(int i = 0; i < mesh.Vertices.Count; i++)
                {
                    Vec4 cameraPoint = modelView * mesh.Vertices[i];
                    projected[i] = Project(cameraPoint);
                }

                if (drawTriangles)
                {
                    foreach (Triangle triangle in mesh.Triangles)
                    {
                        DrawTriangle(projected, triangle);
                    }
                }
                else
                {
                    foreach (Edge edge in mesh.Edges)
                    {
                        Point? a = projected[edge.A];
                        Point? b = projected[edge.B];

                        if (a == null || b == null)
                            continue;

                        DrawEdge(a.Value, b.Value);
                    }
                }
            }
        }

        private Point? Project(Vec4 cameraPoint)
        {
            Mat4x4 projection = Mat4x4.PerspectiveProjection(width, height, Math.PI / 3.0);

            Vec4 projected = projection * cameraPoint;

            double x = projected.X / projected.W;
            double y = projected.Y / projected.W;

            return new Point(x, y);
        }
        private void DrawTriangle(Point?[] projected, Triangle triangle)
        {
            Point? a = projected[triangle.A];
            Point? b = projected[triangle.B];
            Point? c = projected[triangle.C];

            if (a == null || b == null || c == null)
                return;

            DrawEdge(a.Value, b.Value);
            DrawEdge(b.Value, c.Value);
            DrawEdge(c.Value, a.Value);
        }
        private void DrawEdge(Point a, Point b)
        {
            lineDrawing.DrawLineMidpoint(
                (int)a.X,
                (int)a.Y,
                (int)b.X,
                (int)b.Y,
                Colors.Black
            );
        }
    }
}
