using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing.Text;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WinformLib;
using static WinformLib.CustomizeFormsExtentions;
using static WinformLib.FlowLayoutPanelExtentions;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private static NotifyIcon notifyIcon1 = new NotifyIcon();
        public Form1()
        {
            InitializeComponent();
            this.SetCommon(new FormSettings
            {

            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            //var keys = textBox2.Text;
            //var values = textBox3.Text;
            DictPersistentDataExtensions.Set("keys", new ABCDEMO
            {
                id = "123",
                name = "myname"
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //var keys = textBox2.Text;
            //var values = textBox3.Text;
            //var value = DictPersistentDataExtensions.Get(keys);
            //label1.Text = value?.ToString();
            var value = DictPersistentDataExtensions.Get<ABCDEMO>("keys");
        }
    }

    public class ABCDEMO
    {
        public string name { get; set; }
        public string id { get; set; }
    }
}