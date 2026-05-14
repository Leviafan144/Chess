using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess_cursovaya
{
    internal class Knight : Figure
    {
        public override char Symbol { get; set; } = '\u2658';
        public override string Typefigure { get; set; } = "Knight";
        public override string WriteTypefigure { get; set; } = "N";

        public Knight(int color) : base(color)
        {
        }
        public override List<Point> ValidMoves(Point pos, Figure[,] board)
        {
            List<Point> p = new List<Point>();
            int x = pos.X;
            int y = pos.Y;

            void Addp(int x0, int y0)
            {
                if (!(board[y0, x0] != null && this.Color == board[y0, x0].Color))
                {
                    p.Add(new Point(x0, y0));
                }
            }
            if (x != 0 && y != 0 && y!=1) {Addp(x - 1, y - 2);}
            if (x != 0 && y != 0 && x != 1) {Addp(x - 2, y - 1);}
            if (x != 7 && y != 7 && y != 6) {Addp(x + 1, y + 2);}
            if (x != 7 && y != 7 && x != 6) {Addp(x + 2, y + 1);}
            if (x != 0 && y != 7 && y != 6) {Addp(x - 1, y + 2);}
            if (y != 7 && x != 0 && x != 1) {Addp(x - 2, y + 1);}
            if (y != 0 && x != 7 && y!=1) {Addp(x + 1, y - 2);}
            if (y != 0 && x != 7 && x != 6) {Addp(x + 2, y - 1);}

            List<Point> result = new List<Point>();
            foreach (Point p0 in p)
            {
                if (CheckMove(this.Color, new Point(x, y), p0, board))
                    result.Add(p0);
            }

            return result;
        }

        public override List<Point> AttackPoints(Point pos, Figure[,] board)
        {
            List<Point> p = new List<Point>();
            int x = pos.X;
            int y = pos.Y;

            if (x != 0 && y != 0 && y != 1) { p.Add(new Point(x - 1, y - 2)); }
            if (x != 0 && y != 0 && x != 1) { p.Add(new Point(x - 2, y - 1)); }
            if (x != 7 && y != 7 && y != 6) { p.Add(new Point(x + 1, y + 2)); }
            if (x != 7 && y != 7 && x != 6) { p.Add(new Point(x + 2, y + 1)); }
            if (x != 0 && y != 7 && y != 6) { p.Add(new Point(x - 1, y + 2)); }
            if (y != 7 && x != 0 && x != 1) { p.Add(new Point(x - 2, y + 1)); }
            if (y != 0 && x != 7 && y != 1) { p.Add(new Point(x + 1, y - 2)); }
            if (y != 0 && x != 7 && x != 6) { p.Add(new Point(x + 2, y - 1)); }

            return p;
        }
    }
}
