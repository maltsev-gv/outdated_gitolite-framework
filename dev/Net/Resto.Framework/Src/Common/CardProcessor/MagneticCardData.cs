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
        private string track1;
        public string Track1 { get { return track1; } set { track1 = value; } }

        private string track2;
        public string Track2 { get { return track2; } set { track2 = value; } }

        private string track3;
        public string Track3 { get { return track3; } set { track3 = value; } }
        #endregion

        public override string ToString()
        {
            return string.Format("1:{0}, 2:{1}, 3:{2}", Track1, Track2, Track3);
        }
    }
}