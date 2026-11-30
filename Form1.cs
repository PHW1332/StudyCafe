using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace StudyCafe
{
    public partial class Form1 : Form
    {
        private WebView2 webView;
        private int _bgTickCounter = 0;
        private int _bgStep = 1; // 1 ~ 5 프레임
        private bool _isNightMode = false;

        public Form1()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (timer1 != null && timer1.Interval <= 0)
            {
                timer1.Interval = 500;
            }
        }

        private async void InitializeWebView()
        {
            webView = webView21;
            if (webView == null)
            {
                return;
            }

            webView.Dock = DockStyle.Fill;
            webView.BringToFront();

            await webView.EnsureCoreWebView2Async();

            string uiFolder = ResolveUiFolder();

            webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "app.local",
                uiFolder,
                CoreWebView2HostResourceAccessKind.Allow);

            webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
            webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;

            webView.CoreWebView2.Navigate("https://app.local/index.html");
        }

        private string ResolveUiFolder()
        {
            string baseUi = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ui");
            if (Directory.Exists(baseUi))
            {
                return baseUi;
            }

            string startupUi = Path.Combine(Application.StartupPath, "ui");
            if (Directory.Exists(startupUi))
            {
                return startupUi;
            }

            return baseUi;
        }

        private void CoreWebView2_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (!e.IsSuccess)
            {
                return;
            }

            SendBgStep();

            if (timer1 != null && !timer1.Enabled)
            {
                timer1.Start();
            }
        }

        private void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string msg = e.TryGetWebMessageAsString();
            if (string.IsNullOrWhiteSpace(msg))
            {
                return;
            }

            if (msg.StartsWith("bgMode:"))
            {
                string mode = msg.Substring("bgMode:".Length).Trim();
                _isNightMode = string.Equals(mode, "night", StringComparison.OrdinalIgnoreCase);
                SendBgStep();
            }
            else if (msg == "openSettings")
            {
                // 설정 창 열기 로직 연결
            }
            else if (msg == "openStats")
            {
                // 통계 창 열기 로직 연결
            }
        }

        private void SendBgStep()
        {
            if (webView?.CoreWebView2 == null)
            {
                return;
            }

            webView.CoreWebView2.PostWebMessageAsString($"bg:{_bgStep}");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _bgTickCounter++;

            // timer1.Interval * 2 마다 1프레임씩 1 -> 2 -> 3 -> 4 -> 5 -> 1 순환
            if (_bgTickCounter % 2 == 0)
            {
                _bgStep = (_bgStep % 5) + 1;
                SendBgStep();
            }
        }

        private void webView21_Click(object sender, EventArgs e)
        {
        }
    }
}