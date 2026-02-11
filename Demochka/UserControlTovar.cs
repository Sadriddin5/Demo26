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
    public partial class UserControlTovar : UserControl
    {
        private Tovar tovar;
        private Service service;
        public UserControlTovar(Tovar _tovar,Service _service)
        {
            InitializeComponent();
            this.tovar = _tovar;
            this.service = _service;
            label1.Text = service.CodeService;
            label2.Text = service.PriceService.ToString();
            label3.Text = service.NameService.ToString();
        }
    }
}
