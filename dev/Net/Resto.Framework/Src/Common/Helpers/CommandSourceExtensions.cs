using System.Windows;
using System.Windows.Input;

namespace Resto.Framework.Src.Common.Helpers
{
    public static class CommandSourceExtensions
    {
        public static bool CanExecuteCommand(this ICommandSource source)
        {
            if (source.Command == null)
                return true;
            var routedCommand = source.Command as RoutedCommand;

            return routedCommand == null
                ? source.Command.CanExecute(source.CommandParameter)
                : routedCommand.CanExecute(source.CommandParameter, source.CommandTarget ?? source as IInputElement);
        }

        public static void ExecuteCommand(this ICommandSource source)
        {
            if (source.Command == null)
                return;
            var routedCommand = source.Command as RoutedCommand;

            if (routedCommand == null)
                source.Command.Execute(source.CommandParameter);
            else
                routedCommand.Execute(source.CommandParameter, source.CommandTarget ?? source as IInputElement);
        }
    }
}
