using Demochka.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demochka
{
    public partial class FormHistory : Form
    {
        private Demo26Context db;
        private List<History>list;
        public FormHistory()
        {
            InitializeComponent();
            db = new Demo26Context();
            list= db.Histories.ToList();
            UpdateHistory(list);
        }
        public void UpdateHistory(List<History>list)
        {
           panel1.Controls.Clear();
            int y = 0;
            foreach(History his in list)
            {
               
                UserControlHistory uc = new UserControlHistory(this, his);
                uc.Top = y;
                panel1.Controls.Add(uc);
                y += uc.Height;

            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            MainForm form = new MainForm();
            form.ShowDialog();
            this.Close();
        }
    }
}
