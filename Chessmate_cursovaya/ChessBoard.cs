using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Chess_cursovaya
{
    internal class Chessboard
    {
        Figure[,] board;
        Figure[] figures = new Figure[4];
        int movenumber = 0;
        private int cellsize = 70;
        public int CurrentPlayer { get; set; }
        public int Movenumber { get=>movenumber; set=>movenumber = value; }
        public bool Mat { get; set; } = false;
        public bool Pat { get; set; } = false;
        public bool Draw { get; set; } = false;
        public Point LastPos { get; set; }
        public Chessboard()
        {
            board = new Figure[8, 8];
            CurrentPlayer = 1;
            InitializeBoard();
        }

        public void InitializeBoard()
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    board[r,c] = null;

            board[0, 0] = new Rook(1);
            board[0, 7] = new Rook(1);
            board[0, 1] = new Knight(1);
            board[0, 6] = new Knight(1);
            board[0, 2] = new Bishop(1);
            board[0, 5] = new Bishop(1);
            board[0, 3] = new King(1);
            board[0, 4] = new Queen(1);

            for (int c = 0; c < 8; c++)
                board[1,c] = new Pawn(1);

            for (int c = 0; c < 8; c++)
                board[6,c] = new Pawn(0);

            board[7,7] = new Rook(0);
            board[7, 0] = new Rook(0);
            board[7, 1] = new Knight(0);
            board[7, 6] = new Knight(0);
            board[7, 2] = new Bishop(0);
            board[7, 5] = new Bishop(0);
            board[7, 3] = new King(0);
            board[7, 4] = new Queen(0);
        }

        public void SwitchPlayer(System.Windows.Forms.Label label)
        {
            if (CurrentPlayer == 1)
            {
                label.Text = "Ходят: Черные";
            }
            else
            {
                label.Text = "Ходят: Белые";
            }
            CurrentPlayer = (CurrentPlayer+1)%2;

        }

        public void Draw_panel4(int color, Panel panel)
        {
            panel.Visible = true;
            figures[0] = new Queen(color);
            figures[1] = new Rook(color);
            figures[2] = new Knight(color);
            figures[3] = new Bishop(color);
            Graphics g = panel.CreateGraphics();
            for (int i=0;  i < 4; i++)
            {
                Rectangle rect = new Rectangle(i * cellsize, 0, cellsize, cellsize);
                SolidBrush brush1 = new SolidBrush(Color.FromArgb(120, 70, 0));
                SolidBrush brush2 = new SolidBrush(Color.FromArgb(200, 150, 100));
                if (i % 2 == 1) g.FillRectangle(brush1, rect);
                else g.FillRectangle(brush2, rect);
                figures[i].Draw(g, i * cellsize + 10, 0);
            }
        }

        public void ChangeFigure(int i, Point p)
        {
            board[p.Y, p.X] = figures[i];
        }

        public void DrawBoard(Graphics g)
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    Rectangle rect = new Rectangle(c * cellsize, r * cellsize, cellsize, cellsize);
                    SolidBrush brush1 = new SolidBrush(Color.FromArgb(120, 70, 0));
                    SolidBrush brush2 = new SolidBrush(Color.FromArgb(200, 150, 100));
                    if ((r + c) % 2 == 1)
                    {
                        g.FillRectangle(brush1, rect);
                    }
                    else
                    {
                        g.FillRectangle(brush2, rect);
                    }
                    if (board[r, c] != null)
                    {
                        board[r, c].Draw(g, 5 + c * cellsize, 10 + r * cellsize);
                    }
                }
        }

        public string ConvertPoint(Point p)
        {
            string s = "";
            switch (p.X)
            {
                case 7:
                    s += "a";
                    break;
                case 6:
                    s += "b";
                    break;
                case 5:
                    s += "c";
                    break;
                case 4:
                    s += "d";
                    break;
                case 3:
                    s += "e";
                    break;
                case 2:
                    s += "f";
                    break;
                case 1:
                    s += "g";
                    break;
                case 0:
                    s += "h";
                    break;
            }
            return s + $"{p.Y+1}";
        }

        public void WriteMove(ListBox listBox, Figure f1, Point p1, Point p2, Figure f2)
        {
            string ftype = f1.WriteTypefigure;

            string str1;
            string str2;

            movenumber++;

            string del1 = "Х";
            string del2 = "";

            if (f2 == null) del1 = "-";
            if (CheckMate((f1.Color + 1) % 2)) del2 = "#";
            else if (f1.CheckCheck((f1.Color + 1) % 2, board)) del2 = "+";


                    if (movenumber % 2 == 0)
                    {
                        str2 = $"{movenumber / 2}.{ftype} {ConvertPoint(p1)}{del1}{ConvertPoint(p2)}{del2} ";
                if (f1.Typefigure == "King")
                    if (p1.X - p2.X == 2) { str2 = $"{movenumber / 2}.0-0 "; }
                    else if (p1.X - p2.X == -2) { str2 = $"{movenumber / 2}.0-0-0 "; }
                listBox.Items[movenumber / 2 - 1] = listBox.Items[movenumber / 2 - 1] + str2;
                    }
                    else
                    {
                        str1 = $"{movenumber / 2 + 1}.{ftype} {ConvertPoint(p1)}{del1}{ConvertPoint(p2)}{del2} ";
                if (f1.Typefigure == "King")
                    if (p1.X - p2.X == 2) { str1 = $"{movenumber / 2 + 1}.0-0 "; }
                    else if (p1.X - p2.X == -2) { str1 = $"{movenumber / 2 + 1}.0-0-0 "; }
                listBox.Items.Add(str1);
                    }
        }

        public void MoveFigure(Point p1, Point p2, System.Windows.Forms.Label label, ListBox listBox, Panel panel)
        {
            Figure f1 = board[p1.Y, p1.X];
            Figure f2 = board[p2.Y, p2.X];
            
            List<Point> points = f1.ValidMoves(p1, board);

            foreach (Point p in points)
            {
                if (p == p2)
                {
                    if (f1.Typefigure == "King")
                    {
                        if (f1.Color == 0) Figure.Kingblackmove = true;
                        else Figure.Kingwhitemove = true;


                        if (p2.X - p1.X < -1)
                        {
                            board[p1.Y, 2] = board[p1.Y, 0];
                            board[p1.Y, 0] = null;
                        }
                        else if (p2.X - p1.X > 1)
                        {
                            board[p1.Y, 4] = board[p1.Y, 7];
                            board[p1.Y, 7] = null;
                        }
                    }
                    board[p2.Y, p2.X] = board[p1.Y, p1.X];
                    board[p1.Y, p1.X] = null;
                    if (f1.Typefigure == "Pawn" && f2 == null)
                    {
                        if (CurrentPlayer == 1) board[p2.Y-1, p2.X] = null;
                        else board[p2.Y + 1, p2.X] = null;
                    }
                    if (f1.Typefigure == "Pawn" && (p2.Y == 7 || p2.Y == 0))
                    {
                        Draw_panel4(f1.Color, panel);
                    }
                    SwitchPlayer(label);
                    WriteMove(listBox, f1, p1, p2, f2);
                    LastPos = p2;
                    Figure.LastMove = p2;
                    Figure.LastMoveCount = Math.Abs(p1.Y - p2.Y);
                }
            }
            if (CheckMate((f1.Color + 1) % 2))
            {
                if (f1.CheckCheck((f1.Color + 1) % 2, board)) Mat = true;
                else Pat = true;
            }
            if (CheckDraw()) Draw = true;
        }
        
        
        public bool DrawCheck(Graphics g)
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    Figure f = board[r, c];
                    if (f != null && f.Typefigure == "King" && f.CheckCheck(f.Color, board))
                {
                    Rectangle rectc = new Rectangle(c * 70, r * 70, 70, 70);
                    Pen pen = new Pen(Color.FromArgb(255, 0, 0), 5);
                    g.DrawRectangle(pen, rectc);
                    return true;
                }
            }
            return false;
        }


        public Figure GetFigure(int x, int y)
        {
            if (0<=x && x<8 &&  0<=y && y<8) return board[y,x];
            return null;
        }
        
        public void DrawValidMove(Figure figure, Point pos, Graphics g) 
        {
            List<Point> points = figure.ValidMoves(pos, board);

            foreach (Point p in points)
            {
                Pen pen = new Pen(Color.FromArgb(150,0,255,0), 5);
                Rectangle rect = new Rectangle(p.X*70, p.Y*70, 70,70);
                g.DrawRectangle(pen, rect);
            }
        }

        public bool CheckMate(int color)
        {
            bool flag = false;
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Figure f = board[r,c];
                    if (f != null && f.Color == color)
                    {
                        if (f.ValidMoves(new Point(c, r), board).Count != 0)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (flag) break;
            }
            return !flag;
        }
        public bool CheckDraw()
        {
            List<Figure> figures = new List<Figure>();
            foreach (Figure f in board)
            {
                if (f != null && (f.Typefigure == "Pawn" || f.Typefigure == "Queen" || f.Typefigure == "Rook"))
                {
                    return false;
                }
            }
            return true;
        }
    }

}
