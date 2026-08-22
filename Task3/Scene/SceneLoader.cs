using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using Task3.Math3D;

namespace Task3.Scene
{
    public static class SceneLoader
    {
        public static Scene Load(string path)
        {
            string json = File.ReadAllText(path);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };

            options.Converters.Add(new JsonStringEnumConverter());

            SceneFileDto? sceneFile = JsonSerializer.Deserialize<SceneFileDto>(json, options);

            if (sceneFile == null)
                throw new Exception("Could not deserialize scene file.");

            Scene scene = new Scene();
            foreach(SceneObjectDto dto in sceneFile.Objects)
            {
                SceneObject obj = new SceneObject
                {
                    Type = dto.Type,
                    Size = dto.Size,
                    Density = dto.Density,
                    Transform = ReadMatrix(dto.Type, dto.Transform)
                };

                ValidateObject(obj);
                scene.Objects.Add(obj);
            }
            return scene;
        }

        private static void ValidateObject(SceneObject obj)
        {
            if (obj.Type == ObjectType.Cuboid && obj.Size.Count != 3)
                throw new Exception("Cuboid size must have width, height, depth");

            if (obj.Type == ObjectType.Sphere && obj.Size.Count != 1)
                throw new Exception("Sphere size must have, radius");

            if ((obj.Type == ObjectType.Cylinder || obj.Type == ObjectType.Cone) && obj.Size.Count != 2)
                throw new Exception($"{obj.Type} size must have radius, height");

            if (obj.Type != ObjectType.Cuboid && obj.Density < 3)
                throw new Exception($"{obj.Type} density must be at least 3.");
        }
        private static Mat4x4 ReadMatrix(ObjectType type, double[][]? rows)
        {
            if(rows == null || rows.Length == 0)
            {
                if (type == ObjectType.Cuboid)
                    return Mat4x4.Identity();

                throw new Exception("Transformation matrix is required.");
            }
            
            if (rows.Length != 4)
                throw new Exception("Transformation matrix must have 4 rows.");

            Mat4x4 matrix = new Mat4x4();

            for(int row = 0; row <4; row++)
            {
                if (rows[row].Length != 4)
                    throw new Exception("Each transformation matrix row must have 4 numbers.");

                for (int col = 0; col < 4; col++)
                    matrix[row, col] = rows[row][col];
            }
            return matrix;
        }
        public class SceneFileDto
        {
            public List<SceneObjectDto> Objects { get; set; } = new List<SceneObjectDto>();
        }
        public class SceneObjectDto
        {
            public ObjectType Type { get; set; }
            public List<double> Size { get; set; } = new List<double>();
            public int Density { get; set; }
            public double[][] Transform { get; set; } = Array.Empty<double[]>();
        }
    }
}
