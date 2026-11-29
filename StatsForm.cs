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
    public partial class StatsForm : Form
    {
        public StatsForm()
        {
            InitializeComponent();
        }

        private void StatsForm_Load(object sender, EventArgs e)
        {

        }

        public void ShowData(int[] weekSeconds, int goalMinutes)
        {
            graphPanel.SetData(weekSeconds, goalMinutes);
        }
        public void ShowSubjects(Dictionary<string, int> subjects)
        {
            subjectBars.SetData(subjects);
        }
    }

}
