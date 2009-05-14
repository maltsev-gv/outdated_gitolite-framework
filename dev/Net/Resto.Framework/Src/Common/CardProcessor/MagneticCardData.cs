using System;

namespace Resto.Framework.Common.CardProcessor
{
    public class MagnetTrackData : IMagnetTrackData
    {
        public MagnetTrackData()
        {
        }

        public MagnetTrackData(String track1, String track2, String track3)
        {
            Track1 = track1;
            Track2 = track2;
            Track3 = track3;
        }

        #region IMagnetTrackData Members

        public string Track1 { get; set; }

        public string Track2 { get; set; }

        public string Track3 { get; set; }

        #endregion

        public override string ToString()
        {
            return string.Format("1:{0}, 2:{1}, 3:{2}", Track1, Track2, Track3);
        }
    }
}