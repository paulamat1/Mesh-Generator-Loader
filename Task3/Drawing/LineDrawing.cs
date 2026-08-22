using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Task3.Drawing
    {
        public class LineDrawing
        {
            private readonly Action<int, int, Color> putPixel;

            public LineDrawing(Action<int, int, Color> putPixel)
            {
                this.putPixel = putPixel;
            }
            public void DrawLineMidpoint(int x0, int y0, int x1, int y1, Color color)
            {
                int dx = x1 - x0;
                int dy = y1 - y0;

                int sx = dx >= 0 ? 1 : -1;
                int sy = dy >= 0 ? 1 : -1;

                dx = Math.Abs(dx);
                dy = Math.Abs(dy);

                int x = x0;
                int y = y0;

                putPixel(x, y, color);

                if (dx >= dy)
                {
                    int d = 2 * dy - dx;
                    for (int i = 0; i < dx; i++)
                    {
                        x += sx;
                        if (d > 0)
                        {
                            y += sy;
                            d -= 2 * dx;
                        }
                        d += 2 * dy;
                        putPixel(x, y, color);
                    }
                }
                else
                {
                    int d = 2 * dx - dy;
                    for (int i = 0; i < dy; i++)
                    {
                        y += sy;
                        if (d > 0)
                        {
                            x += sx;
                            d -= 2 * dy;
                        }
                        d += 2 * dx;
                        putPixel(x, y, color);
                    }
                }
            }
        }
    }
