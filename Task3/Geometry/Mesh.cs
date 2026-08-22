using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.Math3D;

namespace Task3.Geometry
{
    public class Mesh
    {
        public List<Vec4> Vertices { get; } = new List<Vec4>();
        public List<Edge> Edges { get; } = new List<Edge>();
        public List<Triangle> Triangles { get; } = new List<Triangle>();
    }
}
