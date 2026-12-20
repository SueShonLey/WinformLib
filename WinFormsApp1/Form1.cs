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
        public Form1()
        {
            InitializeComponent();
            this.SetCommon(new FormSettings
            {

            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<StudentDto> studentList = new List<StudentDto>
            {
                new StudentDto { Id = "1001", Name = "张三", Gender = "男", Age = 17 },
                new StudentDto { Id = "1002", Name = "李四", Gender = "女", Age = 19 },
                new StudentDto { Id = "1003", Name = "王五", Gender = "男", Age = 18 }
            };

            dataGridView1.SetCommonWithCell<StudentDto>(new DataGridViewExtentions.DataDisplayEntityCell<StudentDto>
            {
                DataList = studentList,
                HeadtextList = new List<(Expression<Func<StudentDto, object>> Feild, string TitileName, int Width)>
                {
                    //(x=>x.Id,"ID",100),
                    (x=>x.Name,"名称",100),
                    (x=>x.Gender,"性别",100),
                    (x=>x.Age,"年龄",100),
                }
            });

            List<string> items = new List<string> { "展示名称", "展示全部","女性专属" };
            dataGridView1.InitRightItems<StudentDto>(items, (entity, item) =>
            {
                if (item.Equals("展示名称"))
                {
                    MessageBox.Show(entity.Name);
                }
                else if (item.Equals("展示全部"))
                {
                    MessageBox.Show(JsonConvert.SerializeObject(entity, Formatting.Indented));
                }
                else if (item.Equals("女性专属"))
                {
                    MessageBox.Show("女性专属");
                }
            }, (entity) =>
            {
                if(entity.Gender == "女")
                {
                    return items;
                }
                var list = items.Where(x=>!x.Equals("女性专属")).ToList();
                return list;
            });


        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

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