using System.Text;
using System.Windows;
using System.Windows.Input;

namespace TrayScanStandard.View
{
    /// <summary>
    /// RFID 输入窗口。
    /// 界面上只显示掩码字符，真实 RFID 内容保存在 <see cref="_rfidBuffer"/> 中。
    /// </summary>
    public partial class RFIDInput : Window
    {
        /// <summary>
        /// 保存真实输入内容的缓冲区。
        /// TextBox 上显示的始终是与其长度一致的 '*'。
        /// </summary>
        private readonly StringBuilder _rfidBuffer = new();

        public RFIDInput()
        {
            InitializeComponent();

            // 拦截 Ctrl+V / 菜单粘贴命令。
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, Dani_Paste));
            // 拦截 DataObject 粘贴路径，避免明文直接进入 TextBox。
            DataObject.AddPastingHandler(Dani, Dani_OnPasting);
        }

        /// <summary>
        /// 确认后输出的 RFID 原始值。
        /// </summary>
        public string RFID { get; internal set; }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Dani.Focus();
        }

        /// <summary>
        /// 拦截普通文本输入，将真实字符写入缓冲区，并刷新界面上的掩码显示。
        /// </summary>
        private void Dani_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Text))
            {
                return;
            }

            _rfidBuffer.Append(e.Text);
            RefreshMaskedDisplay();
            e.Handled = true;
        }

        /// <summary>
        /// 处理回车确认、退格删除和空格输入。
        /// </summary>
        private void Dani_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    DialogResult = true;
                    RFID = _rfidBuffer.ToString().Trim();
                    Close();
                    e.Handled = true;
                    break;
                case Key.Back:
                    if (_rfidBuffer.Length > 0)
                    {
                        _rfidBuffer.Remove(_rfidBuffer.Length - 1, 1);
                        RefreshMaskedDisplay();
                    }
                    e.Handled = true;
                    break;
                case Key.Space:
                    _rfidBuffer.Append(' ');
                    RefreshMaskedDisplay();
                    e.Handled = true;
                    break;
            }
        }

        /// <summary>
        /// 处理标准粘贴命令。
        /// </summary>
        private void Dani_Paste(object sender, ExecutedRoutedEventArgs e)
        {
            PasteClipboardText();
            e.Handled = true;
        }

        /// <summary>
        /// 处理 DataObject 粘贴路径，例如右键菜单粘贴。
        /// </summary>
        private void Dani_OnPasting(object sender, DataObjectPastingEventArgs e)
        {
            PasteClipboardText();
            e.CancelCommand();
        }

        /// <summary>
        /// 将剪贴板中的真实文本写入缓冲区，并刷新掩码显示。
        /// </summary>
        private void PasteClipboardText()
        {
            if (!Clipboard.ContainsText())
            {
                return;
            }

            var pastedText = Clipboard.GetText();
            if (string.IsNullOrEmpty(pastedText))
            {
                return;
            }

            _rfidBuffer.Append(pastedText);
            RefreshMaskedDisplay();
        }

        /// <summary>
        /// 按缓冲区长度重绘掩码文本，并把光标移动到末尾。
        /// </summary>
        private void RefreshMaskedDisplay()
        {
            Dani.Text = new string('*', _rfidBuffer.Length);
            Dani.CaretIndex = Dani.Text.Length;
        }

        /// <summary>
        /// 放弃输入。
        /// </summary>
        private void giveup_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(Loc.Get("ReallyGiveUp"), Loc.Get("GiveUpConfirmation"), MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
            {
                Dani.Focus();
                return;
            }

            DialogResult = false;
            Close();
        }
    }
}
