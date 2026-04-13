using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CloudyApi;

namespace v1._0
{
    public partial class Form1 : Form
    {
        private void Inject()
        {
            if (CloudyApi.Api.misc.isRobloxOpen())
            {
                if (CloudyApi.Api.External.IsInjected())
                {
                    MessageBox.Show("Goria - The Executor Is Already Injected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    CloudyApi.Api.External.inject();
                }
            }
            else
            {
                MessageBox.Show("Goria - Please Open Roblox Before is Injecting!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Execute(string code)
        {
            if (CloudyApi.Api.External.IsInjected())
            {
                CloudyApi.Api.External.execute(code);
            }
            else
            {
                MessageBox.Show("Goria - Please Inject Before Executing The Script!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Inject();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Execute(Editor.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Editor.Text = string.Empty;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog of = new OpenFileDialog()) { 
                if (of.ShowDialog() == DialogResult.OK)
                {
                    string ScriptFile = of.FileName;
                    string Scriptcode = File.ReadAllText(ScriptFile);

                    Editor.Text = Scriptcode;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog of = new OpenFileDialog()) {
                if (of.ShowDialog() == DialogResult.OK)
                {
                    string ScriptFile = of.FileName;
                    string Scriptcode = File.ReadAllText(ScriptFile);

                    Execute(Scriptcode);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sf = new SaveFileDialog()) { 
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    string ScriptFile = sf.FileName;

                    File.WriteAllText(ScriptFile, Editor.Text);
                }
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
