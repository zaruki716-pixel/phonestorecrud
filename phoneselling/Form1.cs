using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace phoneselling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Hamar kənarlar üçün
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 1. Tünd Göy Texnoloji Gradient Arxa Fon
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(10, 15, 30), // Çox tünd göy
                Color.FromArgb(25, 35, 60), // Bir az açıq göy
                45F))
            {
                g.FillRectangle(brush, this.ClientRectangle);
            }

            // 2. Neon Texnoloji Xətlər (Abstrakt cizgilər)
            using (Pen neonPen = new Pen(Color.FromArgb(50, 0, 255, 255), 1))
            {
                // Tor (grid) effekti və ya diaqonal xətlər
                for (int i = 0; i < this.Width; i += 100)
                {
                    g.DrawLine(neonPen, i, 0, i + 200, this.Height);
                }
            }

            // 3. Mərkəzi Giriş Paneli Üçün "Şüşə" (Glassmorphism) Effekti
            // Xəta verən FillRoundedRectangle yerinə stabil FillRectangle istifadə edirik
            // Panel mərkəzdə (350x380 ölçülərində)
            Rectangle glassRect = new Rectangle(350, 180, 500, 380);
            using (var glassBrush = new SolidBrush(Color.FromArgb(15, 255, 255, 255))) // Çox şəffaf ağ
            {
                g.FillRectangle(glassBrush, glassRect);
            }

            // Şüşə panelin kənarlarına nazik neon xətt (haşiyə)
            using (Pen borderPen = new Pen(Color.FromArgb(80, 0, 255, 255), 1))
            {
                g.DrawRectangle(borderPen, glassRect);
            }
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            // Yaradıcı mücərrəd arxa fon çəkilməsi
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 1. Yumşaq Gradient Arxa Fon (Açıq Göy rəngdən təmiz Ağ rəngə)
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(235, 242, 250), // Çox açıq mavi
                Color.White,                    // Təmiz ağ
                45F)) // 45 dərəcə bucaq altında
            {
                g.FillRectangle(brush, this.ClientRectangle);
            }

            // 2. Abstrakt Dairələr (Dumanlı effekt)
            // Sol altda dumanlı dairə
            using (var ellipseBrush = new SolidBrush(Color.FromArgb(10, 0, 120, 215))) // Çox şəffaf mavi
            {
                g.FillEllipse(ellipseBrush, -100, this.ClientSize.Height - 300, 400, 400);
            }

            // Sağ üstdə dumanlı dairə
            using (var ellipseBrush = new SolidBrush(Color.FromArgb(8, 0, 120, 215))) // Daha da şəffaf mavi
            {
                g.FillEllipse(ellipseBrush, this.ClientSize.Width - 300, -100, 500, 500);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            mainform vv = new mainform();
            vv.Show();

        }
    }
}
