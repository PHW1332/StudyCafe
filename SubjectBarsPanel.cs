using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace TaskMain
{
    /* 과목별 공부 시간을 가로 막대로 그리는 컨트롤.
       색과 글꼴은 StudyGraphPanel과 맞춤 */
    [ToolboxItem(true)]
    public class SubjectBarsPanel : Control
    {
        private List<KeyValuePair<string, int>> _items = new List<KeyValuePair<string, int>>();

        private readonly Color _accent = Color.FromArgb(47, 93, 80);
        private readonly Color _ochre = Color.FromArgb(184, 122, 61);
        private readonly Color _track = Color.FromArgb(214, 220, 215);
        private readonly Color _ink = Color.FromArgb(28, 32, 30);
        private readonly Color _muted = Color.FromArgb(95, 102, 98);

        public SubjectBarsPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(250, 248, 245);
            Font = new Font("맑은 고딕", 9f);
            Size = new Size(288, 200);
        }

        /* 과목 이름 → 초. 많이 한 과목이 위로 오게 정렬해서 그린다 */
        public void SetData(Dictionary<string, int> subjects)
        {
            _items = subjects.Where(p => p.Value > 0)
                             .OrderByDescending(p => p.Value)
                             .ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(BackColor);

            float pad = 20f;
            float w = Width - pad * 2;
            float y = 12f;

            using (var titleFont = new Font("맑은 고딕", 11f, FontStyle.Bold))
            using (var boldFont = new Font("맑은 고딕", 9f, FontStyle.Bold))
            using (var ink = new SolidBrush(_ink))
            using (var muted = new SolidBrush(_muted))
            using (var track = new SolidBrush(_track))
            using (var accent = new SolidBrush(_accent))
            using (var ochre = new SolidBrush(_ochre))
            using (var line = new Pen(Color.FromArgb(225, 222, 216), 1))
            {
                g.DrawLine(line, pad, y, pad + w, y);
                y += 12f;
                g.DrawString("과목별", titleFont, ink, pad - 2, y);

                int total = _items.Sum(p => p.Value);
                DrawRight(g, "합계 " + StudyStats.ToKorean(total), Font, muted, pad + w, y + 3);
                y += 34f;

                if (_items.Count == 0)
                {
                    g.DrawString("이번 주 기록이 아직 없습니다", Font, muted, pad - 2, y);
                    return;
                }

                int max = _items[0].Value;
                for (int i = 0; i < _items.Count; i++)
                {
                    string name = _items[i].Key;
                    int seconds = _items[i].Value;
                    int percent = (int)Math.Round(seconds * 100.0 / total);

                    // 첫 줄: 과목 이름 ··· 시간 · 비율
                    g.DrawString(name, i == 0 ? boldFont : Font, ink, pad - 2, y);
                    DrawRight(g, StudyStats.ToKorean(seconds) + " · " + percent + "%",
                              Font, muted, pad + w, y);
                    y += 20f;

                    // 둘째 줄: 막대 (가장 많이 한 과목 기준 길이)
                    using (var p = Round(new RectangleF(pad, y, w, 8), 4)) g.FillPath(track, p);
                    float barW = Math.Max(8f, w * seconds / max);
                    using (var p = Round(new RectangleF(pad, y, barW, 8), 4))
                        g.FillPath(i == 0 ? ochre : accent, p);
                    y += 22f;

                    if (y > Height - 20) break;   // 칸이 모자라면 그만 그림
                }
            }
        }

        private static void DrawRight(Graphics g, string text, Font font, Brush brush, float right, float y)
        {
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, brush, right - size.Width, y);
        }

        private static GraphicsPath Round(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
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
