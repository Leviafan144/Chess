using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Chess_cursovaya
{
    internal class Figure
    {

        public virtual char Symbol { get; set; }
        public virtual string Typefigure { get; set; }
        public virtual string WriteTypefigure { get; set; }
        public int Color { get; set; }
        public static bool Kingblackmove { get; set; } = false;
        public static bool Kingwhitemove { get; set; } = false;
        public static int LastMoveCount { get; set; }
        public static Point LastMove { get; set; }

        public Figure(int color)
        {
            Color = color;
        }

        public void Draw(Graphics g, int x, int y)
        {
            Brush brush;
            if (Color == 1)
            {
                brush = new SolidBrush(System.Drawing.Color.FromArgb(255, 255, 255));
            }
            else
            {
                brush = new SolidBrush(System.Drawing.Color.FromArgb(0, 0, 0));
            }
            Font font = new Font("Microsoft Sans Serif", 30F);
            g.DrawString(Symbol.ToString(), font, brush, x, y);
        }

        public virtual List<Point> ValidMoves(Point pos, Figure[,] board)
        {
            return null;
        }

        public virtual List<Point> AttackPoints(Point pos, Figure[,] board)
        {
            return null;
        }

        public bool CheckMove(int color, Point start, Point finish, Figure[,] board)
        {
            Figure f1 = null, f2 = null;
            f1 = board[finish.Y, finish.X];
            f2 = board[start.Y, start.X];
            board[finish.Y, finish.X] = board[start.Y, start.X];
            board[start.Y, start.X] = null;
            bool flag = !CheckCheck(color, board);
            board[start.Y, start.X] = f2;
            board[finish.Y, finish.X] = f1;
            return flag;
        }

        public List<Point> GiveAllCell(int color, Figure[,] board)
        {
            List<Point> points = new List<Point>();
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    Figure f = board[r, c];
                    if (f != null && f.Color == color)
                    {
                        points.AddRange(f.AttackPoints(new Point(c, r), board));
                    }
                }
            return points;
        }
        public bool CheckCheck(int color, Figure[,] board)
        {
            List<Point> whitepoints = GiveAllCell(1, board);
            List<Point> blackpoints = GiveAllCell(0, board);
            if (color == 0)
            {
                foreach (Point p in whitepoints)
                {
                    Figure f = board[p.Y, p.X];
                    if (f != null && f.Typefigure == "King" && f.Color == 0)
                    {
                        return true;
                    }
                }
            }
            else
            {
                foreach (Point p in blackpoints)
                {
                    Figure f = board[p.Y, p.X];
                    if (f != null && f.Typefigure == "King" && f.Color == 1)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
