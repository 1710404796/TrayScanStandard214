using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Channels;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using TrayScanStandard.Attritubes;


namespace TrayScanStandard.Utils
{
    public static class Utils
    {

        public static string GetRoleName(RoleEnum role)
        {
            return role switch
            {
                RoleEnum.操作员 => Properties.Resources.OPNOperator,
                RoleEnum.技师 => Properties.Resources.OPNTechnician,
                RoleEnum.me技术员 => Properties.Resources.PEEngineer,
                RoleEnum.ME工程师 => Properties.Resources.MEEngineer,
                RoleEnum.系统管理员 => Properties.Resources.Administrator,
                RoleEnum.SuperAdmin => "SuperAdmin",
                _ => role.ToString()
            };
        }

        /// <summary>
        /// 获取权限名称
        /// </summary>
        /// <param name="power"></param>
        /// <returns></returns>
        public static string GetPowerName(PowerEnum power)
        {
            return power switch
            {
                PowerEnum.电芯条码显示 => Loc.Get("NavigationBarcodeDisplay"),
                PowerEnum.相机管理界面 => Loc.Get("NavigationCameraManagement"),
                PowerEnum.光源控制界面 => Loc.Get("NavigationLightManagement"),
                PowerEnum.扫码日志 => Loc.Get("NavigationScanLog"),
                PowerEnum.电芯种类管理 => Properties.Resources.ManagementOfBatteryCellTypes,
                PowerEnum.程序参数设定 => Properties.Resources.ParameterSettings,
                PowerEnum.用户管理界面 => Properties.Resources.AccessControl,
                PowerEnum.关闭软件 => Loc.Get("CloseSoftware"),
                PowerEnum.权限设置 => Properties.Resources.PermissionsSetting,
                _ => power.ToString()
            };
        }

    }

}
