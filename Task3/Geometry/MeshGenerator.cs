using Task3.Scene;
using Task3.Math3D;

namespace Task3.Geometry
{
    public static class MeshGenerator
    {
        public static Mesh Generate(SceneObject obj)
        {
            switch (obj.Type)
            {
                case ObjectType.Cuboid:
                    return GenerateCuboid(obj.Size[0], obj.Size[1], obj.Size[2]);
                case ObjectType.Cylinder:
                    return GenerateCylinder(obj.Size[0], obj.Size[1], obj.Density);
                case ObjectType.Cone:
                    return GenerateCone(obj.Size[0], obj.Size[1], obj.Density);
                case ObjectType.Sphere:
                    return GenerateSphere(obj.Size[0], obj.Density);
                default:
                    throw new Exception($"Unknown object type: {obj.Type}");
            }
        }

        private static Mesh GenerateCuboid(double width, double height, double depth) // origin in bottom, back, left corner
        {
            Mesh mesh = new Mesh();

            mesh.Vertices.Add(new Vec4(0, 0, 0));
            mesh.Vertices.Add(new Vec4(width, 0, 0));
            mesh.Vertices.Add(new Vec4(width, height, 0));
            mesh.Vertices.Add(new Vec4(0, height, 0));

            mesh.Vertices.Add(new Vec4(0, 0, depth));
            mesh.Vertices.Add(new Vec4(width, 0, depth));
            mesh.Vertices.Add(new Vec4(width, height, depth));
            mesh.Vertices.Add(new Vec4(0, height, depth));

            AddFace(mesh, 0, 3, 2, 1);
            AddFace(mesh, 4, 5, 6, 7); 
            AddFace(mesh, 0, 1, 5, 4); 
            AddFace(mesh, 3, 7, 6, 2); 
            AddFace(mesh, 0, 4, 7, 3);
            AddFace(mesh, 1, 2, 6, 5);

            return mesh;
        }
        private static Mesh GenerateCylinder(double radius, double height, int density) // origin in centre of bottom base
        {
            int n = Math.Max(3, density);
            Mesh mesh = new Mesh();

            for(int i = 0; i<n; i++)
            {
                double angle = 2.0 * Math.PI * i / n;
                double x = radius * Math.Cos(angle);
                double z = radius * Math.Sin(angle);

                mesh.Vertices.Add(new Vec4(x, 0, z));
                mesh.Vertices.Add(new Vec4(x, height, z));
            }

            int bottomCenter = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vec4(0, 0, 0));

            int topCenter = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vec4(0, height, 0));

            for(int i = 0; i<n; i++)
            {
                int next = (i + 1) % n;

                int bottom = 2 * i;
                int top = bottom + 1;

                int nextBottom = 2 * next;
                int nextTop = nextBottom + 1;

                AddFace(mesh, top, nextTop, nextBottom, bottom);

                AddTriangle(mesh, top, topCenter, nextTop);
                AddTriangle(mesh, bottom, nextBottom, bottomCenter);
            }
            return mesh;
        }
        private static Mesh GenerateCone(double radius, double height, int density) // origin in centre of bottom base
        {
            int n = Math.Max(3, density);
            Mesh mesh = new Mesh();

            for (int i = 0; i < n; i++)
            {
                double angle = 2.0 * Math.PI * i / n;
                double x = radius * Math.Cos(angle);
                double z = radius * Math.Sin(angle);

                mesh.Vertices.Add(new Vec4(x, 0, z));
            }

            int apex = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vec4(0, height, 0));

            int baseCenter = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vec4(0, 0, 0));

            for(int i = 0; i<n; i++)
            {
                int next = (i + 1) % n;

                AddVisibleTriangle(mesh, apex, next, i);
                AddTriangle(mesh, i, next, baseCenter);
            }
            return mesh;
        }
        private static Mesh GenerateSphere(double radius, int density) // origin in centre of the sphere
        {
            int meridians = Math.Max(3, density); // how many vertices form a horizontal ring - how many vertical rings are there
            int parallels = Math.Max(2, density); // how many horoizontal spaces are there

            Mesh mesh = new Mesh();

            int top = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vec4(0, radius, 0));

            for(int parallel = 1;  parallel < parallels; parallel++)
            {
                double alpha = Math.PI * parallel / parallels;
                double y = radius * Math.Cos(alpha);
                double ringRadius = radius * Math.Sin(alpha);

                for(int meridian = 0; meridian<meridians; meridian++)
                {
                    double theta = 2.0 * Math.PI * meridian / meridians;
                    double x = ringRadius * Math.Cos(theta);
                    double z = ringRadius * Math.Sin(theta);

                    mesh.Vertices.Add(new Vec4(x, y, z));
                }
            }

            int bottom = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vec4(0, -radius, 0));

            // top triangles
            for(int meridian = 0; meridian < meridians; meridian++)
            {
                int currentVertex = meridian + 1;
                int nextVertex = (meridian + 1) % meridians + 1;

                AddVisibleTriangle(mesh, currentVertex,top, nextVertex);
            }

            // middle
            for(int parallel = 1; parallel < parallels - 1; parallel++)
            {
                for(int meridian = 0; meridian < meridians; meridian++)
                {
                    int next = (meridian + 1) % meridians;

                    int upperCurrentVertex = 1 + (parallel - 1) * meridians + meridian;
                    int upperNextVertex = 1 + (parallel - 1) * meridians + next;

                    int lowerCurrentVertex = 1 + parallel * meridians + meridian;
                    int lowerNextvertex = 1 + parallel * meridians + next;

                    AddFace(mesh, upperCurrentVertex, upperNextVertex, lowerNextvertex, lowerCurrentVertex);
                }
            }

            int lastParallel = parallels - 1;
            // bottom traingles
            for(int meridian = 0; meridian<meridians; meridian++)
            {
                int next = (meridian + 1) % meridians;

                int currentVertex = 1 + (lastParallel - 1) * meridians + meridian;
                int nextvertex = 1 + (lastParallel - 1) * meridians + next;

                AddVisibleTriangle(mesh, currentVertex, nextvertex, bottom);
            }
            return mesh;
        }
        private static void AddFace(Mesh mesh, int a, int b, int c, int d)
        {
            AddTriangle(mesh, a, b, c);
            AddTriangle(mesh, a, c, d);

            AddEdge(mesh, a, b);
            AddEdge(mesh, b, c);
            AddEdge(mesh, c, d);
            AddEdge(mesh, d, a);
        }
        private static void AddTriangle(Mesh mesh, int a, int b, int c)
        {
            mesh.Triangles.Add(new Triangle(a, b, c));
        }
        private static void AddVisibleTriangle(Mesh mesh, int a, int b, int c)
        {
            AddTriangle(mesh, a, b, c);

            AddEdge(mesh, a, b);
            AddEdge(mesh, b, c);
            AddEdge(mesh, c, a);
        }
        private static void AddEdge(Mesh mesh, int a, int b)
        {
            int min = Math.Min(a, b);
            int max = Math.Max(a, b);

            foreach(Edge edge in mesh.Edges)
            {
                if (edge.A == min && edge.B == max)
                    return;
            }

            mesh.Edges.Add(new Edge(min, max));
        }
    }
}
