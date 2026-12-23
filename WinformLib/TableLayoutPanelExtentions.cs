using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WinformLib.CustomizeFormsExtentions;

namespace WinformLib
{
    public static class TableLayoutPanelExtentions
    {
        /// <summary>
        /// 渲染控件：根据CustomizeValueInput列表动态生成Label+对应控件（输入框/下拉/单选/复选）
        /// </summary>
        /// <param name="Inputs">控件配置列表</param>
        /// <param name="tableLayoutPanel">目标TableLayoutPanel</param>
        /// <param name="leftPercent">Label列宽度占比（0-100）</param>
        public static void SetCommon(this TableLayoutPanel tableLayoutPanel, List<CustomizeValueInput> Inputs, TableLayoutPanelCellBorderStyle CellStyle = TableLayoutPanelCellBorderStyle.Single, double? LeftPercent = null)
        {
            // 原有逻辑：先隐藏控件
            tableLayoutPanel.Visible = false;
            // 空值校验
            if (Inputs == null || Inputs.Count == 0)
            {
                tableLayoutPanel.Controls.Clear();
                tableLayoutPanel.RowCount = 0;
                tableLayoutPanel.ColumnCount = 0;
                tableLayoutPanel.Visible = true; // 空值时恢复显示
                return;
            }

            // ========== 优化1：开启TableLayoutPanel双缓冲（核心，消除重绘闪烁） ==========
            tableLayoutPanel.SetDoubleBuffered(true);

            // ========== 优化2：暂停布局更新，所有渲染操作完成后再一次性计算 ==========
            //tableLayoutPanel.SuspendLayout();

            try
            {
                // 1. 清空原有控件和样式（原有逻辑不变）
                tableLayoutPanel.Controls.Clear();
                tableLayoutPanel.RowStyles.Clear();
                tableLayoutPanel.ColumnStyles.Clear();

                // 2. 基础布局配置：2列（Label列 + 控件列）（原有逻辑不变）
                tableLayoutPanel.ColumnCount = 2;
                if (LeftPercent != null)
                {
                    if (LeftPercent.Value < 0 || LeftPercent.Value > 100)
                    {
                        throw new ArgumentException("leftPercent（标签宽度比例）的值必须在0到100之间");
                    }
                    tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, (float)LeftPercent.Value));
                    tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, (float)(100 - LeftPercent.Value)));
                }
                else
                {
                    tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                    tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                }

                // 3. 设置行数和行高（原有逻辑不变，仅优化行高计算：避免浮点数精度问题）
                tableLayoutPanel.RowCount = Inputs.Count;
                for (int i = 0; i < Inputs.Count; i++)
                {
                    var item = Inputs[i];
                    float rowHeight = item.Height;

                    if (rowHeight > 0)
                    {
                        // 指定高度
                        tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
                    }
                    else
                    {
                        // 默认自动适配
                        tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    }

                    Label label = new Label
                    {
                        Text = item.Label,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    tableLayoutPanel.Controls.Add(label, 0, i);

                    Control control = CreateControlByType(item, Convert.ToInt32(tableLayoutPanel.GetColumnWidths()[1]));
                    tableLayoutPanel.Controls.Add(control, 1, i);
                }


                // 可选：TableLayoutPanel整体样式（原有逻辑不变）
                tableLayoutPanel.CellBorderStyle = CellStyle;
                tableLayoutPanel.AutoScroll = true;

            }
            finally
            {
                // ========== 优化3：恢复布局+强制刷新，一次性完成所有重绘和布局计算 ==========
                //tableLayoutPanel.ResumeLayout(true); // true=立即执行布局计算+重绘
                tableLayoutPanel.Refresh(); // 强制刷新控件，确保渲染完整
            }

            // 原有逻辑：恢复显示
            tableLayoutPanel.Visible = true;
        }


        /// <summary>
        /// 读取控件值：返回 Label -> 选中/输入值 的字典
        /// </summary>
        /// <param name="tableLayoutPanel">目标TableLayoutPanel</param>
        /// <returns>键=Label文本，值=控件值（复选框用英文逗号分隔多个值）</returns>
        public static Dictionary<string, string> GetCommon(this TableLayoutPanel tableLayoutPanel)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            if (tableLayoutPanel.RowCount == 0 || tableLayoutPanel.ColumnCount < 2)
            {
                return result;
            }

            // 遍历每一行，读取Label和对应控件值
            for (int i = 0; i < tableLayoutPanel.RowCount; i++)
            {
                // 获取Label文本（第0列）
                Label label = tableLayoutPanel.GetControlFromPosition(0, i) as Label;
                if (label == null || string.IsNullOrEmpty(label.Text))
                {
                    continue;
                }

                // 获取控件（第1列）
                Control control = tableLayoutPanel.GetControlFromPosition(1, i);
                if (control == null)
                {
                    result.Add(label.Text, string.Empty);
                    continue;
                }

                // 根据控件类型读取值
                string value = GetControlValue(control);
                result.Add(label.Text, value);
            }

            return result;
        }

        /// <summary>
        /// 清空控件输入
        /// </summary>
        public static void ClearInput(this TableLayoutPanel tableLayoutPanel)
        {
            if (tableLayoutPanel.RowCount == 0 || tableLayoutPanel.ColumnCount < 2)
            {
                return ;
            }

            // 遍历每一行，读取Label和对应控件值
            for (int i = 0; i < tableLayoutPanel.RowCount; i++)
            {
                // 获取Label文本（第0列）
                Label label = tableLayoutPanel.GetControlFromPosition(0, i) as Label;
                if (label == null || string.IsNullOrEmpty(label.Text))
                {
                    continue;
                }

                // 获取控件（第1列）
                Control control = tableLayoutPanel.GetControlFromPosition(1, i);
                if (control == null)
                {
                    continue;
                }

                // 根据控件类型读取值
                ClearControlValue(control);
            }
        }

        #region 私有辅助方法
        /// <summary>
        /// 根据FormControlType创建对应控件，并设置默认值
        /// </summary>
        private static Control CreateControlByType(CustomizeValueInput input, int width)
        {
            Control control = null;
            List<string> defaultValues = string.IsNullOrEmpty(input.DefaultValue)
                ? new List<string>()
                : input.DefaultValue.Split(',').ToList();

            switch (input.FormControlType)
            {
                case FormControlType.InputBox:
                    // 输入框
                    TextBox textBox = new TextBox
                    {
                        Dock = DockStyle.Fill,
                        Anchor = AnchorStyles.Left,
                        Width = width,
                        TabStop =false,//不自动获取焦点
                        Text = defaultValues.FirstOrDefault() ?? string.Empty,
                        Enabled = input.Enable,
                        WordWrap = true,
                        Multiline = true
                    };
                    if(input.Height > 0)
                    {
                        textBox.Height = input.Height;
                    }
                    control = textBox;
                    break;                
                
                case FormControlType.NumberBox:
                    // 数字输入框
                    NumericUpDown number = new NumericUpDown
                    {
                        Dock = DockStyle.Fill,
                        Anchor = AnchorStyles.Left,
                        Width = width,
                        Enabled = input.Enable,
                        Maximum = int.MaxValue,
                    };
                    if (!string.IsNullOrEmpty(input.DefaultValue))
                    {
                        number.Value = decimal.TryParse(input.DefaultValue, out var outDecimal) ? outDecimal : 0;
                    }
                    control = number;
                    break;

                case FormControlType.DropDown:
                case FormControlType.DropText:
                    // 下拉框
                    ComboBox comboBox = new ComboBox
                    {
                        Dock = DockStyle.Fill,
                        Anchor = AnchorStyles.Left,
                        Width = width,
                        DropDownStyle = input.FormControlType == FormControlType.DropText ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList, 
                        Enabled = input.Enable,
                    };
                    comboBox.Items.AddRange(input.Value.ToArray());
                    // 设置默认值
                    if (defaultValues.Any() && comboBox.Items.Contains(defaultValues.FirstOrDefault()))
                    {
                        comboBox.SelectedItem = defaultValues.FirstOrDefault();
                    }
                    else
                    {
                        comboBox.SelectedIndex = 0;
                    }
                    control = comboBox;
                    break;

                case FormControlType.RadioButton:
                    // 单选框组（FlowLayoutPanel包裹，水平排列）
                    FlowLayoutPanel radioPanel = new FlowLayoutPanel
                    {
                        //Dock = DockStyle.Fill,
                        Anchor = AnchorStyles.Left,
                        Width = width,
                        FlowDirection = FlowDirection.LeftToRight,
                        WrapContents = true,
                        AutoSize = true,
                        Height = input.Height,
                        MaximumSize = new Size(width, 0)
                    };
                    // 创建单选框（同一组互斥）
                    string radioGroupName = $"radio_{input.Label.Replace(" ", "_")}";
                    foreach (string option in input.Value)
                    {
                        RadioButton rb = new RadioButton
                        {
                            Text = option,
                            Name = radioGroupName,
                            Enabled = input.Enable,
                            AutoSize = true,
                        };
                        // 设置默认选中
                        if (defaultValues.Contains(option))
                        {
                            rb.Checked = true;
                        }
                        radioPanel.Controls.Add(rb);
                    }
                    control = radioPanel;
                    break;

                case FormControlType.CheckBox:
                    // 复选框组（FlowLayoutPanel包裹，水平排列）
                    FlowLayoutPanel checkPanel = new FlowLayoutPanel
                    {
                        //Dock = DockStyle.Fill,
                        Anchor = AnchorStyles.Left,
                        Width = width,
                        FlowDirection = FlowDirection.LeftToRight,
                        WrapContents = true,
                        AutoSize = true,
                        Height = input.Height,
                        MaximumSize = new Size(width, 0)
                    };
                    foreach (string option in input.Value)
                    {
                        CheckBox cb = new CheckBox
                        {
                            Text = option,
                            Enabled = input.Enable,
                            AutoSize = true,
                        };
                        // 设置默认选中
                        if (defaultValues.Contains(option))
                        {
                            cb.Checked = true;
                        }
                        checkPanel.Controls.Add(cb);
                    }
                    control = checkPanel;
                    break;
            }

            return control ?? new TextBox(); // 兜底返回输入框
        }

        /// <summary>
        /// 读取不同类型控件的值
        /// </summary>
        private static string GetControlValue(Control control)
        {
            switch (control)
            {
                // 输入框
                case TextBox textBox:
                    return textBox.Text;
                // 数字输入框
                case NumericUpDown numericUp:
                    return numericUp.Value.ToString();
                // 下拉框
                case ComboBox comboBox:
                    return comboBox.Text?.ToString() ?? string.Empty;

                // 单选框组（FlowLayoutPanel）
                case FlowLayoutPanel radioPanel when radioPanel.Controls.OfType<RadioButton>().Any():
                    var selectedRadio = radioPanel.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
                    return selectedRadio?.Text ?? string.Empty;

                // 复选框组（FlowLayoutPanel）
                case FlowLayoutPanel checkPanel when checkPanel.Controls.OfType<CheckBox>().Any():
                    var selectedChecks = checkPanel.Controls.OfType<CheckBox>().Where(c => c.Checked).Select(c => c.Text);
                    return string.Join(",", selectedChecks);

                default:
                    return string.Empty;
            }
        }

        private static void ClearControlValue(Control control)
        {
            switch (control)
            {
                case TextBox textBox:
                    textBox.Clear();
                    break;

                case NumericUpDown numericUp:
                    numericUp.Value = numericUp.Minimum;
                    break;

                case ComboBox comboBox:
                    if (comboBox.Items.Count > 0)
                        comboBox.SelectedIndex = 0;
                    else
                    {
                        comboBox.SelectedIndex = -1;
                        comboBox.Text = string.Empty;
                    }
                    break;

                case FlowLayoutPanel radioPanel when radioPanel.Controls.OfType<RadioButton>().Any():
                    var radios = radioPanel.Controls.OfType<RadioButton>().ToList();
                    // 全部取消，再选中第一个
                    foreach (var rb in radios)
                        rb.Checked = false;
                    radios[0].Checked = true;
                    break;

                case FlowLayoutPanel checkPanel when checkPanel.Controls.OfType<CheckBox>().Any():
                    foreach (var cb in checkPanel.Controls.OfType<CheckBox>())
                        cb.Checked = false;
                    break;

                default:
                    break;
            }
        }
        #endregion
    }
}
