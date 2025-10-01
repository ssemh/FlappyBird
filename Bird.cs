using System.Drawing;

namespace FlappyBirdGame
{
    public class Bird
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Velocity { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        
        private const float Gravity = 0.5f;
        private const float JumpForce = -8f;
        private const float MaxVelocity = 10f;

        public Bird(int x, int y)
        {
            X = x;
            Y = y;
            Velocity = 0;
            Width = 30;
            Height = 30;
        }

        public void Update()
        {
            Velocity += Gravity;
            
            if (Velocity > MaxVelocity)
                Velocity = MaxVelocity;
            
            Y += Velocity;
        }

        public void Jump()
        {
            Velocity = JumpForce;
        }

        public void Draw(Graphics g)
        {
            using var birdBrush = new SolidBrush(Color.Gold);
            using var eyeBrush = new SolidBrush(Color.Black);
            using var wingBrush = new SolidBrush(Color.LightYellow);
            using var beakBrush = new SolidBrush(Color.Orange);
            using var birdPen = new Pen(Color.Orange, 2) { LineJoin = System.Drawing.Drawing2D.LineJoin.Round };
            
            g.FillEllipse(birdBrush, X, Y, Width, Height);
            g.DrawEllipse(birdPen, X, Y, Width, Height);

            g.FillEllipse(eyeBrush, X + 20, Y + 8, 6, 6);

            Point[] beak = new Point[]
            {
                new Point((int)X + Width, (int)Y + 12),
                new Point((int)X + Width + 8, (int)Y + 10),
                new Point((int)X + Width + 8, (int)Y + 16)
            };
            g.FillPolygon(beakBrush, beak);

            g.FillEllipse(wingBrush, X + 5, Y + 5, 15, 20);
        }

    }
}

