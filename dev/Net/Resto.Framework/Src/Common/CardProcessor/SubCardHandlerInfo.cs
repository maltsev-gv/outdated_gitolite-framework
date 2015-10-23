using System.Collections.Generic;

namespace Resto.Framework.Common.CardProcessor
{
    public class SubCardHandlerInfo
    {
        public string CardType { get; private set; }
        public bool Mandatory { get; private set; }
        public int CountOfParsers { get; private set; }
        /// <summary>
        /// Количество парсеров из зарегистрированных для данного типа карты, которые не смогли распознать текущую карту
        /// </summary>
        public int CountOfFailedParsers { get; set; }

        private SubCardHandlerInfo(string cardType, bool mandatory, int countOfParsers)
        {
            CardType = cardType;
            Mandatory = mandatory;
            CountOfParsers = countOfParsers;
        }

        public class List : List<SubCardHandlerInfo>
        {
            public void Add(string cardType)
            {
                Add(new SubCardHandlerInfo(cardType, true, 1));
            }

            public void Add(string cardType, bool mandatory)
            {
                Add(new SubCardHandlerInfo(cardType, mandatory, 1));
            }

            public void Add(string cardType, bool mandatory, int countOfParsers)
            {
                Add(new SubCardHandlerInfo(cardType, mandatory, countOfParsers));
            }
        }
    }
}
