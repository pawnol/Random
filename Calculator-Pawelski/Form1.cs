using System;
using System.Diagnostics;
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
    public partial class FormCalculator : Form
    {
        private bool isNewOpertation;
        private List<Expression> memory;

        public FormCalculator()
        {
            InitializeComponent();
            isNewOpertation = true;
            memory = new List<Expression>();
        }

        private void SymbolKeys_Click(object sender, EventArgs args)
        {
            Button button = (Button)sender;
            if (isNewOpertation)
            {
                isNewOpertation = false;
                labelOutput.Text = "";
            }
            labelOutput.Text += button.Text;
        }

        private void buttonEquals_Click(object sender, EventArgs e)
        {
            try
            {
                Expression expression = new Expression(labelOutput.Text);
                labelOutput.Text = expression.Result.ToString();
                memory.Add(expression);
            }
            catch (Exception ex)
            {
                labelOutput.Text = ex.Message;
            }
            isNewOpertation = true;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            labelOutput.Text = "0";
            isNewOpertation = true;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (labelOutput.Text.Length > 1)
            {
                labelOutput.Text = labelOutput.Text.Substring(0, labelOutput.Text.Length - 1);
            }
            else
            {
                labelOutput.Text = "0";
                isNewOpertation = true;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void viewStepsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSteps newStepsWindows = new FormSteps(memory);
            newStepsWindows.Show();
        }

        private void buttonMemory_Click(object sender, EventArgs e)
        {
            if (isNewOpertation)
            {
                labelOutput.Text = "";
                isNewOpertation = false;
            }
            if (memory.Count > 0)
            {
                Expression last = memory[memory.Count - 1];
                labelOutput.Text += last.Result.ToString();
            }
        }
    }
}
