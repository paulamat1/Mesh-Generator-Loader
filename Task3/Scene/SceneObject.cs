using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.Math3D;

namespace Task3.Scene
{
    public class SceneObject
    {
        public ObjectType Type { get; set; }
        public List<double> Size { get; set; } = new List<double>();
        public int Density { get; set; }
        public Mat4x4 Transform { get; set; } = Mat4x4.Identity();
    }
}
