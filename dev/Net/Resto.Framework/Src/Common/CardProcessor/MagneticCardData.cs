using JetBrains.Annotations;

namespace Resto.Framework.Common.CardProcessor
{
    public sealed class MagnetTrackData
    {
        #region Fields
        private readonly string track1;
        private readonly string track2;
        private readonly string track3;
        private readonly string secret;
        #endregion

        #region Ctors
        [UsedImplicitly]
        private MagnetTrackData()
        {}

        public MagnetTrackData(string track1, string track2, string track3)
            : this(track1, track2, track3, GetDefaultSecret(track1, track2, track3))
        {}

        public MagnetTrackData(string track1, string track2, string track3, string secret)
        {
            this.track1 = track1;
            this.track2 = track2;
            this.track3 = track3;
            this.secret = secret;
        }
        #endregion

        #region Props
        [CanBeNull]
        public string Track1
        {
            get { return track1; }
        }

        [CanBeNull]
        public string Track2
        {
            get { return track2; }
        }

        [CanBeNull]
        public string Track3
        {
            get { return track3; }
        }

        [CanBeNull]
        public string Secret
        {
            get { return secret; }
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return string.Format("1:{0}, 2:{1}, 3:{2}", CardUtils.MaskCardTrack(Track1), CardUtils.MaskCardTrack(Track2), CardUtils.MaskCardTrack(Track3));
        }

        private static string GetDefaultSecret(string track1, string track2, string track3)
        {
            return string.Format("{0};{1}?{2}", track1, track2, track3);
        }
        #endregion
    }
}