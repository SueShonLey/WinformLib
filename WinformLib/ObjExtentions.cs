using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace WinformLib
{
    public static class ObjExtentions
    {
        /// <summary>
        /// 对象转换为控件(一般用于object sender)
        /// </summary>
        public static T? ToControl<T>(this object obj) where T : Control,new()
        {
            return (obj as T);
        }

        /// <summary>
        /// 给任意WinForm控件开启双缓冲（反射获取原生隐藏属性，无兼容性问题）
        /// </summary>
        /// <typeparam name="T">控件类型（TableLayoutPanel/Panel/DataGridView等）</typeparam>
        /// <param name="control">目标控件</param>
        /// <param name="enable">是否开启双缓冲</param>
        public static void SetDoubleBuffered<T>(this T control, bool enable) where T : Control
        {
            if (control == null) return;
            var prop = control.GetType().GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
            );
            prop?.SetValue(control, enable, null);
        }

        /// <summary>
        /// 获取指定类型的子控件(适用对象：Panel类、GroupBox类等)
        /// </summary>
        public static List<T> GetChildrenControls<T>(this Control parent) where T : Control
        {
            return parent.Controls.OfType<T>().ToList();
        }


        #region 控件过滤
        private static Func<string, bool> TextBoxFuns = (x) => !string.IsNullOrEmpty(x);
        private static Func<int, bool> NumberFuns = (x) => x>0;
        /// <summary>
        /// 根据内容条件过滤集合
        /// </summary>
        /// <param name="list">源集合</param>
        /// <param name="control">文本框控件</param>
        /// <param name="exp">过滤Where条件</param>
        /// <param name="textBoxFuns">Where生效的前提，默认值：文本框控件的文本不为空</param>
        /// <returns>过滤后的集合</returns>
        public static List<T> WhereIfControls<T>(this IEnumerable<T> list,TextBox control,Func<T,bool>exp,Func<string,bool> textBoxFuns = null)
        {
            //不传funs就使用默认的TextBoxFuns
            textBoxFuns ??= TextBoxFuns;
            var text = control.Text;
            if (!textBoxFuns(text))
            {
                return list.ToList();
            }
            return list.Where(exp).ToList();
        }

        /// <summary>
        /// 根据内容条件过滤集合
        /// </summary>
        /// <param name="list">源集合</param>
        /// <param name="control">下拉框控件</param>
        /// <param name="exp">过滤Where条件</param>
        /// <param name="numberFuns">Where生效的前提，默认值：下拉框控件的索引>0</param>
        /// <returns>过滤后的集合</returns>
        public static List<T> WhereIfControls<T>(this IEnumerable<T> list,ComboBox control,Func<T,bool>exp,Func<int,bool> numberFuns = null)
        {
            //不传funs就使用默认的NumberFuns
            numberFuns ??= NumberFuns;
            var index = control.SelectedIndex;
            if (!numberFuns(index))
            {
                return list.ToList();
            }
            return list.Where(exp).ToList();
        }

        /// <summary>
        /// 根据内容条件过滤集合
        /// </summary>
        /// <param name="list">源集合</param>
        /// <param name="control">数字框控件</param>
        /// <param name="exp">过滤Where条件</param>
        /// <param name="numberFuns">Where生效的前提，默认值：数字框控件的值>0</param>
        /// <returns>过滤后的集合</returns>
        public static List<T> WhereIfControls<T>(this IEnumerable<T> list,NumericUpDown control,Func<T,bool>exp,Func<int,bool> numberFuns = null)
        {
            //不传funs就使用默认的NumberFuns
            numberFuns ??= NumberFuns;
            var index = int.TryParse(control.Text,out var intText) ? intText : -1;
            if (!numberFuns(index))
            {
                return list.ToList();
            }
            return list.Where(exp).ToList();
        }
        #endregion
    }
}
