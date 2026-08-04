using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records.ODG
{
    /// <summary>
    /// optional data groups that can be added to a Detail record
    /// </summary>
    public enum ODG : byte
    {
        NotSet = 0,
        ODG_1 = 1,
        ODG_2 = 2,
        ODG_3 = 3,
        ODG_4 = 4,
        ODG_5 = 5,
        ODG_6 = 6,
        ODG_7 = 7,
        ODG_8 = 8,
        ODG_9 = 9,
        ODG_10 = 10,
        ODG_11 = 11,
        ODG_12 = 12,
        ODG_13 = 13,
        ODG_14 = 14,
        ODG_15 = 15,
        ODG_16 = 16,
        ODG_17 = 17,
        ODG_18 = 18,
        ODG_19 = 19,
        ODG_20 = 20,
        ODG_21 = 21,
        ODG_22 = 22,
        ODG_23 = 23,
        ODG_24 = 24,
        ODG_25 = 25,
        ODG_26 = 26,
        ODG_27 = 27,
        ODG_28 = 28,
        ODG_29 = 29,
        ODG_30 = 30,
        ODG_31 = 31,
        ODG_32 = 32,
        ODG_33 = 33,
        ODG_34 = 34,
        ODG_35 = 35,
        ODG_36 = 36,
        ODG_37 = 37,
        ODG_38 = 38,
        ODG_39 = 39,
        ODG_40 = 40,
        ODG_41 = 41,
        ODG_42 = 42,
        ODG_43 = 43,
        ODG_44 = 44,
        ODG_45 = 45,
        ODG_46 = 46,
        ODG_47 = 47,
        ODG_48 = 48,
    }

    /// <summary>
    /// this class is used to create mapping of ODGs that will be used in a DetailRecord. It simply outputs a char which 
    /// will be used in the DetailRecord to let Tsys know which ODGs we're sending them. I won't go into the details in the 
    /// comments but if you're curious of how ODG mappings are done, refer to section 4.243.1 Group map (optional data 
    /// group designation) of Sierra - EIS 1081 - Version 13.3.pdf to get more details. This class basically implements
    /// the Tsys algorithm for ODG mappings
    /// </summary>
    public class OptDataGroupMap
    {
        private BitArray _ODGMapping = new BitArray(8);
        private const int OFFSET = 2;

        public OptDataGroupMap()
        {
            //bit 7 needs to always be true per spec
            this._ODGMapping[1] = true;
        }

        /// <summary>
        /// sets the ODG mapping and enables/disables the correct bit
        /// </summary>
        /// <param name="odg">the ODG to set</param>
        /// <param name="enabled">true to enable ODG</param>
        public void SetODG(ODG odg, bool enabled)
        {
            //within an ODG mapping byte, we can only have 6 ODGs, the first two bits are reserved
            //so we'll use 6 as a mod to figure out the position to set the bit flag
            int position = odg.GetHashCode() % 6;

            //if we get a mod of 0 then set position to 6
            if (position == 0)
                position = 6;

            //use the offset (2) plus position to set the ODG
            this._ODGMapping[this._ODGMapping.Length - position] = enabled;
        }

        /// <summary>
        /// Gets the ODG mapping char 
        /// </summary>
        /// <returns>ODG char mapping</returns>
        public char GetRecordType()
        {
            int result = 0;

            for(int i=0; i < 8; i++)
            {
                //if true, then shift it like it hot'
                if(this._ODGMapping[i])
                {
                    //shift left to get the value and increment the result
                    result += (1 << (7 - i));
                }
            }

            //the result maps to an ASCII character
            return (char)result;
        }
    }
}
