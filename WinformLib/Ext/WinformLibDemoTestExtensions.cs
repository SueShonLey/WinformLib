using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinformLib.Ext
{
    /// <summary>
    /// Demo测试(仅限开发者使用)
    /// </summary>
    public class WinformLibDemoTestExtensions
    {
        /// <summary>
        /// 获取Demo列表
        /// </summary>
        /// <returns></returns>
        public static List<WinformLibDemoDto> GetDemoList()
        {
            List<WinformLibDemoDto> List = new List<WinformLibDemoDto>
            {
                new WinformLibDemoDto { Id = "1001", Name = "张三", Gender = "男", Age = 17 },
                new WinformLibDemoDto { Id = "1002", Name = "李四", Gender = "女", Age = 19 },
                new WinformLibDemoDto { Id = "1003", Name = "王五", Gender = "男", Age = 18 }
            };
            return List;
        }

        /// <summary>
        /// 表格数据渲染
        /// </summary>
        public static void GetDataGridView(DataGridView dataGridView1)
        {
            dataGridView1.SetCommonWithCell<WinformLibDemoDto>(new DataGridViewExtentions.DataDisplayEntityCell<WinformLibDemoDto>
            {
                DataList = GetDemoList(),
                HeadtextList = new List<(Expression<Func<WinformLibDemoDto, object>> Feild, string TitileName, int Width)>
                {
                    //(x=>x.Id,"序号",100),
                    (x=>x.Name,"名称",100),
                    (x=>x.Gender,"性别",100),
                    (x=>x.Age,"年龄",100),
                }
            });
        }
    }

    public class WinformLibDemoDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
    }
}
