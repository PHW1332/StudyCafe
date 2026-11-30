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
            btnAddSubject.Click += btnAddSubject_Click;
            btnRemoveSubject.Click += btnRemoveSubject_Click;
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
        public string Subjects
        {
            get
            {
                List<string> list = new List<string>();
                foreach (object item in lstSubjects.Items)
                {
                    list.Add(item.ToString());
                }
                return string.Join(",", list);
            }
            set
            {
                lstSubjects.Items.Clear();
                foreach (string name in value.Split(','))
                {
                    if (name.Trim() != "")
                        lstSubjects.Items.Add(name.Trim());
                }
            }
        }

        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            string name = txtSubject.Text.Trim();
            if (name == "") return;

            if (name.Contains(","))
            {
                MessageBox.Show("과목 이름에 쉼표는 사용할 수 없습니다.");
                return;
            }
            if (name.Length > StudyTimer.MaxSubjectLength)
            {
                MessageBox.Show("과목 이름은 " + StudyTimer.MaxSubjectLength + "자까지 가능합니다.");
                return;
            }
            if (lstSubjects.Items.Contains(name))
            {
                MessageBox.Show("이미 존재하는 과목입니다.");
                return;
            }

            lstSubjects.Items.Add(name);
            txtSubject.Text = "";
        }

        private void btnRemoveSubject_Click(object sender, EventArgs e)
        {
            if (lstSubjects.SelectedItem == null) return;

            if (lstSubjects.Items.Count <= 1)
            {
                MessageBox.Show("과목은 하나 이상 있어야 합니다.");
                return;
            }

            lstSubjects.Items.Remove(lstSubjects.SelectedItem);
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
