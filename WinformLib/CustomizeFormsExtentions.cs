using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinformLib;

namespace WinformLib
{
    public static class CustomizeFormsExtentions
    {
        private const int defaultWidth = 250;
        #region
        /// <summary>
        /// 自定义窗体UI及控件选项
        /// </summary>
        public class CustomizeFormInput
        {
            /// <summary>
            /// 内容选项
            /// </summary>
            public List<CustomizeValueInput> inputs { get; set; } = new List<CustomizeValueInput>();
            /// <summary>
            /// 自定义窗体的标题
            /// </summary>
            public string FormTitle { get; set; } = "自定义输入对话框";
            /// <summary>
            /// 标签和控件之间的距离(可选)
            /// </summary>
            public int LabelLocationX { get; set; } = -1;
            /// <summary>
            /// 自定义窗体的大小(可选)
            /// </summary>
            public (int Width, int Height) Size { get; set; } = (-1, -1);

            /// <summary>
            /// 是否继承原来窗体的背景图片
            /// </summary>
            public bool IsinheritBackPics { get; set; } = true;

            /// <summary>
            /// 展示窗体前执行（窗体回调）
            /// </summary>
            public Action<Form> funsForm { get; set; } = null;

            /// <summary>
            /// 控件默认宽度（改变该变量再改变checkbox/radiobox的宽度可实现多行效果）
            /// </summary>
            public int DefualtControlWidth { get; set; } = defaultWidth;

            /// <summary>
            /// 点击确定按钮后执行，若返回true则正常关闭弹窗，否则不关闭（窗体回调，常用于参数校验）
            /// </summary>
            public Func<Dictionary<string, string>, bool> funsBeforeClose { get; set; } = (a) => true;   

        }

        /// <summary>
        /// 自定义窗体控件选项
        /// </summary>
        public class CustomizeValueInput
        {
            /// <summary>
            /// 控件之间的垂直上下距离
            /// </summary>
            public int VertiPadding { get; set; } = 50;
            /// <summary>
            /// 控件类型
            /// </summary>

            public FormControlType FormControlType { get; set; } = FormControlType.InputBox;
            /// <summary>
            /// 标签内容
            /// </summary>
            public string Label { get; set; } = string.Empty;
            /// <summary>
            /// 单选、多选、下拉控件的选择值(必填) / 数字输入框的最小值和最大值（选填）
            /// </summary>
            public List<string> Value { get; set; } = new List<string>();
            /// <summary>
            /// 默认值(英文逗号分隔)
            /// </summary>
            public string DefaultValue { get; set; } = string.Empty;

            /// <summary>
            /// 是否启用
            /// </summary>
            public bool Enable { get; set; } = true;

            /// <summary>
            /// 控件高度(checkbox/radiobox为整体高度，改变控件默认宽度后改变该变量可实现多行效果)
            /// </summary>
            public int Height { get; set; } = -1;

            /// <summary>
            /// 文本控件输入提示语
            /// </summary>
            public string PlaceholderText { get; set; } 
        }

        /// <summary>
        /// 自定义窗体控件选项
        /// </summary>
        public enum FormControlType
        {
            InputBox = 1,     // 输入框
            DropDown = 2,     // 下拉框
            RadioButton = 3,  // 单选框
            CheckBox = 4 ,     // 复选框
            NumberBox = 5,     // 数字框
            DropText=6 //下拉框（允许自定义输入）
        }

