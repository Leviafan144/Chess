using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Chess_cursovaya
{
    internal class Pawn : Figure
    {
        public override char Symbol { get; set; } = '\u2659';
        public override string Typefigure { get; set; } = "Pawn";

        public override string WriteTypefigure { get; set; } = "";

        public Pawn(int color) : base(color)
        {
        }

        public override List<Point> ValidMoves(Point pos, Figure[,] board)
        {
            List<Point> points = new List<Point>();
            int x = pos.X;
            int y = pos.Y;

            void Addp(int x0, int y0)
            {
                if (board[y0, x0] == null) points.Add(new Point(x0, y0));
            }

            void Addpeat(int x0, int y0)
            {
                Figure f1 = board[y0, x0];
                Figure f2;
                if (this.Color == 0) f2 = board[y0 + 1, x0];
                else f2 = board[y0 - 1, x0];
                if (f1 != null && this.Color != f1.Color)
                {
                    points.Add(new Point(x0, y0));
                }
                if (f1 == null && f2 != null && f2 == board[LastMove.Y, LastMove.X] && f2.Typefigure == "Pawn" && Figure.LastMoveCount == 2)
                {
                    points.Add(new Point(x0, y0));
                }
            }

            if (this.Color == 1)
            {
                if (y != 7) Addp(x, y + 1);
                if (y == 1 && board[2,x] == null) Addp(x, y + 2);
                if (y != 7 && x != 7) Addpeat(x + 1, y + 1);
                if (y != 7 && x != 0) Addpeat(x - 1, y + 1);

            }
            else
            {
                if (y != 0) Addp(x, y - 1);
                if (y == 6 && board[5,x] == null) Addp(x, y - 2);
                if (y != 0 && x != 0) Addpeat(x - 1, y - 1);
                if (y != 0 && x != 7) Addpeat(x + 1, y - 1);

            }

            List<Point> result = new List<Point>();
            foreach (Point p in points)
            {
                if (CheckMove(this.Color, new Point(x, y), p, board))
                    result.Add(p);
            }

            return result;
        }

        public override List<Point> AttackPoints(Point pos, Figure[,] board)
        {
            List<Point> points = new List<Point>();
            int x = pos.X;
            int y = pos.Y;
            if (this.Color == 1)
            {
                if (y != 7 && x != 7) points.Add(new Point(x + 1, y + 1));
                if (y != 7 && x != 0) points.Add(new Point(x - 1, y + 1));
            }
            else
            {
                if (y != 0 && x != 7) points.Add(new Point(x + 1, y - 1));
                if (y != 0 && x != 0) points.Add(new Point(x - 1, y - 1));
            }
            return points;
        }
    }
}

