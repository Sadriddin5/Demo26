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
    public partial class MainForm : Form
    {
        private List<Order> orders;
        private Demo26Context db;
        public MainForm()
        {
            InitializeComponent();
            db = new Demo26Context();
            orders = db.Orders.ToList();
            UpdateOrder(orders);
            if (Form1.Employee != null)
            {

                label1.Text = Form1.Employee.LastName + ".  " + Form1.Employee.FirstName.Substring(0, 1) + ".  " + Form1.Employee.Patrynomics.Substring(0, 1) + ".";
                label2.Text = Form1.Employee.Job;
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Photo\" + Form1.Employee.Photo);

                if (Form1.Employee.Job == "Продавец")
                {
                    button1.Visible = true;
                    button2.Visible = false;
                    button3.Visible = false;
                    button4.Visible = false;

                }
                else if (Form1.Employee.Job == "Администратор")
                {
                    button1.Visible = true;
                    button2.Visible = true;
                    button3.Visible = true;
                    button4.Visible = true;

                }
                else if (Form1.Employee.Job == "Старший смены")
                {
                    button1.Visible = true;
                    button2.Visible = true;
                    button3.Visible = false;
                    button4.Visible = false;

                }


            }
            else if (Form1.Client != null)
            {
                label1.Text = Form1.Client.LastName + ".  " + Form1.Client.FirstName.Substring(0, 1) + ".  " + Form1.Client.Patrynomic.Substring(0, 1) + ".";
                label2.Text = "Клиент";
                pictureBox1.Visible = false;
                button1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
            }

        }
        public void UpdateOrder(List<Order> list)
        {
            panel1.Controls.Clear();
            int y = 0;
            foreach (Order o in list)
            {
                UserControlOrder uc = new UserControlOrder(this, o);
                uc.Top = y;
                panel1.Controls.Add(uc);
                y += uc.Height;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddORder form = new AddORder(new Order());
            if (form.ShowDialog() == DialogResult.OK)
            {
                List<Client> cls = db.Clients.ToList();
                Order or = new Order();
                or.DateCreate = DateOnly.FromDateTime(form.dateTimePicker1.Value);
                or.DateClose = DateOnly.FromDateTime(form.dateTimePicker2.Value);
                or.CodeClient = form.comboBox1.SelectedValue?.ToString();
                or.Status = form.comboBox2.SelectedItem.ToString();
                or.TimeOrder = form.textBox1.Text;
                or.TimeRental = form.textBox2.Text;
                db.Orders.Add(or);
                db.SaveChanges();
                UpdateOrder(db.Orders.ToList());

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormHistory form = new FormHistory();
            form.ShowDialog();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Tovar t= new Tovar();
            t.ShowDialog();
            this.Hide();

        }
    }
}
