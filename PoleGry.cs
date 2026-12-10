using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace LaseryKraszery
{
    public partial class PoleGry : Form
    {
        private const int N = 8;          
        private const int Cell = 60;//wymiar pola w pikselach
        private const float Speed = 8f; //piksele na klatkę

        private enum State { Idle, Swapping, Reverting, Clearing, Falling }

        private class Tile
        {
            public int Type;
            public float X, Y;            
            public float Scale = 1f;
            public bool Clearing;
        }

        private static readonly Color[] Colors =
        {
        Color.Crimson, Color.DodgerBlue, Color.LimeGreen,
        Color.Gold, Color.MediumOrchid, Color.DarkOrange
        };

        private readonly Tile?[,] grid = new Tile?[N, N];//[kolumna, wiersz]
        private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };
        private readonly Random rnd = new();

        private State state = State.Idle;
        private Point? selected;
        private Point swapA, swapB;

        public int Score { get; private set; }

        public PoleGry()
        {
            InitializeComponent();
            
            DoubleBuffered = true;
            ResizeRedraw = true;

            FillInitialBoard();
            timer.Tick += (s, e) => Tick();
            timer.Start();
        }

        //Tworzenie planszy

        private void FillInitialBoard()
        {
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int type;
                    do
                    {
                        type = rnd.Next(Colors.Length);
                    }
                    while ((x >= 2 && grid[x - 1, y]!.Type == type && grid[x - 2, y]!.Type == type) ||
                           (y >= 2 && grid[x, y - 1]!.Type == type && grid[x, y - 2]!.Type == type));

                    grid[x, y] = new Tile { Type = type, X = x * Cell, Y = y * Cell };
                }
        }

        //Pętla rozgrywkowa

        private void Tick()
        {
            bool moving = Animate();
            Invalidate();
            if (moving) return;

            switch (state)
            {
                case State.Swapping:
                    if (MarkMatches()) state = State.Clearing;
                    else
                    {
                        Swap(swapA, swapB);          
                        state = State.Reverting;
                    }
                    break;

                case State.Reverting:
                    state = State.Idle;
                    break;

                case State.Clearing:
                    RemoveClearedAndDrop();
                    state = State.Falling;
                    break;

                case State.Falling:
                    state = MarkMatches() ? State.Clearing : State.Idle;
                    break;
            }
        }

       
        private bool Animate()
        {
            bool any = false;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    var t = grid[x, y];
                    if (t == null) continue;

                    if (t.Clearing)
                    {
                        if (t.Scale > 0f) { t.Scale = Math.Max(0f, t.Scale - 0.08f); any = true; }
                        continue;
                    }

                    any |= MoveToward(ref t.X, x * Cell);
                    any |= MoveToward(ref t.Y, y * Cell);
                }
            return any;
        }

        private static bool MoveToward(ref float value, float target)
        {
            float d = target - value;
            if (Math.Abs(d) <= Speed) { value = target; return false; }
            value += Math.Sign(d) * Speed;
            return true;
        }

        //logika planszy 

        private bool MarkMatches()
        {
            bool found = false;
            // poziom
            for (int y = 0; y < N; y++)            
                for (int x = 0; x < N - 2; x++)
                {
                    var a = grid[x, y]; var b = grid[x + 1, y]; var c = grid[x + 2, y];
                    if (a != null && b != null && c != null &&
                        a.Type == b.Type && b.Type == c.Type)
                    { a.Clearing = b.Clearing = c.Clearing = true; found = true; }
                }
            // pion
            for (int x = 0; x < N; x++)            
                for (int y = 0; y < N - 2; y++)
                {
                    var a = grid[x, y]; var b = grid[x, y + 1]; var c = grid[x, y + 2];
                    if (a != null && b != null && c != null &&
                        a.Type == b.Type && b.Type == c.Type)
                    { a.Clearing = b.Clearing = c.Clearing = true; found = true; }
                }

            return found;
        }

        private void RemoveClearedAndDrop()
        {
            for (int x = 0; x < N; x++)
            {
                // usuń zaznaczone
                for (int y = 0; y < N; y++)
                    if (grid[x, y]?.Clearing == true) { grid[x, y] = null; Score += 10; }

                // zsuwanie się bloków w dół
                int write = N - 1;
                for (int y = N - 1; y >= 0; y--)
                    if (grid[x, y] != null)
                    {
                        grid[x, write] = grid[x, y];
                        if (write != y) grid[x, y] = null;
                        write--;
                    }

                // dosypanie bloków
                int spawn = 1;
                for (int y = write; y >= 0; y--, spawn++)
                    grid[x, y] = new Tile
                    {
                        Type = rnd.Next(Colors.Length),
                        X = x * Cell,
                        Y = -spawn * Cell
                    };
            }
        }

        private void Swap(Point a, Point b)
        {
            (grid[a.X, a.Y], grid[b.X, b.Y]) = (grid[b.X, b.Y], grid[a.X, a.Y]);
        }

        //interakcja myszką

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (state != State.Idle) return;

            int x = e.X / Cell, y = e.Y / Cell;
            if (x < 0 || y < 0 || x >= N || y >= N) return;
            var clicked = new Point(x, y);

            if (selected == null)
            {
                selected = clicked;
            }
            else
            {
                var s = selected.Value;
                bool adjacent = Math.Abs(s.X - x) + Math.Abs(s.Y - y) == 1;

                if (adjacent)
                {
                    swapA = s; swapB = clicked;
                    Swap(swapA, swapB);
                    state = State.Swapping;
                    selected = null;
                }
                else
                {
                    selected = clicked;     
                }
            }
            Invalidate();
        }

        //Rysowanie w panelu

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // tło w szachownicę
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                    g.FillRectangle((x + y) % 2 == 0 ? Brushes.WhiteSmoke : Brushes.Gainsboro,
                                    x * Cell, y * Cell, Cell, Cell);

            // klocki
            foreach (var t in grid)
            {
                if (t == null || t.Scale <= 0f) continue;
                float size = (Cell - 12) * t.Scale;
                float offset = (Cell - size) / 2f;
                using var brush = new SolidBrush(Colors[t.Type]);
                g.FillEllipse(brush, t.X + offset, t.Y + offset, size, size);
                g.DrawEllipse(Pens.Black, t.X + offset, t.Y + offset, size, size);
            }

            // ramka zaznaczenia
            if (selected is Point p)
            {
                using var pen = new Pen(Color.Black, 3);
                g.DrawRectangle(pen, p.X * Cell + 1, p.Y * Cell + 1, Cell - 3, Cell - 3);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }
    }
}
