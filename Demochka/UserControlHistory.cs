using Demochka.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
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
    public partial class UserControlHistory : UserControl
    {
        private History history;
        private Demo26Context db;
        private FormHistory hform;
        public UserControlHistory(FormHistory _form, History _history)
        {
            InitializeComponent();
            this.history = _history;
            this.hform = _form;
            label1.Text = history.Login;
            label2.Text = history.Password;

        }

        private void button1_Click(object sender, EventArgs e)
        { using (Demo26Context db= new Demo26Context())
            {
                db.Histories.Remove(history);
                db.SaveChanges();
                hform.UpdateHistory(db.Histories.ToList());
            }
        }
    }
}
