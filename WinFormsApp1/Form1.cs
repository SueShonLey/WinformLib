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
            // 新建10条示例数据
            var list = GetTestList()
                       .WhereIfControls(textBox1, x => x.Name.Contains(textBox1.Text))
                       .WhereIfControls(comboBox1, x => x.Type == comboBox1.SelectedIndex)
                       .WhereIfControls(numericUpDown1, x => x.Count >= numericUpDown1.Value);
            dataGridView1.SetCommon(list, new List<(Expression<Func<GoodsInfo, object>> fields, string name, int width)>
            {
                (x=>x.Id,"Id",50),
                (x=>x.Name,"Name",100),
                (x=>x.Type,"Type",100),
                (x=>x.Count,"Count",100),
                (x=>x.Remark,"Remark",300)
            });
        }

        private static List<GoodsInfo> GetTestList()
        {
            var goodsList = new List<GoodsInfo>
                {
                    new GoodsInfo{Id=1,Name="商品A",Type=1,Count=10,Remark="商品A Type1 Count10"},
                    new GoodsInfo{Id=2,Name="商品B",Type=2,Count=22,Remark="商品B Type2 Count22"},
                    new GoodsInfo{Id=3,Name="商品C",Type=1,Count=5,Remark="商品C Type1 Count5"},
                    new GoodsInfo{Id=4,Name="商品D",Type=2,Count=36,Remark="商品D Type2 Count36"},
                    new GoodsInfo{Id=5,Name="商品E",Type=1,Count=8,Remark="商品E Type1 Count8"},
                    new GoodsInfo{Id=6,Name="商品F",Type=2,Count=15,Remark="商品F Type2 Count15"},
                    new GoodsInfo{Id=7,Name="商品G",Type=1,Count=41,Remark="商品G Type1 Count41"},
                    new GoodsInfo{Id=8,Name="商品H",Type=2,Count=29,Remark="商品H Type2 Count29"},
                    new GoodsInfo{Id=9,Name="商品I",Type=1,Count=12,Remark="商品I Type1 Count12"},
                    new GoodsInfo{Id=10,Name="商品J",Type=2,Count=7,Remark="商品J Type2 Count7"},
                };
            return goodsList;
        }
    }

    public class GoodsInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Type { get; set; } //1/2
        public int Count { get; set; }
        public string Remark { get; set; }
    }
}