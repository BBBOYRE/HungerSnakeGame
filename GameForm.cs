
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public class GameForm : Form
    {
        private const int CELL_SIZE = 25;
        private const int GRID_WIDTH = 20;
        private const int GRID_HEIGHT = 15;

        private readonly List<Point> snake = new();
        private Point food;
        private Direction direction;
        private readonly Random random = new();
        private readonly System.Windows.Forms.Timer timer = new();
        private int score = 0;
        private bool gameOver = false;

        // 颜色定义
        private readonly Color gridColor = Color.LightGray;
        private readonly Color snakeHeadColor = Color.DarkGreen;
        private readonly Color snakeBodyColor = Color.Green;
        private readonly Color foodColor = Color.Red;
        private readonly Color backgroundColor = Color.White;

        public GameForm()
        {
            // 窗体设置
            ClientSize = new Size(GRID_WIDTH * CELL_SIZE, GRID_HEIGHT * CELL_SIZE);
            Text = "贪吃蛇 - 分数: 0";
            DoubleBuffered = true;
            BackColor = backgroundColor;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // 初始化游戏
            InitializeGame();

            timer.Interval = 120;
            timer.Tick += (s, e) => MoveSnake();
            timer.Start();

            KeyDown += (s, e) =>
            {
                if (gameOver && e.KeyCode == Keys.Space)
                {
                    InitializeGame();
                    timer.Start();
                    return;
                }

                direction = e.KeyCode switch
                {
                    Keys.Up when direction != Direction.Down => Direction.Up,
                    Keys.Down when direction != Direction.Up => Direction.Down,
                    Keys.Left when direction != Direction.Right => Direction.Left,
                    Keys.Right when direction != Direction.Left => Direction.Right,
                    _ => direction
                };
            };

            // 修复：使用正确的事件处理程序
            Paint += GameForm_Paint;
        }

        // 修复：添加正确的事件处理方法
        private void GameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 绘制网格背景
            DrawGrid(g);

            // 绘制食物
            DrawFood(g);

            // 绘制蛇
            DrawSnake(g);

            // 如果游戏结束，显示游戏结束信息
            if (gameOver)
            {
                DrawGameOver(g);
            }
        }

        private void InitializeGame()
        {
            snake.Clear();
            snake.Add(new Point(GRID_WIDTH / 2, GRID_HEIGHT / 2));
            direction = Direction.Right;
            score = 0;
            gameOver = false;
            GenerateFood();
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            Text = $"贪吃蛇 - 分数: {score}";
        }

        private void GenerateFood()
        {
            do food = new Point(random.Next(GRID_WIDTH), random.Next(GRID_HEIGHT));
            while (snake.Contains(food));
        }

        private void MoveSnake()
        {
            if (gameOver) return;

            Point head = snake[0];
            Point newHead = direction switch
            {
                Direction.Up => new Point(head.X, head.Y - 1),
                Direction.Down => new Point(head.X, head.Y + 1),
                Direction.Left => new Point(head.X - 1, head.Y),
                Direction.Right => new Point(head.X + 1, head.Y),
                _ => head
            };

            // 碰撞检测
            if (newHead.X < 0 || newHead.X >= GRID_WIDTH ||
                newHead.Y < 0 || newHead.Y >= GRID_HEIGHT ||
                snake.Contains(newHead))
            {
                GameOver();
                return;
            }

            snake.Insert(0, newHead);
            if (newHead.Equals(food))
            {
                score += 10;
                UpdateTitle();
                GenerateFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }

            Invalidate();
        }

        private void GameOver()
        {
            gameOver = true;
            timer.Stop();
            Invalidate(); // 重绘以显示游戏结束信息
        }

        private void DrawGrid(Graphics g)
        {
            using (Pen gridPen = new Pen(gridColor, 1))
            {
                // 绘制垂直线
                for (int x = 0; x <= GRID_WIDTH; x++)
                {
                    g.DrawLine(gridPen, x * CELL_SIZE, 0, x * CELL_SIZE, GRID_HEIGHT * CELL_SIZE);
                }

                // 绘制水平线
                for (int y = 0; y <= GRID_HEIGHT; y++)
                {
                    g.DrawLine(gridPen, 0, y * CELL_SIZE, GRID_WIDTH * CELL_SIZE, y * CELL_SIZE);
                }
            }
        }

        private void DrawFood(Graphics g)
        {
            // 绘制食物（圆形）
            Rectangle foodRect = new Rectangle(
                food.X * CELL_SIZE + 2,
                food.Y * CELL_SIZE + 2,
                CELL_SIZE - 4,
                CELL_SIZE - 4);

            using (SolidBrush foodBrush = new SolidBrush(foodColor))
            {
                g.FillEllipse(foodBrush, foodRect);
            }

            // 添加食物内部的亮点
            Rectangle highlightRect = new Rectangle(
                food.X * CELL_SIZE + 6,
                food.Y * CELL_SIZE + 6,
                CELL_SIZE / 4,
                CELL_SIZE / 4);

            g.FillEllipse(Brushes.White, highlightRect);
        }

        private void DrawSnake(Graphics g)
        {
            for (int i = 0; i < snake.Count; i++)
            {
                Point segment = snake[i];
                Rectangle segmentRect = new Rectangle(
                    segment.X * CELL_SIZE + 1,
                    segment.Y * CELL_SIZE + 1,
                    CELL_SIZE - 2,
                    CELL_SIZE - 2);

                // 蛇头使用不同颜色
                if (i == 0)
                {
                    using (SolidBrush headBrush = new SolidBrush(snakeHeadColor))
                    {
                        g.FillRectangle(headBrush, segmentRect);
                    }

                    // 绘制蛇眼
                    DrawSnakeEyes(g, segment);
                }
                else
                {
                    using (SolidBrush bodyBrush = new SolidBrush(snakeBodyColor))
                    {
                        g.FillRectangle(bodyBrush, segmentRect);
                    }

                    // 添加蛇身体内部的细节
                    Rectangle detailRect = new Rectangle(
                        segment.X * CELL_SIZE + 5,
                        segment.Y * CELL_SIZE + 5,
                        CELL_SIZE - 10,
                        CELL_SIZE - 10);

                    using (SolidBrush detailBrush = new SolidBrush(Color.LightGreen))
                    {
                        g.FillRectangle(detailBrush, detailRect);
                    }
                }
            }
        }

        private void DrawSnakeEyes(Graphics g, Point head)
        {
            int eyeSize = CELL_SIZE / 5;
            int offset = CELL_SIZE / 3;

            // 根据方向确定眼睛位置
            Point leftEye, rightEye;

            switch (direction)
            {
                case Direction.Up:
                    leftEye = new Point(head.X * CELL_SIZE + offset, head.Y * CELL_SIZE + offset);
                    rightEye = new Point(head.X * CELL_SIZE + CELL_SIZE - offset - eyeSize, head.Y * CELL_SIZE + offset);
                    break;
                case Direction.Down:
                    leftEye = new Point(head.X * CELL_SIZE + offset, head.Y * CELL_SIZE + CELL_SIZE - offset - eyeSize);
                    rightEye = new Point(head.X * CELL_SIZE + CELL_SIZE - offset - eyeSize, head.Y * CELL_SIZE + CELL_SIZE - offset - eyeSize);
                    break;
                case Direction.Left:
                    leftEye = new Point(head.X * CELL_SIZE + offset, head.Y * CELL_SIZE + offset);
                    rightEye = new Point(head.X * CELL_SIZE + offset, head.Y * CELL_SIZE + CELL_SIZE - offset - eyeSize);
                    break;
                case Direction.Right:
                    leftEye = new Point(head.X * CELL_SIZE + CELL_SIZE - offset - eyeSize, head.Y * CELL_SIZE + offset);
                    rightEye = new Point(head.X * CELL_SIZE + CELL_SIZE - offset - eyeSize, head.Y * CELL_SIZE + CELL_SIZE - offset - eyeSize);
                    break;
                default:
                    leftEye = new Point(head.X * CELL_SIZE + offset, head.Y * CELL_SIZE + offset);
                    rightEye = new Point(head.X * CELL_SIZE + CELL_SIZE - offset - eyeSize, head.Y * CELL_SIZE + offset);
                    break;
            }

            g.FillEllipse(Brushes.White, leftEye.X, leftEye.Y, eyeSize, eyeSize);
            g.FillEllipse(Brushes.White, rightEye.X, rightEye.Y, eyeSize, eyeSize);
        }

        private void DrawGameOver(Graphics g)
        {
            string gameOverText = "游戏结束!";
            string scoreText = $"最终分数: {score}";
            string restartText = "按空格键重新开始";

            using (Font mainFont = new Font("微软雅黑", 16, FontStyle.Bold))
            using (Font scoreFont = new Font("微软雅黑", 12, FontStyle.Regular))
            using (Font restartFont = new Font("微软雅黑", 10, FontStyle.Regular))
            {
                // 创建半透明背景
                using (SolidBrush overlayBrush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                {
                    g.FillRectangle(overlayBrush, 0, 0, ClientSize.Width, ClientSize.Height);
                }

                // 计算文本位置
                SizeF mainTextSize = g.MeasureString(gameOverText, mainFont);
                SizeF scoreTextSize = g.MeasureString(scoreText, scoreFont);
                SizeF restartTextSize = g.MeasureString(restartText, restartFont);

                float totalHeight = mainTextSize.Height + scoreTextSize.Height + restartTextSize.Height + 20;
                float startY = (ClientSize.Height - totalHeight) / 2;

                // 绘制游戏结束文本
                float mainTextX = (ClientSize.Width - mainTextSize.Width) / 2;
                g.DrawString(gameOverText, mainFont, Brushes.White, mainTextX, startY);

                // 绘制分数文本
                float scoreTextX = (ClientSize.Width - scoreTextSize.Width) / 2;
                g.DrawString(scoreText, scoreFont, Brushes.White, scoreTextX, startY + mainTextSize.Height + 10);

                // 绘制重新开始提示
                float restartTextX = (ClientSize.Width - restartTextSize.Width) / 2;
                g.DrawString(restartText, restartFont, Brushes.Yellow, restartTextX, startY + mainTextSize.Height + scoreTextSize.Height + 20);
            }
        }

        enum Direction { Up, Down, Left, Right }
    }
}