        /// <summary>
        /// 自定义窗体方法
        /// </summary>
        public static Dictionary<string, string> SetCustomizeForms(this Form form,CustomizeFormInput inputDto)
        {
            // 基础验证
            var labels = inputDto.inputs.Select(x => x.Label).ToList();
            var labels_Distinct = labels.Distinct().ToList();
            if (labels.Count != labels_Distinct.Count)
            {
                throw new Exception("Label不允许重名！");
            }

            var inputs = inputDto.inputs;
            // 创建自定义窗体
            Form inputForm = new Form
            {
                Text = inputDto.FormTitle,
                MaximizeBox = false,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                Icon = form.Icon //继承原来的窗体的图标
            };
            if (inputDto.IsinheritBackPics)
            {
                inputForm.BackColor = form.BackColor;
                inputForm.BackgroundImage = form.BackgroundImage;
                inputForm.BackgroundImageLayout = form.BackgroundImageLayout;
            }

            // 常量声明，统一维护
            int defualtHeight = 30;
            int currentY = 15;
            int FormPadding = 15;//窗体内边距
            int defualtControlWidth = inputDto.DefualtControlWidth;//默认控件宽度（textbox,combobox）
            int horizontalSpacing = 10; // 单选框/复选框横向间距（解决文本重叠）
            //int btnTopMargin = 10; // 按钮与上方控件的间距（解决高度不足）

            // 存储各控件组
            Dictionary<string, List<CheckBox>> checkBoxGroups = new Dictionary<string, List<CheckBox>>();
            Dictionary<string, List<RadioButton>> radioButtonGroups = new Dictionary<string, List<RadioButton>>();
            Dictionary<string, TextBox> textBoxes = new Dictionary<string, TextBox>();
            Dictionary<string, NumericUpDown> NumberBoxes = new Dictionary<string, NumericUpDown>();
            Dictionary<string, ComboBox> comboBoxes = new Dictionary<string, ComboBox>();

            // 算出最大标签宽度
            var maxLabel = inputs.MaxBy(x => x.Label.Length)?.Label;
            int maxLabelWidth = GetLabelWith(maxLabel);
            var LabelAndValuePadding = inputDto.LabelLocationX > 0 ? inputDto.LabelLocationX : maxLabelWidth + 10;

            //算出控件最大宽度
            int maxControlWidth = defualtControlWidth;

            //添加控件
            foreach (var input in inputs)
            {
                // 添加标签
                Label label = new Label
                {
                    Text = input.Label,
                    Location = new System.Drawing.Point(FormPadding, currentY + 2),
                    AutoSize = true,
                    BackColor = Color.Transparent
                };
                inputForm.Controls.Add(label);
                var controlHeight = input.Height > 0 ? input.Height : defualtHeight;
                switch (input.FormControlType)
                {
                    case FormControlType.InputBox:
                        TextBox textBox = new TextBox
                        {
                            Location = new System.Drawing.Point(FormPadding + LabelAndValuePadding, currentY),
                            Width = defualtControlWidth,
                            Height = controlHeight,
                            Enabled = input.Enable,
                            Multiline= true,
                            PlaceholderText = input.PlaceholderText,
                            WordWrap = input.Height > 0,
                        };
                        inputForm.Controls.Add(textBox);
                        textBoxes[input.Label] = textBox;
                        if (!string.IsNullOrEmpty(input.DefaultValue))
                        {
                            textBox.Text = input.DefaultValue;
                        }
                        break;                    
                    case FormControlType.NumberBox:
                        NumericUpDown number = new NumericUpDown
                        {
                            Location = new System.Drawing.Point(FormPadding + LabelAndValuePadding, currentY),
                            Width = defualtControlWidth,
                            Height = controlHeight,
                            Enabled = input.Enable,
                            Maximum = int.MaxValue,
                        };
                        var firstValue = input.Value?.ElementAtOrDefault(0);
                        var secondValue = input.Value?.ElementAtOrDefault(1);
                        if (decimal.TryParse(firstValue,out var firstNumber))
                        {
                            number.Minimum = firstNumber;
                        }
                        if (decimal.TryParse(secondValue, out var secondNumber))
                        {
                            number.Maximum = secondNumber;
                        }
                        inputForm.Controls.Add(number);
                        NumberBoxes[input.Label] = number;
                        if (!string.IsNullOrEmpty(input.DefaultValue))
                        {
                            number.Value = decimal.TryParse(input.DefaultValue,out var outDecimal) ? outDecimal : 0;
                        }
                        break;
                    case FormControlType.DropDown:
                    case FormControlType.DropText:
                        ComboBox comboBox = new ComboBox
                        {
                            Location = new System.Drawing.Point(FormPadding + LabelAndValuePadding, currentY),
                            Width = defualtControlWidth,
                            Height = controlHeight,
                            DropDownStyle = input.FormControlType == FormControlType.DropText ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList,
                            Enabled = input.Enable,
                        };
                        comboBox.Items.AddRange(input?.Value?.ToArray());
                        inputForm.Controls.Add(comboBox);
                        comboBoxes[input?.Label] = comboBox;
                        if (!string.IsNullOrEmpty(input.DefaultValue))
                        {
                            comboBox.SetCommonItems(input.DefaultValue);
                        }
                        else
                        {
                            if(comboBox.Items != null && comboBox.Items.Count > 0)
                            {
                                comboBox.SelectedIndex = 0;
                            }
                        }
                        break;

                    case FormControlType.RadioButton:
                        #region 修复核心：为每组单选框创建独立Panel容器
                        int radioButtonX = 0;
                        // 创建FlowLayoutPanel，承载当前组所有单选框，解决全局互斥问题
                        FlowLayoutPanel radioPanel = new FlowLayoutPanel
                        {
                            Location = new System.Drawing.Point(FormPadding + LabelAndValuePadding, currentY),
                            Height = controlHeight,
                            Width = defualtControlWidth,
                            WrapContents = true,
                            AutoSize = false,
                            BackColor = Color.Transparent
                        };
                        radioButtonGroups[input.Label] = new List<RadioButton>();
                        foreach (var value in input?.Value)
                        {
                            RadioButton radioButton = new RadioButton
                            {
                                Text = value,
                                Location = new System.Drawing.Point(radioButtonX, 0), // Panel内X轴从0开始
                                AutoSize = true,
                                Height = controlHeight,
                                Enabled = input.Enable,
                            };
                            radioButtonGroups[input.Label].Add(radioButton);
                            bool flag1 = !string.IsNullOrEmpty(input.DefaultValue) && value == input.DefaultValue;//有默认值且匹配上默认值
                            bool flag2 = string.IsNullOrEmpty(input.DefaultValue) && value.Equals(input?.Value?.FirstOrDefault());//没有默认值且这个选项是第一个
                            if (flag1 || flag2)
                            {
                                radioButton.Checked = true;
                            }
                            radioPanel.Controls.Add(radioButton);
                            // 累加Panel内控件位置，加间距
                            radioButtonX += radioButton.Width + horizontalSpacing;
                        }
                        if (defualtControlWidth == defaultWidth)
                        {
                            // 设置FlowLayoutPanel的实际宽度，刚好包裹所有单选框
                            radioPanel.Width = radioButtonX + horizontalSpacing;
                        }
                        inputForm.Controls.Add(radioPanel);
                        // 更新最大控件宽度，适配窗体
                        maxControlWidth = Math.Max(maxControlWidth, radioPanel.Width);
                        #endregion
                        break;

                    case FormControlType.CheckBox:
                        #region 优化：为每组复选框创建独立Panel容器，解决横向溢出
                        int checkButtonX = 0;
                        var defaultValues = !string.IsNullOrEmpty(input.DefaultValue) ? input.DefaultValue.Split(',').ToList() : new List<string>();
                        // 创建FlowLayoutPanel，承载当前组所有复选框
                        FlowLayoutPanel checkPanel = new FlowLayoutPanel
                        {
                            Location = new System.Drawing.Point(FormPadding + LabelAndValuePadding, currentY),
                            Height = controlHeight,
                            Width = defualtControlWidth,
                            WrapContents = true,
                            AutoSize = false,
                            BackColor = Color.Transparent
                        };
                        checkBoxGroups[input.Label] = new List<CheckBox>();
                        foreach (var value in input?.Value)
                        {
                            CheckBox checkBox = new CheckBox
                            {
                                Text = value,
                                Location = new System.Drawing.Point(checkButtonX, 0), // Panel内X轴从0开始
                                AutoSize = true,
                                Height = controlHeight,
                                Enabled = input.Enable
                            };
                            checkBoxGroups[input.Label].Add(checkBox);
                            if (defaultValues.Contains(value))
                            {
                                checkBox.Checked = true;
                            }
                            checkPanel.Controls.Add(checkBox);
                            // 累加Panel内控件位置，加间距
                            checkButtonX += checkBox.Width + horizontalSpacing;
                        }
                        if (defualtControlWidth == defaultWidth)
                        {
                            // 如果是默认设置，也需要设置FlowLayoutPanel的实际宽度，刚好包裹所有复选框
                            checkPanel.Width = checkButtonX + horizontalSpacing;
                        }
                        inputForm.Controls.Add(checkPanel);
                        // 更新最大控件宽度，适配窗体
                        maxControlWidth = Math.Max(maxControlWidth, checkPanel.Width);
                        #endregion
                        break;
                }
                // 保底最小值，防止控件垂直重叠
                currentY += Math.Max(input.VertiPadding, controlHeight + 5);
            }

            // 重新计算窗体宽度，确保所有控件都能完整显示
            var FormWidth = FormPadding * 3 + LabelAndValuePadding + maxControlWidth;
            inputForm.Width = FormWidth;

            // 设置所有控件同宽度
            SetControlWidthRecursive(inputForm, maxControlWidth- horizontalSpacing);

            // 创建一个任务以便返回选定的值
            var tcs = new Dictionary<string, string>();

            // 创建确认按钮
            Button btnOK = new Button
            {
                Text = "确定",
                Height = defualtHeight,
                Width = 80,
                BackColor = Color.White,
                Location = new System.Drawing.Point(FormPadding + LabelAndValuePadding, currentY)
            };
            btnOK.Click += (s, args) =>
            {
                tcs.Clear();
                // 获取输入框的值
                foreach (var textBox in textBoxes)
                {
                    tcs[textBox.Key] = textBox.Value.Text;
                }                
                
                // 获取数字框的值
                foreach (var number in NumberBoxes)
                {
                    tcs[number.Key] = number.Value.Text;
                }

                // 获取下拉框的值
                foreach (var comboBox in comboBoxes)
                {
                    tcs[comboBox.Key] = comboBox.Value.Text?.ToString() ?? string.Empty;
                }

                // 获取复选框的值
                foreach (var group in checkBoxGroups)
                {
                    List<string> selectedCheckBoxValues = group.Value.Where(cb => cb.Checked).Select(cb => cb.Text).ToList();
                    tcs[group.Key] = string.Join(",", selectedCheckBoxValues);
                }

                // 获取单选框的值【完全正常：组内单选、组间独立】
                foreach (var group in radioButtonGroups)
                {
                    string selectedRadioButtonValue = group.Value.FirstOrDefault(rb => rb.Checked)?.Text ?? string.Empty;
                    tcs[group.Key] = selectedRadioButtonValue;
                }
                //点击确定后，回调一下决定是否关闭，true则关闭（常用于参数校验）
                if (inputDto.funsBeforeClose != null && !inputDto.funsBeforeClose(tcs))
                {
                    return;
                }
                inputForm.Close();
            };

            // 创建取消按钮
            Button btnCancel = new Button
            {
                Text = "取消",
                Height = defualtHeight,
                Width = 80,
                BackColor = Color.White,
                Location = new System.Drawing.Point(btnOK.Right + 80, currentY)
            };

            btnCancel.Click += (s, args) =>
            {
                tcs.Clear();
                inputForm.Close();
            };

            // 将按钮添加到窗体
            inputForm.Controls.Add(btnOK);
            inputForm.Controls.Add(btnCancel);

            // 核心修复：设置客户区高度，按钮完整显示，无遮挡
            inputForm.ClientSize = new Size(inputForm.ClientSize.Width, btnOK.Bottom + FormPadding);

            // 用户自定义大小
            if (inputDto.Size.Width > 0 && inputDto.Size.Height > 0)
            {
                inputForm.Width = inputDto.Size.Width;
                inputForm.Height = inputDto.Size.Height;
            }

            //调整按钮位置
            var btnOk_X = (inputForm.ClientSize.Width - 80 * 3) / 2;
            var btnCancel_X = btnOk_X + 80*2;
            btnOK.Location = new Point(btnOk_X, currentY);
            btnCancel.Location = new Point(btnCancel_X, currentY );

            if (inputDto.funsForm != null)
            {
                inputDto.funsForm(inputForm);
            }

            // 显示窗体并等待用户操作
            inputForm.ShowDialog();

            // 返回用户输入的结果
            return tcs;
        }

