using MsBox.Avalonia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mozaika.Service
{
    public static class ErrorMessageService
    {
        public static void ShowMessage(string caption, string message)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(caption, message, MsBox.Avalonia.Enums.ButtonEnum.Ok);
            box.ShowAsync();
        }
        public static void ShowError(string message)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Внимание", message, MsBox.Avalonia.Enums.ButtonEnum.Ok);
            box.ShowAsync();
        }
    }
}
