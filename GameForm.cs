using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBirdGame
{
    public partial class GameForm : XtraForm
    {
        private System.Windows.Forms.Timer gameTimer = null!;
        private Bird bird = null!;
        private List<Pipe> pipes = null!;
        private int score;
        private bool gameRunning;
        private Random random = null!;

        public GameForm()
        {
            InitializeGame();
            this.IconOptions.ShowIcon = false;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | 
                         ControlStyles.UserPaint | 
                         ControlStyles.DoubleBuffer | 
                         ControlStyles.ResizeRedraw, true);
        }
        private void InitializeGame()
        {
            this.Text = "Flappy Bird";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;

            bird = new Bird(100, 200);
            pipes = new List<Pipe>();
            score = 0;
            gameRunning = false;
            random = new Random();
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimer_Tick;

            SetupControls();
        }
        private void SetupControls()
        {
            var scoreLabelControl = new LabelControl
            {
                Text = "Skor: 0 | Hız: 4.0",
                Location = new Point(50, 50),
                Size = new Size(200, 20),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            scoreLabelControl.Name = "scoreLabelControl";
            this.Controls.Add(scoreLabelControl);
            var startSimpleButton = new SimpleButton
            {
                Text = "BAŞLA",
                Location = new Point(350, 500),
                Size = new Size(100, 40),
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            startSimpleButton.Click += StartSimpleButton_Click;
            startSimpleButton.Name = "startSimpleButton";
            this.Controls.Add(startSimpleButton);

            var restartSimpleButton = new SimpleButton
            {
                Text = "YENİDEN",
                Location = new Point(250, 500),
                Size = new Size(100, 40),
                Font = new Font("Arial", 12, FontStyle.Bold),
                Enabled = false
            };
            restartSimpleButton.Click += RestartSimpleButton_Click;
            restartSimpleButton.Name = "restartSimpleButton";
            this.Controls.Add(restartSimpleButton);
            var instructionLabelControl = new LabelControl
            {
                Text = "SPACE tuşuna basarak kuşu uçurun!",
                Location = new Point(250, 450),
                Size = new Size(300, 20),
                Font = new Font("Arial", 10),
                ForeColor = Color.Gray
            };
            this.Controls.Add(instructionLabelControl);
        }
        private void StartSimpleButton_Click(object? sender, EventArgs e)
        {
            StartGame();
        }
        private void RestartSimpleButton_Click(object? sender, EventArgs e)
        {
            RestartGame();}
        private void StartGame()
        {
            gameRunning = true;
            gameTimer.Start();
            GetButton("restartSimpleButton").Enabled = false;
            GetButton("startSimpleButton").Enabled = false;
        }
        private void RestartGame()
        {
            bird = new Bird(100, 200);
            pipes.Clear();
            score = 0;
            gameRunning = true;
            gameTimer.Start();
            GetButton("restartSimpleButton").Enabled = false;
            GetButton("startSimpleButton").Enabled = false;
            UpdateScore();
        }
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (!gameRunning) return;
            bird.Update();
            UpdatePipes();
            if (CheckCollision())
            {
                GameOver();
                return;
            }
            UpdateScore();
            this.Invalidate();
        }
        private void UpdatePipes()
        {
            float currentSpeed = CalculateSpeed();
            float minDistance = 200 + (currentSpeed * 15);   
            if (pipes.Count == 0 || pipes.Last().X < this.Width - minDistance)
            {
                int gap = 150;
                int pipeHeight = random.Next(100, this.Height - gap - 100);
                pipes.Add(new Pipe(this.Width, pipeHeight, gap, currentSpeed));
            }
            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                pipes[i].UpdateSpeed(currentSpeed);
                pipes[i].Update();
                if (pipes[i].X < -50)
                {
                    pipes.RemoveAt(i);
                    score++;
                }
            }
        }
        private float CalculateSpeed()
        {
            float baseSpeed = 4f;
            float speedIncrease = (score / 10) * 0.5f;
            return baseSpeed + speedIncrease;
        }
        private bool CheckCollision()
        {
            if (bird.Y < 0 || bird.Y > this.Height - 50)
                return true;
            foreach (var pipe in pipes)
            {
                if (bird.X + bird.Width > pipe.X && bird.X < pipe.X + pipe.Width)
                {
                    if (bird.Y < pipe.TopHeight || bird.Y + bird.Height > pipe.TopHeight + pipe.Gap)
                        return true;
                }
            }
            return false;
        }
        private void GameOver()
        {
            gameRunning = false;
            gameTimer.Stop();
            GetButton("restartSimpleButton").Enabled = true;
            GetButton("startSimpleButton").Enabled = true;
            MessageBox.Show($"Oyun Bitti!\nSkorunuz: {score}", "Flappy Bird", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void UpdateScore()
        {
            var scoreLabelControl = GetLabelControl("scoreLabelControl");
            float currentSpeed = CalculateSpeed();
            scoreLabelControl.Text = $"Skor: {score} | Hız: {currentSpeed:F1}";
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!gameRunning) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.LightBlue);
            bird.Draw(g);
            foreach (var pipe in pipes)
            {
                pipe.Draw(g);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space && gameRunning)
            {
                bird.Jump();
                return true; // Tuş basımını işlediğimizi belirt
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            
            if (e.KeyCode == Keys.Space && gameRunning)
            {
                bird.Jump();
                e.Handled = true; // Sistem sesini önler
            }
        }

        private SimpleButton GetButton(string name)
        {
            return this.Controls[name] as SimpleButton ?? throw new InvalidOperationException($"Button '{name}' not found");
        }

        private LabelControl GetLabelControl(string name)
        {
            return this.Controls[name] as LabelControl ?? throw new InvalidOperationException($"LabelControl '{name}' not found");
        }
    }
}