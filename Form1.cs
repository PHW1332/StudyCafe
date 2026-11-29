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
        private int[] weekSeconds = new int[7];   // DB에서 읽은 이번 주 요일별 초 (월=0)
        private DateTime loadedDate = DateTime.Today;
        private bool dialogOpen = false;   // 설정창 열 때도 '창 이탈'로 잡히는 것 방지
        public Form1()
        {
            InitializeComponent();
            pomo.PhaseChanged += (isRest) =>
            {
                if (isRest)
                {
                    if (timer.State == TimerState.Running)   // 공부 중이었을 때만
                    {
                        timer.Pause();                        // 휴식이니 공부 타이머 멈춤
                        pausedByPomodoro = true;              // "뽀모도로가 멈췄다"고 기억
                    }
                }
                else
                {
                    if (pausedByPomodoro)                     // 뽀모도로가 멈춘 경우에만
                    {
                        timer.Start();                        // 다시 공부 시작
                        pausedByPomodoro = false;
                    }
                }
            };
            weekSeconds = db.GetWeekSeconds(DateTime.Today);   // 켤 때 한 번 읽기

            timer.SessionEnded += (subject, start, seconds) =>
            {
                db.SaveSession(subject, start, start.AddSeconds(seconds));
                weekSeconds = db.GetWeekSeconds(DateTime.Today);   // 저장했으니 다시 읽기
            };

            FormClosing += (s, e) => timer.Stop();   // 공부 중에 창을 닫아도 저장
            Controls.Add(focus);    // 폼 위에 올려야 조원 코드가 창 이탈을 감지할 수 있음
            focus.SendToBack();     // 웹뷰 뒤에 숨김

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

                // 페이지가 다 뜨면 저장된 음악 링크를 한 번 보냄
                webView21.CoreWebView2.NavigationCompleted += (s2, e2) =>
                {
                    PostToWeb("music:" + Properties.Settings.Default.MusicUrl);
                };

                // ui 폴더를 https://app.local 이라는 가짜 주소로 연다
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
                return;   // 처리했으니 아래 switch로 안 내려가게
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
                        MessageBox.Show("JS가 보낸 메시지: " + e.TryGetWebMessageAsString());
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
            if (setting.ShowDialog(this) == DialogResult.OK)
            {
                Properties.Settings.Default.MusicUrl = setting.MusicUrl;
                Properties.Settings.Default.GoalMinutes = setting.GoalMinutes;
                Properties.Settings.Default.Save();
                PostToWeb("music:" + setting.MusicUrl);
            }
            dialogOpen = false;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (DateTime.Today != loadedDate)   // 날짜가 바뀌었으면
            {
                loadedDate = DateTime.Today;
                weekSeconds = db.GetWeekSeconds(loadedDate);   // 새 날짜 기준으로 다시 읽기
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
                today += timer.GetElapsedSeconds();   // 지금 돌고 있는 세션도 포함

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
                hours[i] = (week[i] / 3600.0).ToString(System.Globalization.CultureInfo.InvariantCulture);

            PostToWeb("week:" + string.Join(",", hours));
        }
        private void OpenStats()
        {
            // 이번 주 기록에 지금 재고 있는 시간까지 더해서 넘김
            int[] week = (int[])weekSeconds.Clone();
            if (timer.State != TimerState.Stopped)
                week[StudyStats.DayIndex(DateTime.Today)] += timer.GetElapsedSeconds();

            dialogOpen = true;   // 집중 모드 창 이탈 판정 방지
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
        private void webView21_Click(object sender, EventArgs e)
        {

        }
    }
}
