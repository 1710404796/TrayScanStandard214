using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TrayScanStandard.Attritubes;
using XCZZJC2024.Utils;

namespace TrayScanStandard.View.User
{
    /// <summary>
    /// 权限配置窗口。
    /// 以“权限项 x 角色”的矩阵方式展示当前权限表，并允许直接勾选修改。
    /// </summary>
    [PowerView(PowerEnum.权限设置)]
    public partial class PowerSettingWindows : Window
    {
        /// <summary>
        /// 保存界面中每一行权限对应的复选框列表。
        /// 保存时会根据这个映射回写到 MainStorage.Saves.PowerTable。
        /// </summary>
        private readonly Dictionary<PowerEnum, List<CheckBox>> _checkBoxesMap = [];

        /// <summary>
        /// 当前参与权限配置的角色列表。
        /// 这里显式排除末尾的 SuperAdmin。
        /// </summary>
        private readonly RoleEnum[] _roles = Enum.GetValues<RoleEnum>().SkipLast(1).ToArray();

        public PowerSettingWindows()
        {
            InitializeComponent();
            // 支持按 Esc 直接关闭窗口。
            PreviewKeyDown += PowerSettingWindows_OnPreviewKeyDown;
        }

        private void PowerSettingWindows_OnLoaded(object sender, RoutedEventArgs e)
        {
            // 首次加载时按当前保存的权限表生成矩阵。
            BuildPermissionMatrix();
        }

        /// <summary>
        /// 根据当前权限表动态生成“权限项 x 角色”的配置矩阵。
        /// 第一行是角色表头，第一列是权限名称，其余单元格为勾选框。
        /// </summary>
        private void BuildPermissionMatrix()
        {
            // 语言切换或窗口再次打开时可能重复进入这里，先把旧矩阵彻底清空，
            // 再按当前权限表重新生成，避免重复控件和旧状态残留。
            PowerGrid.RowDefinitions.Clear();
            PowerGrid.ColumnDefinitions.Clear();
            PowerGrid.Children.Clear();
            _checkBoxesMap.Clear();

            // 第一列固定展示权限名称，宽一些以兼容中英文权限文本。
            PowerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
            // 后续每一列对应一个角色，宽度保持一致，形成标准权限矩阵。
            foreach (var r in _roles)
            {
                PowerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            }

            // 第 0 行作为表头行。
            PowerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            // 左上角表头留空，保持行列结构对齐。
            AddTextCell(0, 0, string.Empty, true);
            for (var i = 0; i < _roles.Length; i++)
            {
                // 从第 1 列开始依次放置角色名。
                AddTextCell(0, i + 1, Utils.Utils.GetRoleName(_roles[i]), true);
            }

            // 只展示未标记为 NotShow 的权限项，隐藏项仍保留在底层权限表中。
            var visiblePowers = MainStorage.Saves.PowerTable
                .Where(pow => typeof(PowerEnum).GetMember(pow.Key.ToString())[0].GetCustomAttribute<NotShowAttribute>() == null)
                .ToArray();

            for (var row = 0; row < visiblePowers.Length; row++)
            {
                var pow = visiblePowers[row];
                // 因为第 0 行已经被表头占用，所以真实数据行从第 1 行开始。
                var gridRow = row + 1;
                PowerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // 为当前权限项准备一组复选框缓存，保存时按相同顺序回写。
                _checkBoxesMap[pow.Key] = [];

                // 第 0 列放权限名称。
                AddTextCell(gridRow, 0, Utils.Utils.GetPowerName(pow.Key), false);

                for (var roleIndex = 0; roleIndex < _roles.Length; roleIndex++)
                {
                    var border = CreateCellBorder();
                    // 额外包一层 Grid，是为了让 MatrixCheckBoxStyle 的勾选框始终处于单元格中央。
                    var cell = new Grid();
                    var checkBox = new CheckBox
                    {
                        // 从当前权限表读取初始勾选状态，确保界面与保存值一致。
                        IsChecked = pow.Value[_roles[roleIndex]],
                        Style = (Style)FindResource("MatrixCheckBoxStyle")
                    };

                    // 记录到缓存中，后续保存时不需要再从视觉树反查控件。
                    _checkBoxesMap[pow.Key].Add(checkBox);
                    cell.Children.Add(checkBox);
                    border.Child = cell;
                    Grid.SetRow(border, gridRow);
                    Grid.SetColumn(border, roleIndex + 1);
                    PowerGrid.Children.Add(border);
                }
            }
        }

        /// <summary>
        /// 向权限矩阵中添加一个文本单元格。
        /// 用于表头和左侧权限名称列。
        /// </summary>
        private void AddTextCell(int row, int column, string text, bool isHeader)
        {
            var border = CreateCellBorder();
            // 表头和内容单元格使用不同底色，增强矩阵的可读性。
            border.Background = isHeader
                ? (System.Windows.Media.Brush)FindResource("SystemControlBackgroundChromeMediumBrush")
                : (System.Windows.Media.Brush)FindResource("SystemControlBackgroundAltHighBrush");

            var textBlock = new TextBlock
            {
                Text = text,
                // 统一单元格内边距，避免表头和内容列视觉密度不一致。
                Margin = new Thickness(12, 10, 12, 10),
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = FontWeights.SemiBold
            };

            if (isHeader)
            {
                // 表头文本居中，强调“列标题”语义。
                textBlock.HorizontalAlignment = HorizontalAlignment.Center;
                textBlock.TextAlignment = TextAlignment.Center;
            }

            // 最终按指定行列把单元格放入矩阵。
            border.Child = textBlock;
            Grid.SetRow(border, row);
            Grid.SetColumn(border, column);
            PowerGrid.Children.Add(border);
        }

        /// <summary>
        /// 创建矩阵通用单元格边框。
        /// 单独抽出来，方便统一表格视觉。
        /// </summary>
        private static Border CreateCellBorder()
        {
            return new Border
            {
                BorderBrush = System.Windows.Media.Brushes.LightGray,
                BorderThickness = new Thickness(0.5),
                Padding = new Thickness(6),
                MinHeight = 44
            };
        }

        /// <summary>
        /// 将界面上的勾选结果回写到权限表并关闭窗口。
        /// </summary>
        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            foreach (var keyValuePair in _checkBoxesMap)
            {
                for (var i = 0; i < keyValuePair.Value.Count; i++)
                {
                    MainStorage.Saves.PowerTable[keyValuePair.Key][_roles[i]] = keyValuePair.Value[i].IsChecked ?? false;
                }
            }

            Close();
        }

        /// <summary>
        /// 取消并关闭窗口，不保存修改。
        /// </summary>
        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// 支持按 Esc 快速关闭窗口。
        /// </summary>
        private void PowerSettingWindows_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Close();
            }
        }
    }
}
