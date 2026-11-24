using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinformLib
{
    public static class ButtonExtentions
    {

        /// <summary>
        /// 按钮点击自动置灰：完成任务后恢复可用（传入委托）
        /// </summary>
        public static void ClickAutoEnable(this Button btn,Action funcs)
        {
            var syncCtx = SynchronizationContext.Current;
            btn.Enabled = false;
            Task.Run(() =>
            {
                try
                {
                    funcs();
                }
                catch (Exception ex)
                {
                    syncCtx.Post(_ => { MessageBox.Show(ex.Message); throw ex; }, null);
                }
                finally
                {
                    syncCtx.Post(_ =>
                    {
                        if (!btn.IsDisposed) btn.Enabled = true;
                    }, null);
                }
            });
        }
    }
}