        #region 自定义快速窗体（非扩展方法）
        private static string SetCustomizeByOneInput(Form form, FormControlType enumType,string label,string defaultValue,List<string> values = null)
        {
            var dict = form.SetCustomizeForms(new CustomizeFormInput
            {
                FormTitle = "请输入",
                inputs = new List<CustomizeValueInput>
                {
                    new CustomizeValueInput
                    {
                        Label = label,
                        DefaultValue = defaultValue,
                        Value = values?.DefaultIfEmpty()?.ToList(),
                        FormControlType = enumType
                    }
                }
            });
            return dict.FirstOrDefault().Value;
            //if (dict.Count != 0)
            //{
            //    return dict.FirstOrDefault().Value;
            //}
        }

        /// <summary>
        /// 自定义窗体单输入框-文本框
        /// </summary>
        public static string SetCustomizeTextBox(Form form,string label,string defaultValue=null)
        {
            return SetCustomizeByOneInput(form, FormControlType.InputBox, label, defaultValue);
        }

        /// <summary>
        /// 自定义窗体单输入框-数字框
        /// </summary>
        public static int SetCustomizeNumberBox(Form form,string label, List<string> values = null, string defaultValue = null)
        {
            var value = SetCustomizeByOneInput(form, FormControlType.NumberBox, label, defaultValue, values: values);
            return int.TryParse(value,out var intvalue) ? intvalue : default(int);
        }

