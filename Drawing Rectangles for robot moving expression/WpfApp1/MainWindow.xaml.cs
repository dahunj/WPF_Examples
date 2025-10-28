using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace TranslucentRects
{
    public partial class MainWindow : Window
    {
        private readonly List<Particle> _particles = new List<Particle>();
        private readonly Random _rnd = new Random();
        private readonly DispatcherTimer _timer;

        private const int RectCount = 35;      // 네모 개수
        private const double MinSize = 20;     // 최소 크기
        private const double MaxSize = 110;    // 최대 크기
        private const double MaxSpeed = 180;   // px/s

        private DateTime _prev = DateTime.UtcNow;

        public MainWindow()
        {
            InitializeComponent();

            Loaded += OnLoaded;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(16); // ~60 FPS
            _timer.Tick += OnTick;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            CreateRectangles();
            _timer.Start();
        }

        private void CreateRectangles()
        {
            Stage.Children.Clear();
            _particles.Clear();

            double w = Math.Max(100, Stage.ActualWidth);
            double h = Math.Max(100, Stage.ActualHeight);

            for (int i = 0; i < RectCount; i++)
            {
                double size = Lerp(MinSize, MaxSize, Next01());
                Rectangle rect = new Rectangle();
                rect.Width = size;
                rect.Height = size;
                rect.RadiusX = size * 0.15;  // 살짝 둥글게
                rect.RadiusY = size * 0.15;
                rect.Fill = new SolidColorBrush(RandomColor(96, 170)); // 반투명 채우기
                rect.Stroke = new SolidColorBrush(Color.FromArgb(140, 255, 255, 255));
                rect.StrokeThickness = 1.2;

                // 시작 위치
                double x = Next01() * Math.Max(1, w - size);
                double y = Next01() * Math.Max(1, h - size);

                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                Stage.Children.Add(rect);

                // 임의의 속도(방향+크기)
                double speed = 40 + Next01() * (MaxSpeed - 40);
                double angle = Next01() * Math.PI * 2.0;
                double vx = Math.Cos(angle) * speed;
                double vy = Math.Sin(angle) * speed;

                _particles.Add(new Particle(rect, vx, vy));
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (Stage.ActualWidth < 1 || Stage.ActualHeight < 1) return;

            DateTime now = DateTime.UtcNow;
            double dt = (now - _prev).TotalSeconds;
            if (dt <= 0 || dt > 0.25) dt = 1.0 / 60.0; // 큰 프레임 점프 방지
            _prev = now;

            double w = Stage.ActualWidth;
            double h = Stage.ActualHeight;

            for (int i = 0; i < _particles.Count; i++)
            {
                Particle p = _particles[i];

                double x = Canvas.GetLeft(p.Rect);
                double y = Canvas.GetTop(p.Rect);
                double rW = p.Rect.Width;
                double rH = p.Rect.Height;

                // 이동
                x += p.Vx * dt;
                y += p.Vy * dt;

                // 경계 튕김
                if (x <= 0)
                {
                    x = 0;
                    p.Vx = Math.Abs(p.Vx);
                }
                else if (x + rW >= w)
                {
                    x = w - rW;
                    p.Vx = -Math.Abs(p.Vx);
                }

                if (y <= 0)
                {
                    y = 0;
                    p.Vy = Math.Abs(p.Vy);
                }
                else if (y + rH >= h)
                {
                    y = h - rH;
                    p.Vy = -Math.Abs(p.Vy);
                }

                Canvas.SetLeft(p.Rect, x);
                Canvas.SetTop(p.Rect, y);
            }
        }

        // 창 드래그 이동
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try { DragMove(); } catch { /* ignore */ }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private double Next01()
        {
            return _rnd.NextDouble();
        }

        private static double Lerp(double a, double b, double t)
        {
            return a + (b - a) * t;
        }

        private Color RandomColor(byte aMin, byte aMax)
        {
            byte a = (byte)_rnd.Next(aMin, aMax + 1);
            byte r = (byte)_rnd.Next(40, 256);
            byte g = (byte)_rnd.Next(40, 256);
            byte b = (byte)_rnd.Next(40, 256);
            return Color.FromArgb(a, r, g, b);
        }

        private sealed class Particle
        {
            public Rectangle Rect { get; private set; }
            public double Vx { get; set; }
            public double Vy { get; set; }

            public Particle(Rectangle rect, double vx, double vy)
            {
                Rect = rect;
                Vx = vx;
                Vy = vy;
            }
        }
    }
}