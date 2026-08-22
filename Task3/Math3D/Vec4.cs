using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3.Math3D
{
    public struct Vec4
    {
        public double X { get; }
        public double Y { get; }
        public double Z { get; }
        public double W { get; }

        public Vec4(double x, double y, double z, double w = 1.0)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }
        public static Vec4 GetCameraPosition(double cameraDistance, double cameraRotationX, double cameraRotationY) // cameraRotationX measured from the equator
        {
            double x = cameraDistance * Math.Cos(cameraRotationX) * Math.Cos(cameraRotationY);
            double y = cameraDistance * Math.Sin(cameraRotationX);
            double z = -cameraDistance * Math.Cos(cameraRotationX) * Math.Sin(cameraRotationY);

            return new Vec4(x, y, z, 1);
        }
        public static Vec4 operator *(Mat4x4 matrix, Vec4 vector)
        {
            double x =
                matrix[0, 0] * vector.X +
                matrix[0, 1] * vector.Y +
                matrix[0, 2] * vector.Z +
                matrix[0, 3] * vector.W;
            double y =
                matrix[1, 0] * vector.X +
                matrix[1, 1] * vector.Y +
                matrix[1, 2] * vector.Z +
                matrix[1, 3] * vector.W;
            double z =
                matrix[2, 0] * vector.X +
                matrix[2, 1] * vector.Y +
                matrix[2, 2] * vector.Z +
                matrix[2, 3] * vector.W;
            double w =
                matrix[3, 0] * vector.X +
                matrix[3, 1] * vector.Y +
                matrix[3, 2] * vector.Z +
                matrix[3, 3] * vector.W;

            return new Vec4(x, y, z, w);
        }
        public static Vec4 operator -(Vec4 v1, Vec4 v2)
        {
            return new Vec4(
                v1.X - v2.X,
                v1.Y - v2.Y,
                v1.Z - v2.Z,
                0);
        }
    }
}
