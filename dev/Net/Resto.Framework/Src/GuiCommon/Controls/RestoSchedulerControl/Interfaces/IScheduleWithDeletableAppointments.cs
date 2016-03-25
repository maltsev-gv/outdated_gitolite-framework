namespace Resto.Framework.GuiCommon.Controls.RestoSchedulerControl.Interfaces
{
    /// <summary>
    /// Интерфейс расписаний поддерживающих пакетное удаление назначений
    /// </summary>
    public interface IScheduleWithDeletableAppointments
    {
        void DeleteSelectedAppointments();
    }
}
