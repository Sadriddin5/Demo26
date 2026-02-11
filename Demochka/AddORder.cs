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
    public partial class AddORder : Form
    { private Demo26Context db;
        public AddORder(Order order)
        {
            InitializeComponent();
            db = new Demo26Context();
           List<Client> clients = db.Clients.ToList();
            List<string> status = new List<string>()
            {
                "Новая", "Закрыта", "В прокате"
            };
            DateOnly date1 = DateOnly.FromDateTime(dateTimePicker1.Value);
            DateOnly? date2 = DateOnly.FromDateTime(dateTimePicker2.Value);

            comboBox1.DataSource = clients;
            comboBox1.DisplayMember = "FirstName";
            comboBox1.SelectedIndex = -1;
            comboBox1.ValueMember = "Code";
            comboBox2.DataSource=status;
            
            textBox1.Text = order.TimeOrder;
            textBox2.Text = order.TimeRental;
            dateTimePicker1.Value = order.DateCreate.ToDateTime(TimeOnly.MinValue);

            if (order.DateClose.HasValue)
            {
                dateTimePicker2.Value = order.DateClose.Value.ToDateTime(TimeOnly.MinValue);
            }
            if (!string.IsNullOrEmpty(order.CodeClient))
            {
                comboBox1.SelectedValue = order.CodeClient;  
            }

            
            if (!string.IsNullOrEmpty(order.Status))
            {
                comboBox2.SelectedItem = order.Status;  
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
