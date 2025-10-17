using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator_Pawelski
{
    public partial class FormSteps : Form
    {
        private List<Expression> _memory;

        public FormSteps(List<Expression> memory)
        {
            InitializeComponent();
            _memory = memory;
            foreach (Expression exp in _memory)
            {
                comboBoxExpressions.Items.Add(exp.StringExpression);
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void comboBoxExpressions_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach(Expression exp in _memory)
            {
                listBoxSteps.Items.Clear();
                if (exp.StringExpression == comboBoxExpressions.Text)
                {
                    foreach (string step in exp.Steps) 
                    {
                        listBoxSteps.Items.Add(step);
                    }
                    break;
                }
            }
        }
    }
}