        /// <summary>
        /// 自定义窗体单输入框-下拉框
        /// </summary>
        public static string SetCustomizeDropDownList(Form form,string label, List<string> values , string defaultValue = null)
        {
            return SetCustomizeByOneInput(form, FormControlType.DropDown, label, defaultValue, values: values);
        }

        /// <summary>
        /// 自定义窗体单输入框-下拉文本框
        /// </summary>
        public static string SetCustomizeDropText(Form form, string label, List<string> values, string defaultValue = null)
        {
            return SetCustomizeByOneInput(form, FormControlType.DropText, label, defaultValue, values: values);
        }

        /// <summary>
        /// 自定义窗体单输入框-单选框
        /// </summary>
        public static string SetCustomizeRadioList(Form form, string label, List<string> values, string defaultValue = null)
        {
            return SetCustomizeByOneInput(form, FormControlType.RadioButton, label, defaultValue, values: values);
        }

        /// <summary>
        /// 自定义窗体单输入框-多选框
        /// </summary>
        public static string SetCustomizeCheckList(Form form, string label, List<string> values, string defaultValue = null)
        {
            return SetCustomizeByOneInput(form, FormControlType.CheckBox, label, defaultValue, values: values);
        }


        #endregion

        #region 私有方法
        /// <summary>
        /// 递归设置指定类型控件宽度，跳过AutoSize控件、Panel容器、按钮
        /// </summary>
        private static void SetControlWidthRecursive(Control container, int targetWidth)
        {
            foreach (Control c in container.Controls)
            {
                if (c is TextBox || c is NumericUpDown || c is ComboBox)
                {
                    //这类控件AutoSize默认false，可以修改Width
                    c.Width = targetWidth;
                }
                //继续递归进入Panel等容器
                if (c.HasChildren)
                {
                    SetControlWidthRecursive(c, targetWidth);
                }
            }
        }

        /// <summary>
        /// 获取label字符串的宽度
        /// </summary>
        /// <param name="maxLabel"></param>
        /// <returns></returns>
        private static int GetLabelWith(string? maxLabel)
        {
            Label lbl = new Label();
            lbl.Text = maxLabel;
            //lbl.Font = new System.Drawing.Font("宋体",15) ;//如果有字体格式还要设置好，可以用默认的
            Graphics g = Graphics.FromHwnd(lbl.Handle);
            SizeF size = g.MeasureString(lbl.Text, lbl.Font);//获取大小
            g.Dispose();
            return Convert.ToInt32(size.Width);
        }
        #endregion

        #endregion
    }
}
