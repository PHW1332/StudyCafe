using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TaskMain
{
    public partial class Form1 : Form
    {
        private StudyTimer timer = new StudyTimer();
        private PomodoroForm pomo = new PomodoroForm();
        private bool pausedByPomodoro = false;
        private FocusModeControl focus = new FocusModeControl();
        private StudyDatabase db = new StudyDatabase();
        private int[] weekSeconds = new int[7]; // 월~일 공부 시간(초)
        private DateTime loadedDate = DateTime.Today;
        private bool dialogOpen = false; // 팝업 열렸을 때 창 이탈 감지 방지
        public Form1()
        {
            InitializeComponent();

            // 뽀모도로 휴식/집중 전환 시 공부 타이머 연동
            pomo.PhaseChanged += (isRest) =>
            {
                if (isRest)
                {
                    if (timer.State == TimerState.Running)
                    {
                        timer.Pause();
                        pausedByPomodoro = true;
                    }
                }
                else
                {
                    if (pausedByPomodoro)
                    {
                        timer.Start();
                        pausedByPomodoro = false;
                    }
                }

                // 다음 단계 자동 시작
                BeginInvoke(new Action(() =>
                {
                    if (!pomo.IsRunning) pomo.Toggle();
                }));
            };
            weekSeconds = db.GetWeekSeconds(DateTime.Today);

            timer.SessionEnded += (subject, start, seconds) =>
            {
                db.SaveSession(subject, start, start.AddSeconds(seconds));
                weekSeconds = db.GetWeekSeconds(DateTime.Today);
            };

            FormClosing += (s, e) => timer.Stop();

            // 집중 모드 창 이탈 감지를 위해 폼에 올리고 웹뷰 뒤에 배치
            Controls.Add(focus);
            focus.SendToBack();

            focus.OnFocusModeChanged += (isOn) =>
            {
                PostToWeb("focus:" + (isOn ? "on" : "off"));
            };
            focus.OnWindowLeftDuringFocus += () =>
            {
                if (dialogOpen) return;
                if (timer.State == TimerState.Running)
                {
                    timer.Pause();
                    PostToWeb("focus:left");
                }
            };
            ClientSize = new System.Drawing.Size(1280, 720);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += async (s, e) =>
            {
                await webView21.EnsureCoreWebView2Async();
                webView21.CoreWebView2.WebMessageReceived += OnMessage;

                webView21.CoreWebView2.NavigationCompleted += (s2, e2) =>
                {
                    PostToWeb("music:" + Properties.Settings.Default.MusicUrl);
                    PostToWeb("subjects:" + Properties.Settings.Default.Subjects);
                };

                string uiFolder = Path.Combine(Application.StartupPath, "ui");
                webView21.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "app.local", uiFolder, CoreWebView2HostResourceAccessKind.Allow);
                webView21.CoreWebView2.Navigate("https://app.local/index.html");
            };
        }

        private void OnMessage(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            String message = e.TryGetWebMessageAsString();
            if (message.StartsWith("subject:"))
            {
                timer.ChangeSubject(message.Substring("subject:".Length));
                return;
            }
            switch (message)
            {
                case "openSettings":
                    {
                        BeginInvoke(new Action(OpenSettings));
                        break;
                    }
                case "timer:start":
                    {
                        timer.Start();
                        break;
                    }
                case "timer:pause":
                    {
                        timer.Pause();
                        break;
                    }
                case "timer:stop":
                    {
                        timer.Stop();
                        break;
                    }
                case "pomo:toggle":
                    {
                        pomo.Toggle();
                        SendPomoState();
                        break;
                    }
                case "pomo:minus":
                    {
                        pomo.AdjustMinutes(-5);
                        SendPomoState();
                        break;
                    }

                case "pomo:plus":
                    {
                        pomo.AdjustMinutes(5);
                        SendPomoState();
                        break;
                    }
                case "pomo:skip":
                    {
                        pomo.SkipRest();
                        SendPomoState();
                        break;
                    }
                case "focus:toggle":
                    {
                        focus.ToggleFocusMode();
                        break; 
                    }
                case "openStats":
                    {
                        BeginInvoke(new Action(OpenStats));
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void OpenSettings()
        {
            dialogOpen = true;
            Form2 setting = new Form2();
            setting.GoalMinutes = Properties.Settings.Default.GoalMinutes;
            setting.MusicUrl = Properties.Settings.Default.MusicUrl;
            setting.Subjects = Properties.Settings.Default.Subjects;
            if (setting.ShowDialog(this) == DialogResult.OK)
            {
                Properties.Settings.Default.MusicUrl = setting.MusicUrl;
                Properties.Settings.Default.GoalMinutes = setting.GoalMinutes;
                Properties.Settings.Default.Subjects = setting.Subjects;
                Properties.Settings.Default.Save();
                PostToWeb("music:" + setting.MusicUrl);
                PostToWeb("subjects:" + setting.Subjects);
            }
            dialogOpen = false;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (DateTime.Today != loadedDate)
            {
                loadedDate = DateTime.Today;
                weekSeconds = db.GetWeekSeconds(loadedDate);
            }
            if (webView21.CoreWebView2 == null) return;
            String text = TimeSpan.FromSeconds(timer.GetElapsedSeconds()).ToString(@"hh\:mm\:ss");
            webView21.CoreWebView2.PostWebMessageAsString("time:" + text);
            if(timer.State == TimerState.Stopped)
            {
                webView21.CoreWebView2.PostWebMessageAsString("time:00:00:00");
            }
            SendPomoState();
            SendGoal();
            SendTimerState();
            SendWeek();
        }

        private void SendPomoState()
        {
            if (webView21.CoreWebView2 == null) return;

            string phase = pomo.IsRestMode ? "rest" : "focus";
            string running = pomo.IsRunning ? "on" : "off";

            string msg = "pomo:" + pomo.RemainingSeconds + ":" + phase + ":"
                       + pomo.CurrentCycle + ":" + running;

            webView21.CoreWebView2.PostWebMessageAsString(msg);
        }
        private void SendGoal()
        {
            if (webView21.CoreWebView2 == null) return;

            int today = weekSeconds[StudyStats.DayIndex(DateTime.Today)];
            if (timer.State != TimerState.Stopped)
                today += timer.GetElapsedSeconds();

            int goal = Properties.Settings.Default.GoalMinutes;
            int percent = StudyStats.GoalPercent(today, goal);

            webView21.CoreWebView2.PostWebMessageAsString("goal:" + percent + ":" + goal);
        }
        private void PostToWeb(string msg)
        {
            if (webView21.CoreWebView2 == null) return;
            webView21.CoreWebView2.PostWebMessageAsString(msg);
        }

        private void SendTimerState()
        {
            string state = timer.State == TimerState.Running ? "running"
                         : timer.State == TimerState.Paused ? "paused"
                         : "idle";
            PostToWeb("state:" + state);
        }
        private void SendWeek()
        {
            int[] week = (int[])weekSeconds.Clone();
            if (timer.State != TimerState.Stopped)
                week[StudyStats.DayIndex(DateTime.Today)] += timer.GetElapsedSeconds();

            string[] hours = new string[7];
            for (int i = 0; i < 7; i++)
                hours[i] = (week[i] / 3600.0).ToString();

            PostToWeb("week:" + string.Join(",", hours));
        }
        private void OpenStats()
        {
            int[] week = (int[])weekSeconds.Clone();
            if (timer.State != TimerState.Stopped)
                week[StudyStats.DayIndex(DateTime.Today)] += timer.GetElapsedSeconds();

            dialogOpen = true;
            StatsForm stats = new StatsForm();
            stats.ShowData(week, Properties.Settings.Default.GoalMinutes);
            Dictionary<string, int> subjects = db.GetSubjectSeconds(DateTime.Today);
            if (timer.State != TimerState.Stopped)
            {
                string now = timer.CurrentSubject;
                int before = subjects.ContainsKey(now) ? subjects[now] : 0;
                subjects[now] = before + timer.GetElapsedSeconds();
            }

            stats.ShowSubjects(subjects);
            stats.ShowDialog(this);
            dialogOpen = false;
        }
    }
}
