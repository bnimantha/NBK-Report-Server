using System;

namespace Com.Isi.Client.ClientUtils
{

    public class _DisplayAndValuePair : IComparable
    {
        private string zDisplayValue;
        private string zIndex;

        public _DisplayAndValuePair()
        {
        }

        public _DisplayAndValuePair(string pDisplayValue, string pIndex)
            : this(pDisplayValue, pIndex, 0)
        {
        }
        public _DisplayAndValuePair(string pDisplayValue, string pIndex, int _sequence)
        {
            this.zDisplayValue = pDisplayValue;
            this.zIndex = pIndex;
            this.sequence = _sequence;
        }

        public string DisplayValue
        {
            get
            {
                return zDisplayValue;
            }
            set { zDisplayValue = value; }
        }

        public string Index
        {
            get
            {
                return zIndex;
            }
            set { zIndex = value; }
        }


        private int sequence = 0;

        public int Sequence
        {
            get { return sequence; }
            set { sequence = value; }
        }

        public override string ToString()
        {
            return this.zIndex + " - " + this.zDisplayValue;
        }

        #region IComparable Members

        public int CompareTo(object obj)
        {
            if (obj is _DisplayAndValuePair)
            {
                _DisplayAndValuePair d = obj as _DisplayAndValuePair;
                return sequence.CompareTo(d.sequence);
            }
            else
                return -1;
        }

        #endregion
    }
}