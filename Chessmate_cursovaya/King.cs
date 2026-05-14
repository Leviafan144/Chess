using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Chess_cursovaya
{
    internal class King : Figure
    {
        public override char Symbol { get; set; } = '\u2654';
        public override string Typefigure { get; set; } = "King";
        public override string WriteTypefigure { get; set; } = "K";


        public King(int color) : base(color)
        {
        }
        public override List<Point> ValidMoves(Point pos, Figure[,] board)
        {
            List<Point> p = new List<Point>();
            void Addp(int x0, int y0)
            {
                if (!(board[y0, x0] != null && this.Color == board[y0, x0].Color))
                {
                    Point point = new Point(x0, y0);
                    p.Add(point);
                }
            }

            int x = pos.X;
            int y = pos.Y;
            if (y != 7)
            {
                Addp(x, y + 1);
                if (x != 7) { Addp(x+1, y + 1); }
                if (x != 0) { Addp(x-1, y + 1); }
            }
            if (y != 0)
            {
                Addp(x, y - 1);
                if (x != 7) { Addp(x +1, y - 1); }
                if (x != 0) { Addp(x - 1, y - 1); }
            }
            if (x != 0) Addp(x - 1, y);
            if (x != 7) Addp(x + 1, y);

            if (!CheckCheck(this.Color, board) && (this.Color == 0 && !Kingblackmove || this.Color == 1 && !Kingwhitemove))
            {
                Figure rook1 = board[y, 0];
                Figure rook2 = board[y, 7];
                if (!(this.GiveAllCell((this.Color+1) %2, board).Contains(new Point(2,y))) && board[y,1] == null && board[y, 2] == null && rook1 != null && rook1.Typefigure == "Rook" && rook1.Color == this.Color) Addp(x - 2, y);
                if (!(this.GiveAllCell((this.Color+1) %2 , board).Contains(new Point(4, y))) && board[y, 5] == null && board[y, 6] == null && board[y, 4] == null && rook2 != null && rook2.Typefigure == "Rook" && rook2.Color == this.Color) Addp(x + 2, y);
            }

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
            void Addp(int x0, int y0)
            {
                if (!(board[y0, x0] != null && this.Color == board[y0, x0].Color))
                {
                    Point point = new Point(x0, y0);
                    p.Add(point);
                }
            }

            int x = pos.X;
            int y = pos.Y;
            if (y != 7)
            {
                Addp(x, y + 1);
                if (x != 7) { Addp(x + 1, y + 1); }
                if (x != 0) { Addp(x - 1, y + 1); }
            }
            if (y != 0)
            {
                Addp(x, y - 1);
                if (x != 7) { Addp(x + 1, y - 1); }
                if (x != 0) { Addp(x - 1, y - 1); }
            }
            if (x != 0) Addp(x - 1, y);
            if (x != 7) Addp(x + 1, y);
            return p;
        }

    }
}
