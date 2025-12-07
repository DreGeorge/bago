using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace design
{
    public partial class ChangePasswordForm : Form
    {
        private readonly string _email;
        public ChangePasswordForm(string email)
        {
            InitializeComponent();
            _email = email;
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {

        }
    }
}
