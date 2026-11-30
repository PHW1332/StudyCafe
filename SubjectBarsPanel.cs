using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace TaskMain
{
    // 과목별 공부 시간을 가로 막대로 표시하는 컨트롤
    [ToolboxItem(true)]
    public class SubjectBarsPanel : Control
    {
        private List<KeyValuePair<string, int>> items = new List<KeyValuePair<string, int>>();

        private readonly Color barColor = Color.FromArgb(47, 93, 80);
        private readonly Color topBarColor = Color.FromArgb(184, 122, 61);
        private readonly Color bgBarColor = Color.FromArgb(214, 220, 215);
        private readonly Color textColor = Color.FromArgb(28, 32, 30);
        private readonly Color subTextColor = Color.FromArgb(95, 102, 98);

        public SubjectBarsPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(250, 248, 245);
            Font = new Font("맑은 고딕", 9f);
            Size = new Size(288, 200);
        }

        public void SetData(Dictionary<string, int> subjects)
        {
            items = subjects.Where(p => p.Value > 0)
                            .OrderByDescending(p => p.Value)
                            .ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            float pad = 20f;
            float width = Width - pad * 2;
            float y = 12f;

            using (Font titleFont = new Font("맑은 고딕", 11f, FontStyle.Bold))
            using (Font boldFont = new Font("맑은 고딕", 9f, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(textColor))
            using (SolidBrush subBrush = new SolidBrush(subTextColor))
            using (SolidBrush bgBrush = new SolidBrush(bgBarColor))
            using (SolidBrush barBrush = new SolidBrush(barColor))
            using (SolidBrush topBrush = new SolidBrush(topBarColor))
            using (Pen linePen = new Pen(Color.FromArgb(225, 222, 216), 1))
            {
                g.DrawLine(linePen, pad, y, pad + width, y);
                y += 12f;
                g.DrawString("과목별", titleFont, textBrush, pad - 2, y);

                int total = items.Sum(p => p.Value);
                DrawRight(g, "합계 " + StudyStats.ToKorean(total), Font, subBrush, pad + width, y + 3);
                y += 34f;

                if (items.Count == 0)
                {
                    g.DrawString("이번 주 기록이 아직 없습니다", Font, subBrush, pad - 2, y);
                    return;
                }

                int max = items[0].Value;
                for (int i = 0; i < items.Count; i++)
                {
                    string name = items[i].Key;
                    int seconds = items[i].Value;
                    int percent = (int)Math.Round(seconds * 100.0 / total);

                    g.DrawString(name, i == 0 ? boldFont : Font, textBrush, pad - 2, y);
                    DrawRight(g, StudyStats.ToKorean(seconds) + " (" + percent + "%)",
                              Font, subBrush, pad + width, y);
                    y += 20f;

                    using (GraphicsPath bgPath = MakeRoundRect(new RectangleF(pad, y, width, 8), 4))
                    {
                        g.FillPath(bgBrush, bgPath);
                    }

                    float barWidth = Math.Max(8f, width * seconds / max);
                    using (GraphicsPath barPath = MakeRoundRect(new RectangleF(pad, y, barWidth, 8), 4))
                    {
                        g.FillPath(i == 0 ? topBrush : barBrush, barPath);
                    }
                    y += 22f;

                    if (y > Height - 20) break;
                }
            }
        }

        private static void DrawRight(Graphics g, string text, Font font, Brush brush, float right, float y)
        {
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, brush, right - size.Width, y);
        }

        private static GraphicsPath MakeRoundRect(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
