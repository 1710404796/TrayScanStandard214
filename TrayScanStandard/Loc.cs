using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;
using System.Windows.Markup;

namespace TrayScanStandard;

/// <summary>
/// 运行时本地化入口。
/// 统一负责：
/// 1. 从 Resources 中按当前 Culture 取文本
/// 2. 提供格式化文本
/// 3. 在语言切换后通知所有基于 LocExtension 的绑定刷新
/// </summary>
public static class Loc
{
    private static readonly ResourceManager ResourceManager = Properties.Resources.ResourceManager;
    private static readonly LocNotifier Notifier = new();

    /// <summary>
    /// 根据资源键获取当前语言对应的文本。
    /// 如果资源不存在，则退回资源键本身，方便快速定位漏配项。
    /// </summary>
    public static string Get(string key)
    {
        var value = ResourceManager.GetString(key, Properties.Resources.Culture);
        return string.IsNullOrWhiteSpace(value) ? key : value;
    }

    /// <summary>
    /// 获取带格式化参数的文本。
    /// 主要用于代码里构造提示语或日志模板文本。
    /// </summary>
    public static string Format(string key, params object[] args)
    {
        return string.Format(CultureInfo.CurrentCulture, Get(key), args);
    }

    /// <summary>
    /// 供 XAML 绑定使用的通知源。
    /// LocExtension 实际是绑定到这个对象的索引器上。
    /// </summary>
    public static object Source => Notifier;

    /// <summary>
    /// 语言切换后触发全量刷新。
    /// 所有通过 <see cref="LocExtension"/> 建立的绑定都会重新取值。
    /// </summary>
    public static void Refresh()
    {
        Notifier.RaiseAllChanged();
    }

    /// <summary>
    /// 用于承载索引器绑定的轻量通知对象。
    /// 通过触发 Item[] 变更，通知所有资源键重新读取当前语言文本。
    /// </summary>
    private sealed class LocNotifier : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public string this[string key] => Get(key);

        /// <summary>
        /// 通知所有索引器绑定重新求值。
        /// </summary>
        public void RaiseAllChanged()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }
    }
}

/// <summary>
/// XAML 本地化标记扩展。
/// 用法：Text="{i18n:Loc Key=SomeResourceKey}"
/// 内部不是一次性返回字符串，而是返回一个可刷新的 Binding，
/// 因此语言切换后可通过 <see cref="Loc.Refresh"/> 立即更新界面文本。
/// </summary>
[MarkupExtensionReturnType(typeof(object))]
public class LocExtension : MarkupExtension
{
    /// <summary>
    /// 资源键名称。
    /// </summary>
    public string Key { get; set; } = string.Empty;

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var binding = new Binding($"[{Key}]")
        {
            Source = Loc.Source,
            Mode = BindingMode.OneWay
        };

        return binding.ProvideValue(serviceProvider);
    }
}
