using System.Windows.Forms;
using DevExpress.Services;
using Resto.Framework.GuiCommon.Controls.RestoSchedulerControl.Interfaces;

namespace Resto.Framework.GuiCommon.Controls.RestoSchedulerControl.Services
{
    /// <summary>
    /// Класс сервиса обработчика нажатия клавиш на форме расписания.
    /// Необходимое зло так как SchedulerControl v.14 не имеет возможности получить вначале список удаляемых назначений, 
    /// и принять решение по удалению. Все обработчики удаления работают последовательно
    /// </summary>
    public class ScheduleKeyboardHandlerService : KeyboardHandlerServiceWrapper
    {
        /// <summary>
        /// Контрол расписания чьи события обрабатываются данным сервисом
        /// </summary>
        private readonly IScheduleWithDeletableAppointments owner;

        public ScheduleKeyboardHandlerService(IScheduleWithDeletableAppointments owner, IKeyboardHandlerService service)
            : base(service)
        {
            this.owner = owner;
        }

        public override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                owner.DeleteSelectedAppointments();
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }
    }
}
