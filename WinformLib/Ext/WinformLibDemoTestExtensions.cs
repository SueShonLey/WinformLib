using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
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

        /// <summary>
        /// 自定义弹窗
        /// </summary>
        public static void GetCusForm(Form form)
        {
            var foods = new List<string> { "苹果", "香蕉", "橙子", "葡萄", "草莓", "芒果", "猕猴桃", "火龙果", "柚子", "荔枝", "龙眼", "菠萝" };
            var dict = form.SetCustomizeForms(new CustomizeFormsExtentions.CustomizeFormInput
            {
                inputs = new List<CustomizeFormsExtentions.CustomizeValueInput>
                {
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="111"
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="222",
                        FormControlType = CustomizeFormsExtentions.FormControlType.NumberBox,
                        //Value = new List<string>{"3","9"},
                        DefaultValue = "5"
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="333",
                        FormControlType = CustomizeFormsExtentions.FormControlType.CheckBox,
                        Value = foods,
                       Height = 100
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="444",
                       FormControlType = CustomizeFormsExtentions.FormControlType.RadioButton,
                        Value = foods,
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="555"
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="666"
                    },
                },
                DefualtControlWidth = 300,
            });
            form.PopUpTips(JsonSerializer.Serialize(dict, new JsonSerializerOptions
            {
                // 全部 Unicode 不转义
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            }));
        }


        /// <summary>
        /// 自定义弹窗
        /// </summary>
        public static void GetTabLayOut(TableLayoutPanel panel)
        {
            var foods = new List<string> { "苹果", "香蕉", "橙子", "葡萄", "草莓", "芒果", "猕猴桃", "火龙果", "柚子", "荔枝", "龙眼", "菠萝" };
            panel.SetCommon(new List<CustomizeFormsExtentions.CustomizeValueInput>
                {
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="111",
                       //Height = 100
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="222"
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="333",
                        FormControlType = CustomizeFormsExtentions.FormControlType.DropDown,
                        Value = foods,
                       //Height = 100
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="444",
                        FormControlType = CustomizeFormsExtentions.FormControlType.DropText,
                        Value = foods,
                      // Height = 100
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="555"
                    },
                    new CustomizeFormsExtentions.CustomizeValueInput
                    {
                        Label ="666"
                    }
            },LeftPercent:10);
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
