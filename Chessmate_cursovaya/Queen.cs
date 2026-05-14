using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess_cursovaya
{
    internal class Queen : Figure
    {
        public override char Symbol { get; set; } = '\u2655';
        public override string Typefigure { get; set; } = "Queen";
        public override string WriteTypefigure { get; set; } = "Q";

        public Queen(int color) : base(color)
        {
        }
        public override List<Point> ValidMoves(Point pos, Figure[,] board)
        {
            List<Point> p = new List<Point>();
            int x = pos.X;
            int y = pos.Y;

            bool Addp(int x0, int y0)
            {
                if (board[y0, x0] == null) { p.Add(new Point(x0, y0)); }
                else
                {
                    if (this.Color != board[y0, x0].Color) { p.Add(new Point(x0, y0)); }
                    return true;
                }
                return false;
            }

            for (int i = x + 1; i < 8; i++) { if (Addp(i, y)) break; }
            for (int i = x - 1; i >= 0; i--) { if (Addp(i, y)) break; }
            for (int k = y + 1; k < 8; k++) { if (Addp(x, k)) break; }
            for (int k = y - 1; k >= 0; k--) { if (Addp(x, k)) break; }

            for (int i = x + 1, k = y + 1; i < 8 && k < 8; i++, k++) { if (Addp(i, k)) break; }
            for (int i = x + 1, k = y - 1; i < 8 && k >= 0; i++, k--) { if (Addp(i, k)) break; }
            for (int i = x - 1, k = y + 1; i >= 0 && k < 8; i--, k++) { if (Addp(i, k)) break; }
            for (int i = x - 1, k = y - 1; i >= 0 && k >= 0; i--, k--) { if (Addp(i, k)) break; }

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

            bool Addp(int x0, int y0)
            {
                if (board[y0, x0] == null) { p.Add(new Point(x0, y0)); }
                else
                {
                    p.Add(new Point(x0, y0));
                    if (board[y0, x0].Typefigure == "King" && board[y0, x0].Color != this.Color) return false;
                    return true;
                }
                return false;
            }
            for (int i = x + 1, k = y + 1; i < 8 && k < 8; i++, k++) { if (Addp(i, k)) break; }
            for (int i = x + 1, k = y - 1; i < 8 && k >= 0; i++, k--) { if (Addp(i, k)) break; }
            for (int i = x - 1, k = y + 1; i >= 0 && k < 8; i--, k++) { if (Addp(i, k)) break; }
            for (int i = x - 1, k = y - 1; i >= 0 && k >= 0; i--, k--) { if (Addp(i, k)) break; }

            for (int i = x + 1; i < 8; i++) { if (Addp(i, y)) break; }
            for (int i = x - 1; i >= 0; i--) { if (Addp(i, y)) break; }
            for (int k = y + 1; k < 8; k++) { if (Addp(x, k)) break; }
            for (int k = y - 1; k >= 0; k--) { if (Addp(x, k)) break; }
            return p;
        }
    }
}
