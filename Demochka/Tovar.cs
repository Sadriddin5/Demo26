using Demochka.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demochka
{
    public partial class Tovar : Form
    {
        private Demo26Context db;
        private List<Service> list;

        public Tovar()
        {
            InitializeComponent();
            db= new Demo26Context();
            list=db.Services.ToList();
            UpdateSer(list);
        }
        public void UpdateSer(List<Service> li)
        {
            panel1.Controls.Clear();
            int y = 0;
            foreach(Service s in li)
            {
                UserControlTovar uc = new UserControlTovar(this, s);
                uc.Top=y;
                panel1.Controls.Add(uc);
                y += uc.Height;

            }
        }
    }
}
