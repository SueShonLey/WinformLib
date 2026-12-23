using Newtonsoft.Json;
using System;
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
using WinformLib.Ext;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static WinformLib.CustomizeFormsExtentions;
using static WinformLib.FlowLayoutPanelExtentions;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.SetCommon(new FormSettings
            {

            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //this.TopMost = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //WinformLibDemoTestExtensions.GetTabLayOut(tableLayoutPanel1);


            WinformLibDemoTestExtensions.GetCusForm(this);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //var dict = tableLayoutPanel1.GetCommon();
            //this.PopUpTips(JsonConvert.SerializeObject(dict));
            //tableLayoutPanel1.ClearInput();
        }
    }

    public static class DataGridRightClickExt
    {

    }

    public class StudentDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
    }


}