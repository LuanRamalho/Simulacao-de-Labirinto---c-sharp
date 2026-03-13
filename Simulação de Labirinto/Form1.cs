using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Labirinto95
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private Bitmap wallTex, floorTex, ceilingTex;
        private Random rnd = new Random();

        // Mapa clássico (0 = caminho, 1 = parede)
        private int[,] map = {
            {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            {1,0,0,0,0,0,1,0,0,0,0,0,0,0,1},
            {1,0,1,1,1,0,1,1,1,1,1,1,1,0,1},
            {1,0,1,0,0,0,0,0,0,0,0,0,1,0,1},
            {1,0,1,0,1,1,1,1,1,1,1,0,1,0,1},
            {1,0,0,0,1,0,0,0,0,0,1,0,0,0,1},
            {1,1,1,0,1,0,1,1,1,0,1,1,1,1,1},
            {1,0,0,0,0,0,1,0,0,0,0,0,0,0,1},
            {1,0,1,1,1,1,1,0,1,1,1,1,1,0,1},
            {1,0,0,0,0,0,0,0,1,0,0,0,0,0,1},
            {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
        };

        private double posX = 1.5, posY = 1.5;
        private double dirX = 1, dirY = 0;
        private double planeX = 0, planeY = 0.66;
        
        private bool isTurning = false;
        private double targetAngle = 0;
        private double currentAngle = 0;
        private int lastCellX, lastCellY; // Para evitar múltiplas decisões na mesma célula

        public Form1()
        {
            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.None;

            GenerateTextures();
            lastCellX = (int)posX;
            lastCellY = (int)posY;

            gameTimer.Interval = 16; 
            gameTimer.Tick += UpdateSimulation;
            gameTimer.Start();
        }

        private void GenerateTextures()
        {
            // Parede: Tijolos Vermelhos
            wallTex = new Bitmap(64, 64);
            using (Graphics g = Graphics.FromImage(wallTex)) {
                g.Clear(Color.FromArgb(160, 0, 0));
                for(int i=0; i<64; i+=16) {
                    g.DrawLine(Pens.WhiteSmoke, 0, i, 64, i);
                    int offset = (i % 32 == 0) ? 0 : 16;
                    g.DrawLine(Pens.WhiteSmoke, offset, i, offset, i + 16);
                    g.DrawLine(Pens.WhiteSmoke, offset + 32, i, offset + 32, i + 16);
                }
            }
            // Teto e Chão (Fiel à sua imagem)
            ceilingTex = new Bitmap(64, 64);
            using (Graphics g = Graphics.FromImage(ceilingTex)) {
                g.Clear(Color.Silver);
                g.DrawRectangle(Pens.Gray, 0, 0, 63, 63);
            }
        }

        private void UpdateSimulation(object sender, EventArgs e)
        {
            double moveSpeed = 0.07;
            double rotSpeed = 0.1; // Rotação rápida estilo 90 graus

            if (isTurning)
            {
                double step = Math.Min(rotSpeed, Math.Abs(targetAngle - currentAngle));
                double actualStep = targetAngle > 0 ? step : -step;
                Rotate(actualStep);
                currentAngle += actualStep;

                if (Math.Abs(currentAngle - targetAngle) < 0.001)
                {
                    isTurning = false;
                    // Centraliza o jogador na célula para evitar prender nas quinas
                    posX = Math.Floor(posX) + 0.5;
                    posY = Math.Floor(posY) + 0.5;
                }
            }
            else
            {
                int curX = (int)posX;
                int curY = (int)posY;

                // Se entrou em uma nova célula, decide o caminho
                if (curX != lastCellX || curY != lastCellY)
                {
                    lastCellX = curX;
                    lastCellY = curY;
                    CheckForIntersections();
                }

                // Se caminho à frente bloqueado, vira obrigatoriamente
                if (map[(int)(posX + dirX * 0.6), (int)(posY + dirY * 0.6)] != 0)
                {
                    StartDecisionTurn(true);
                }
                else
                {
                    posX += dirX * moveSpeed;
                    posY += dirY * moveSpeed;
                }
            }
            this.Invalidate();
        }

        private void CheckForIntersections()
        {
            // Verifica se há caminhos livres nas laterais (90 graus da direção atual)
            double leftDirX = -dirY;
            double leftDirY = dirX;
            double rightDirX = dirY;
            double rightDirY = -dirX;

            bool canGoLeft = map[(int)(posX + leftDirX), (int)(posY + leftDirY)] == 0;
            bool canGoRight = map[(int)(posX + rightDirX), (int)(posY + rightDirY)] == 0;

            if (canGoLeft || canGoRight)
            {
                // Se detectar uma abertura, tem chance de virar (estilo Windows 95)
                if (rnd.Next(100) < 60) 
                {
                    StartDecisionTurn(false);
                }
            }
        }

        private void StartDecisionTurn(bool forced)
        {
            double leftDirX = -dirY;
            double leftDirY = dirX;
            double rightDirX = dirY;
            double rightDirY = -dirX;

            bool canGoLeft = map[(int)(posX + leftDirX), (int)(posY + leftDirY)] == 0;
            bool canGoRight = map[(int)(posX + rightDirX), (int)(posY + rightDirY)] == 0;

            isTurning = true;
            currentAngle = 0;

            if (canGoLeft && canGoRight) targetAngle = rnd.Next(2) == 0 ? Math.PI / 2 : -Math.PI / 2;
            else if (canGoLeft) targetAngle = Math.PI / 2;
            else if (canGoRight) targetAngle = -Math.PI / 2;
            else targetAngle = Math.PI; // Meia volta se for beco sem saída
        }

        private void Rotate(double angle)
        {
            double oldDirX = dirX;
            dirX = dirX * Math.Cos(angle) - dirY * Math.Sin(angle);
            dirY = oldDirX * Math.Sin(angle) + dirY * Math.Cos(angle);
            double oldPlaneX = planeX;
            planeX = planeX * Math.Cos(angle) - planeY * Math.Sin(angle);
            planeY = oldPlaneX * Math.Sin(angle) + planeY * Math.Cos(angle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Chão e Teto
            g.FillRectangle(new SolidBrush(Color.FromArgb(139, 90, 43)), 0, h / 2, w, h / 2);
            g.FillRectangle(Brushes.Silver, 0, 0, w, h / 2);

            // Raycasting
            for (int x = 0; x < w; x += 4)
            {
                double cameraX = 2 * x / (double)w - 1;
                double rayDirX = dirX + planeX * cameraX;
                double rayDirY = dirY + planeY * cameraX;

                int mapX = (int)posX;
                int mapY = (int)posY;

                double deltaDistX = Math.Abs(1 / rayDirX);
                double deltaDistY = Math.Abs(1 / rayDirY);
                double sideDistX, sideDistY;
                int stepX, stepY;

                if (rayDirX < 0) { stepX = -1; sideDistX = (posX - mapX) * deltaDistX; }
                else { stepX = 1; sideDistX = (mapX + 1.0 - posX) * deltaDistX; }

                if (rayDirY < 0) { stepY = -1; sideDistY = (posY - mapY) * deltaDistY; }
                else { stepY = 1; sideDistY = (mapY + 1.0 - posY) * deltaDistY; }

                int hit = 0, side = 0;
                while (hit == 0)
                {
                    if (sideDistX < sideDistY) { sideDistX += deltaDistX; mapX += stepX; side = 0; }
                    else { sideDistY += deltaDistY; mapY += stepY; side = 1; }
                    if (map[mapX, mapY] > 0) hit = 1;
                }

                double perpWallDist = (side == 0) ? (sideDistX - deltaDistX) : (sideDistY - deltaDistY);
                int lineHeight = (int)(h / (perpWallDist <= 0 ? 0.1 : perpWallDist));
                int drawStart = -lineHeight / 2 + h / 2;
                int drawEnd = lineHeight / 2 + h / 2;

                double wallX = (side == 0) ? posY + perpWallDist * rayDirY : posX + perpWallDist * rayDirX;
                wallX -= Math.Floor(wallX);
                int texX = (int)(wallX * wallTex.Width);
                
                g.DrawImage(wallTex, new Rectangle(x, drawStart, 5, drawEnd - drawStart), 
                            new Rectangle(texX, 0, 1, wallTex.Height), GraphicsUnit.Pixel);

                if (side == 1) {
                    using (Brush b = new SolidBrush(Color.FromArgb(70, Color.Black)))
                        g.FillRectangle(b, x, drawStart, 5, drawEnd - drawStart);
                }
            }
        }
    }
}