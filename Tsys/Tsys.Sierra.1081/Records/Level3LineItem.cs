using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records
{
    public abstract class Level3LineItem : BaseRecord
    {
        protected const string RECORD_TYPE_LINE_ITEM = "L@@@@";
        protected const string DEFAULT_COMMODITY_CODE = "1234";
        protected const string DEFAULT_UNIT_OF_MEASURE = "EAC";

        public Level3LineItem(string recordIndicator, int numberOfFields)
            : base(recordIndicator, numberOfFields)
        {
            this._fields[1] = APPLICATION_TYPE_LEVEL3;
            this._fields[2] = MESSAGE_DELIMITER;
            this._fields[3] = X25_ROUTING_ID;
            this._fields[4] = RECORD_TYPE_LINE_ITEM;
        }

        public string ApplicationType
        {
            get
            {
                return this._fields[1];
            }
        }

        public string MessageDelimiter
        {
            get
            {
                return this._fields[2];
            }
        }

        public string X25RoutingID
        {
            get
            {
                return this._fields[3];
            }
        }

        public string RecordType
        {
            get
            {
                return this._fields[4];
            }
        }

        public string LineItemCardType
        {
            get
            {
                return this._fields[5];
            }
        }
    }
}
