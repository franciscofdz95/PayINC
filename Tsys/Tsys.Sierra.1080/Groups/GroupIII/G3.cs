using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    public enum G3VersionNumber : byte
    {
        Zero = 0,
        One = 1,
        Seven = 7,
        Eight = 8,
        Nine = 9,
        Ten = 10,
        Eleven = 11,
        Thirteen = 13,
        Fourteen = 14,
        Fifteen = 15,
        Seventeen = 17,
        Eighteen = 18,
        Nineteen = 19,
        Twenty = 20,
        TwentyOne = 21,
        TwentyTwo = 22,
        TwentyThree = 23,
        TwentyFour = 24,
        TwentyFive = 25,
        TwentySix = 26,
        TwentySeven = 27,
        TwentyEight = 28,
        TwentyNine = 29,
        Thirty = 30,
        ThirtyOne = 31,
        ThirtyTwo = 32,
        ThirtyThree = 33,
        ThirtyFour = 34,
        ThirtyFive = 35,
        ThirtySix = 36,
        ThirtySeven = 37,
        ThirtyEight = 38,
        ThirtyNine = 39,
        Forty = 40,
        FortyOne = 41,
        FortyTwo = 42,
        FortyThree = 43,
        FortyFour = 44,
        FortyFive = 45,
        FortySix = 46,
        FortySeven = 47,
        FortyEight = 48,
        FortyNine = 49,
        Fifty = 50,
        FiftyOne = 51,
        FiftyTwo = 52,
        FiftyThree = 53,
        FiftyFour = 54,
        FiftyFive = 55,
        FiftySix = 56,
        FiftySeven = 57,
        FiftyEight = 58,
        FiftyNine = 59,
        Sixty = 60,
        SixtyOne = 61,
        SixtyTwo = 62,
        SixtyThree = 63,
        SixtyFour = 64,
        SixtyFive = 65,
        SixtySix = 66,
        SixtySeven = 67,
        TwoHundred = 200,
    }

    public abstract class G3 : Group1080
    {
        protected G3VersionNumber _G3VersionNumber;
        protected string _VersionNumber;

        public G3()
        {

        }

        public G3VersionNumber G3VersionNumber
        {
            get
            {
                return this._G3VersionNumber;
            }
        }

        public string VersionNumber
        {
            get
            {
                return this._VersionNumber;
            }
        }
    }
}
