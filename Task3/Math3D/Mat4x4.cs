using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Task3.Math3D
{
    public class Mat4x4
    {
        private double[,] values = new double[4, 4];
        public double this[int row, int col]
        {
            get => values[row, col];
            set => values[row, col] = value;
        }
        public static Mat4x4 Identity()
        {
            Mat4x4 result = new Mat4x4();

            for (int i = 0; i < 4; i++)
                result[i, i] = 1.0;

            return result;
        }

        public static Mat4x4 Translation(double tx, double ty, double tz)
        {
            Mat4x4 result = Identity();

            result[0, 3] = tx;
            result[1, 3] = ty;
            result[2, 3] = tz;

            return result;
        }

        public static Mat4x4 RotationX(double angle)
        {
            Mat4x4 result = Identity();

            double c = Math.Cos(angle);
            double s = Math.Sin(angle);

            result[1, 1] = c;
            result[1, 2] = -s;
            result[2, 1] = s;
            result[2, 2] = c;

            return result;
        }
        public static Mat4x4 RotationY(double angle)
        {
            Mat4x4 result = Identity();

            double c = Math.Cos(angle);
            double s = Math.Sin(angle);

            result[0, 0] = c;
            result[0, 2] = s;
            result[2, 0] = -s;
            result[2, 2] = c;

            return result;
        }
        public static Mat4x4 RotationZ(double angle)
        {
            Mat4x4 result = Identity();

            double c = Math.Cos(angle);
            double s = Math.Sin(angle);

            result[0, 0] = c;
            result[0, 1] = -s;
            result[1, 0] = s;
            result[1, 1] = c;

            return result;
        }
        public static Mat4x4 PerspectiveProjection(double width, double height, double horizontalFieldOfViewAngle)
        {
            double cot = 1.0 / Math.Tan(horizontalFieldOfViewAngle / 2.0);

            double halfWidth = width / 2.0;
            double halfHeight = height / 2.0;

            Mat4x4 result = new Mat4x4();

            result[0, 0] = halfWidth * cot;
            result[0, 1] = 0;
            result[0, 2] = halfWidth;
            result[0, 3] = 0;

            result[1, 0] = 0;
            result[1, 1] = -halfWidth * cot;
            result[1, 2] = halfHeight;
            result[1, 3] = 0;

            result[2, 0] = 0;
            result[2, 1] = 0;
            result[2, 2] = 0;
            result[2, 3] = 1;

            result[3, 0] = 0;
            result[3, 1] = 0;
            result[3, 2] = 1;
            result[3, 3] = 0;

            return result;
        }

        public static Mat4x4 CameraMatrix(Vec4 cameraPosition, Vec4 target, Vec4 up) 
        {
            Vec4 z = Normalize(target - cameraPosition); // +Z into the screen
            Vec4 x = Normalize(Cross(up, z)); // +X points right
            Vec4 y = Normalize(Cross(z, x)); // +Y points up

            Mat4x4 matrix = Identity();

            matrix[0, 0] = x.X;
            matrix[0, 1] = x.Y;
            matrix[0, 2] = x.Z;
            matrix[0, 3] = -Dot(x, cameraPosition);

            matrix[1, 0] = y.X;
            matrix[1, 1] = y.Y;
            matrix[1, 2] = y.Z;
            matrix[1, 3] = -Dot(y, cameraPosition);

            matrix[2, 0] = z.X;
            matrix[2, 1] = z.Y;
            matrix[2, 2] = z.Z;
            matrix[2, 3] = -Dot(z, cameraPosition);

            matrix[3, 0] = 0;
            matrix[3, 1] = 0;
            matrix[3, 2] = 0;
            matrix[3, 3] = 1;

            return matrix;
        }
        public static Mat4x4 operator *(Mat4x4 a, Mat4x4 b)
        {
            Mat4x4 result = Identity();

            for(int row = 0; row<4; row++)
            {
                for(int col = 0; col<4; col++)
                {
                    double sum = 0.0;
                    for (int i = 0; i < 4; i++)
                        sum += a[row, i] * b[i, col];

                    result[row, col] = sum;
                }
            }
            return result;
        }
        public static double Dot(Vec4 v1, Vec4 v2)
        {
            return v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;
        }
        public static Vec4 Cross(Vec4 v1, Vec4 v2)
        {
            return new Vec4(
                v1.Y * v2.Z - v1.Z * v2.Y,
                v1.Z * v2.X - v1.X * v2.Z,
                v1.X * v2.Y - v1.Y * v2.X,
                0
                );
        }
        public static Vec4 Normalize(Vec4 v)
        {
            double length = Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
            if (length == 0)
                throw new Exception("Cannot normalize zero-length vector.");

            return new Vec4(v.X / length, v.Y / length, v.Z / length, v.W);
        }
    }
}
