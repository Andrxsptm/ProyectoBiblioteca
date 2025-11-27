using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class FormAggEdit : Form
    {
        private Book book;

        public FormAggEdit()
        {
            InitializeComponent();
        }

        public FormAggEdit(Book book)
        {
            this.book = book;
        }
    }
}
