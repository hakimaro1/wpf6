using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfHello  // замените на ваше пространство имён, если отличается
{
    public static class CustomCommands
    {
        public static RoutedUICommand Launch { get; }

        static CustomCommands()
        {
            InputGestureCollection myInputGestures = new InputGestureCollection();
            myInputGestures.Add(new KeyGesture(Key.L, ModifierKeys.Control));

            Launch = new RoutedUICommand(
                "Запуск",           // текст команды (отображается в меню)
                "Launch",        // имя команды
                typeof(CustomCommands),
                myInputGestures   // горячие клавиши (Ctrl+L)
            );
        }
    }
}

