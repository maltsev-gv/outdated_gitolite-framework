using System;

namespace Resto.Framework.Common.CardProcessor
{
    public class MagnetTrackData : IMagnetTrackData
    {
        public MagnetTrackData()
        {
        }

        public MagnetTrackData(string track1, string track2, string track3)
            : this(track1, track2, track3, GetDefaultSecret(track1, track2, track3))
        { }

        public MagnetTrackData(string track1, string track2, string track3, string secret)
        {
            Track1 = track1;
            Track2 = track2.Replace("/", "");
            Track3 = track3;
            Secret = secret;
        }

        #region IMagnetTrackData Members
        private string track1;
        public string Track1 { get { return track1; } set { track1 = value; } }

        private string track2;
        public string Track2 { get { return track2; } set { track2 = value; } }

        private string track3;
        public string Track3 { get { return track3; } set { track3 = value; } }

        private string secret;
        public string Secret { get { return secret; } set { secret = value; } }
        #endregion

        public override string ToString()
        {
            return string.Format("1:{0}, 2:{1}, 3:{2}", CardUtils.MaskCardTrack(Track1), CardUtils.MaskCardTrack(Track2), CardUtils.MaskCardTrack(Track3));
        }

        private static string GetDefaultSecret(string track1, string track2, string track3)
        {
            return string.Format("{0};{1}?{2}", track1, track2, track3);
        }
    }
}