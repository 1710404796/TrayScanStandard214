
using System;
using System.Windows;
using System.Windows.Controls;
using TrayScanStandard.Attritubes;

namespace TrayScanStandard.View.User
{
    /// <summary>
    /// AddUser.xaml 的交互逻辑
    /// </summary>
    //[PowerView(PowerEnum.用户管理界面)]
    public partial class AddUser : Window
    {
        public IEnumerable<string> RoleList { get; set; }
        public IEnumerable<RoleEnum> RoleEnumList { get; set; }
        public AddUser()
        {
            DataContext = this;
            RoleEnumList = Enum.GetValues<RoleEnum>().SkipLast(1);
            RoleList = RoleEnumList.Select(Utils.Utils.GetRoleName);
            InitializeComponent();
        }

        public string UserName;
        public string PassWord;
        public string PerName;

        public RoleEnum RoleEnum { get; internal set; }
        public string RFID { get; internal set; }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ComboBox comboBox;
            UserName = UName.Text;
            RFID = mm.Password.ToString();
            RoleEnum = RoleEnumList.ElementAt(MType.SelectedIndex);
            if (UserName == null || UserName == "")
            {
                MessageBox.Show(Loc.Get("UsernameCannotBeEmptyPrompt"));
            }
            else if (string.IsNullOrWhiteSpace(mm.Password))
            {
                MessageBox.Show(Loc.Get("RfCannotBeEmptyPrompt"));
            }
            else
            {
                DialogResult = true;
                Close();
            }
        }
    }
}
