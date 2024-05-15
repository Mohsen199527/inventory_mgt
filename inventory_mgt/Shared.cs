using DevExpress.Pdf.Native.BouncyCastle.Asn1.X509.Qualified;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using inventory.core.Models;
using System.Reflection;

namespace inventory_mgt
{
    public static class Shared
    {
        public static XtraForm? Window { get; set; }
        public static NavigationFrame? NavigationFrame { get; set; }

        public static List<NavigationPage> NavigationPages { get; set; } = new List<NavigationPage>();

        public static Dictionary<XtraUserControl, bool> _navigationPages { get; set; } = new Dictionary<XtraUserControl, bool>();
        public static Guid SelectedRowID { get; set; }

        public static User User { get; set; } = new User();

        public static void NavigateTo(XtraUserControl xtraUserControl)
        {
            if (_navigationPages.ContainsKey(xtraUserControl))
            {
              var _p =  _navigationPages.SingleOrDefault(n => n.Key == xtraUserControl);
             if (_p.Value)
                {
                }
            }
        }

        public static void CloseDialog(XtraUserControl xtraUserControl)
        {
            if (xtraUserControl.Parent != null)
            {
                ((DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog)xtraUserControl.Parent!).Close();
            }
        }
        public static void ShowDialog<T>() where T : XtraUserControl , new()
        {
            new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(Shared.Window, new T()).ShowDialog();
        }

        public static void ShowDialog<T>(params object[] parameters) where T : XtraUserControl, new()
        {
            try
            {
                Type[] paramTypes = parameters.Select(p => p.GetType()).ToArray();
                ConstructorInfo constructor = typeof(T).GetConstructor(paramTypes)!;
                T t = (T)constructor.Invoke(parameters);
                new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(Shared.Window, t).ShowDialog();
            }
            catch (Exception ex)
            {   
                Console.Write(ex.ToString());
            }

        }

        public static void ShowMessage(string message , string Caption = "") 
        {
            new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(Shared.Window, message, MessageBoxButtons.OK).ShowDialog();
        }

        public static void IsLogin()
        {
            if (Shared.User.id == Guid.Empty) { throw new Exception("يجب تسجيل الدخول"); }
        }

        public enum Life
        {
            ShortLife = 1,
            LongLife = 2,
        }
    }
}
