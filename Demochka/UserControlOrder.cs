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
    public partial class UserControlOrder : UserControl
    {
        private Order order;
        private MainForm mainForm;
        private Demo26Context db;
        public UserControlOrder(MainForm _mainForm, Order _order)
        {
            InitializeComponent();
            this.mainForm = _mainForm;
            this.order = _order;
            db = new Demo26Context();
            if (Form1.Employee == null)
            {
                button1.Visible = false;
                button2.Visible = false;
            }
            label1.Text = order.DateCreate.ToString();
            if (order.DateClose != null)
            {
                label2.Text = order.DateClose.ToString();
            }
            else label2.Text = "Ещё не завершен";
            label3.Text = order.Status;
            label4.Text = order.TimeOrder.ToString();
            label5.Text = order.TimeRental;
            label6.Text = "ID клиента: " + order.CodeClient.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (Demo26Context db = new Demo26Context())
            {
                db.Orders.Remove(order);
                db.SaveChanges();
                mainForm.UpdateOrder(db.Orders.ToList());
                if (!db.Orders.Contains(order))
                {
                    MessageBox.Show($"Заказ с ID {order.Id} успешно удален");

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddORder form = new AddORder(order);
            if (form.ShowDialog() == DialogResult.OK)
            {
                order.DateCreate = DateOnly.FromDateTime(form.dateTimePicker1.Value);

                if (form.dateTimePicker2.Value != null)
                {
                    order.DateClose = DateOnly.FromDateTime(form.dateTimePicker2.Value);
                }
                else
                {
                    order.DateClose = null;
                }

                order.TimeOrder=form.textBox1.Text;
                order.TimeRental=form.textBox2.Text;
                order.CodeClient = form.comboBox1.SelectedValue?.ToString();
                order.Status = form.comboBox2.SelectedItem?.ToString();

            }
            using (Demo26Context db = new Demo26Context())
                {
                db.Orders.Update(order);
                db.SaveChanges();
                mainForm.UpdateOrder(db.Orders.ToList());
                }
        }
    }
}
