namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// »нтерфейс, описывающий обработку книги Microsoft Excel.
    /// </summary>
    public interface IWorkbookPostProcessor
    {
        /// <summary>
        /// ќбрабатывает данную книгу в данном загруженном экземпл€ре приложени€ Excel.
        /// </summary>
        /// <param name="appObj">«агруженный экземпл€р приложени€ Excel.</param>
        /// <param name="workbook"> нига Excel, котора€ должна быть обработана.</param>
        void ProcessSheet(object appObj, object workbook); 
    }
}
