using Chessmate_cursovaya;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Chess_cursovaya
{
    internal partial class MainForm : Form
    {
        private Chessboard chessBoard = new Chessboard();
        private int cellsize = 70;
        bool flag = false;
        Point pastPoint;
        Point lastPoint;
        int x = 0, y = 0;
        Figure choosefigure;

        public MainForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(200,200,200);
            Form f = new Start();
            f.ShowDialog();
            this.Visible = true;
            chessBoard.InitializeBoard();
            DrawBoard();
        }

        public void DrawBoard()
        {
            Graphics g = panel1.CreateGraphics();

            chessBoard.DrawBoard(g);

            Graphics g3 = panel3.CreateGraphics();
            Rectangle rect3 = new Rectangle(0, 0, panel3.Width, 50);
            SolidBrush brush3 = new SolidBrush(Color.FromArgb(150, 150, 150));
            g3.FillRectangle(brush3, rect3);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        public void Restart()
        {
            chessBoard.InitializeBoard();
            DrawBoard();
            listBox1.Items.Clear();
            chessBoard.CurrentPlayer = 1;
            chessBoard.Mat = false;
            chessBoard.Pat = false;
            chessBoard.Draw = false;
            chessBoard.Movenumber = 0;
            label1.Text = "Ходят: Белые";
        }
        private void panel4_MouseUp(object sender, MouseEventArgs e)
        {
            x = e.X / cellsize;
            chessBoard.ChangeFigure(x, chessBoard.LastPos);
            panel4.Visible = false;
            DrawBoard();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Restart();
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!(panel4.Visible))
            {
                pastPoint = new Point(x, y);
                x = e.X / cellsize;
                y = e.Y / cellsize;
                lastPoint = new Point(x, y);
                Graphics g = panel1.CreateGraphics();
                if (flag)
                {
                    chessBoard.MoveFigure(pastPoint, lastPoint, label1, listBox1, panel4);
                    DrawBoard();
                    chessBoard.DrawCheck(g);
                    flag = false;

                    if (chessBoard.Mat)
                    {
                        Form f = new Restart(chessBoard.GetFigure(lastPoint.X, lastPoint.Y).Color, 1);
                        f.ShowDialog();
                        Restart();
                    }
                    if (chessBoard.Pat || chessBoard.Draw)
                    {
                        Form f = new Restart(chessBoard.GetFigure(lastPoint.X, lastPoint.Y).Color, 0);
                        f.ShowDialog();
                        Restart();
                    }

                }
                else
                {
                    choosefigure = chessBoard.GetFigure(x, y);
                    if (choosefigure != null && chessBoard.CurrentPlayer == choosefigure.Color)
                    {
                        Rectangle rect = new Rectangle(x * cellsize, y * cellsize, cellsize, cellsize);
                        Pen pen = new Pen(Color.FromArgb(255, 255, 0), 5);
                        g.DrawRectangle(pen, rect);
                        flag = true;
                        chessBoard.DrawValidMove(choosefigure, new Point(x, y), g);
                    }
                }
            }

        }
    }
}
    