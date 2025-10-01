using System.Drawing;

namespace FlappyBirdGame
{
    public class Pipe
    {
        public float X { get; set; }
        public int Width { get; set; }
        public int TopHeight { get; set; }
        public int Gap { get; set; }
        public int BottomY { get; set; }
        
        private float Speed { get; set; }

        public Pipe(int x, int topHeight, int gap, float speed = 14f)
        {
            X = x;
            Width = 50;
            TopHeight = topHeight;
            Gap = gap;
            BottomY = topHeight + gap;
            Speed = speed;
        }

        public void Update()
        {
            X -= Speed;
        }

        public void UpdateSpeed(float newSpeed)
        {
            Speed = newSpeed;
        }


        public void Draw(Graphics g)
        {
            using var pipeBrush = new SolidBrush(Color.ForestGreen);
            using var capBrush = new SolidBrush(Color.DarkGreen);
            using var pipePen = new Pen(Color.DarkGreen, 4) { LineJoin = System.Drawing.Drawing2D.LineJoin.Round };
            
            g.FillRectangle(pipeBrush, X, 0, Width, TopHeight);
            g.DrawRectangle(pipePen, X, 0, Width, TopHeight);
            
            g.FillRectangle(pipeBrush, X, BottomY, Width, 600 - BottomY);
            g.DrawRectangle(pipePen, X, BottomY, Width, 600 - BottomY);
            
            g.FillRectangle(capBrush, X - 5, TopHeight - 20, Width + 10, 20);
            g.FillRectangle(capBrush, X - 5, BottomY, Width + 10, 20);
        }

    }
}

