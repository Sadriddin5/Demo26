using Demochka.Models;
using Microsoft.VisualBasic.ApplicationServices;

namespace Demochka
{
    public partial class Form1 : Form
    {
        private Demo26Context db;
        public static Employee? Employee { get; set; }
        public static Client? Client { get; set; }
        public static Form1? Instance;
        public Form1()
        {
            InitializeComponent();
           
            Instance = this;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Demo26Context db= new Demo26Context())
            {
                Employee emp = db.Employees.FirstOrDefault(p => p.Email == textBox1.Text);
                Client cl = db.Clients.FirstOrDefault(p => p.Email == textBox1.Text);
                if (emp != null)
                {
                    Employee = emp;
                    if (emp.Password == textBox2.Text)
                    {
                        History hs = db.Histories.FirstOrDefault(p => p.Login == textBox1.Text);
                        if (hs != null)
                        {
                            hs.Count += 1;
                            db.SaveChanges();

                        }
                        else
                        {
                            hs = new History()
                            {
                                Login = textBox1.Text,
                                Password = textBox2.Text,
                                Count = 1
                            };
                            db.Histories.Add(hs);
                            db.SaveChanges();
                        }
                        MainForm form = new MainForm();
                        form.Show();
                        this.Hide();
                    }
                }
                else if (cl != null)
                {
                    Client= cl;
                    if (cl.Password == textBox2.Text)
                    {
                        History hs = db.Histories.FirstOrDefault(p => p.Login == textBox1.Text);
                        if (hs != null)
                        {
                            hs.Count += 1;
                            db.SaveChanges();
                        }
                        else
                        {
                            hs = new History()
                            {
                                Login = textBox1.Text,
                                Password = textBox2.Text,
                                Count = 1
                            };
                            db.Histories.Add(hs);  
                            db.SaveChanges();
                        }
                        MainForm form = new MainForm();
                        form.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Такого пользователья не существует");

                }
            }

        }
    }
}
