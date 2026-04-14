private async void HighlightControl(Control control)
{
    if (control == null || control.IsDisposed)
        return;

    // 查找对应的同步控件（新添加的8个文本框）
    Control syncControl = null;
    if (control == textBoxLT) syncControl = textBoxLT2;
    else if (control == textBoxLA) syncControl = textBoxLA2;
    else if (control == textBoxBUS) syncControl = textBoxBUS2;
    else if (control == textBoxSR) syncControl = textBoxSR2;
    else if (control == textBoxDR) syncControl = textBoxDR2;
    else if (control == textBoxTEMP) syncControl = textBoxTEMP2;
    else if (control == textBoxPC) syncControl = textBoxPC2;
    else if (control == textBoxIR) syncControl = textBoxIR2;
    else if (control == textBoxMAR) syncControl = textBoxMAR2;
    else if (control == textBoxMDR) syncControl = textBoxMDR2;

    // 创建需要高亮的控件列表（包含原始控件和同步控件）
    List<Control> controlsToHighlight = new List<Control> { control };
    if (syncControl != null) controlsToHighlight.Add(syncControl);

    // 为每个控件创建独立的高亮任务
    foreach (var ctrl in controlsToHighlight)
    {
        if (ctrl == null || ctrl.IsDisposed)
            continue;

        // 取消该控件之前的未完成高亮任务
        if (highlightTokens.TryGetValue(ctrl, out var existingCts))
        {
            existingCts.Cancel();
            highlightTokens.Remove(ctrl);
        }

        var cts = new CancellationTokenSource();
        highlightTokens[ctrl] = cts;

        Color originalColor = ctrl.BackColor;

        try
        {
            // 确保在UI线程更新
            if (ctrl.InvokeRequired)
            {
                ctrl.Invoke((Action)(() => ctrl.BackColor = Color.SkyBlue));
            }
            else
            {
                ctrl.BackColor = Color.SkyBlue;
            }

            // 异步等待时允许取消
            await Task.Delay(100, cts.Token).ConfigureAwait(true);

            if (cts.IsCancellationRequested || ctrl.IsDisposed)
                return;

            // 恢复颜色（确保在UI线程）
            if (ctrl.InvokeRequired)
            {
                ctrl.Invoke((Action)(() => ctrl.BackColor = originalColor));
            }
            else
            {
                ctrl.BackColor = originalColor;
            }
        }
        catch (TaskCanceledException)
        {
            // 任务被取消是正常情况
        }
        catch (Exception ex) when (ex is ObjectDisposedException || ex is InvalidOperationException)
        {
            // 安全忽略控件已释放的异常
        }
        finally
        {
            // 清理资源
            if (highlightTokens.ContainsKey(ctrl))
                highlightTokens.Remove(ctrl);
            cts.Dispose();
        }
    }
}