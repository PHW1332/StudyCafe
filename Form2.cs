using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskMain
{
    public partial class Form2 : Form
    {
        private const string MusicHint = "재생할 배경 음악의 URL을 입력하세요(Youtube)";
        public Form2()
        {
            InitializeComponent();
        }
        public int GoalMinutes
        {
            get
            {
                int minutes = (int)numHours.Value * 60 + (int)numMinutes.Value;
                return minutes;
            }
            set 
            {
                numHours.Value = value / 60;
                numMinutes.Value = value % 60;
            }
        }

        public String MusicUrl
        {
            get
            {
                if (txtMusicUrl.Text == MusicHint) return "";
                return txtMusicUrl.Text;
            }
            set
            {
                if (value == "") txtMusicUrl.Text = MusicHint;
                else txtMusicUrl.Text = value;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void txtMusicUrl_Enter(object sender, EventArgs e)
        {
            if (txtMusicUrl.Text == MusicHint)
                txtMusicUrl.Text = "";
        }

        private void txtMusicUrl_Leave(object sender, EventArgs e)
        {
            if (txtMusicUrl.Text == "")
                txtMusicUrl.Text = MusicHint;
        }
    }
}
