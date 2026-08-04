using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records
{
    public class BatchRecord
    {
        private HeaderRecord _HeaderRecord;
        private ParameterRecord _ParameterRecord;
        private TrailerRecord _TrailerRecord;

        private List<DetailRecord> _DetailRecords;

        public BatchRecord(HeaderRecord header, ParameterRecord parameter, TrailerRecord trailer)
        {
            this._HeaderRecord = header;
            this._ParameterRecord = parameter;
            this._TrailerRecord = trailer;
        }

        private List<DetailRecord> DetailRecords
        {
            get { return this._DetailRecords; }
            set
            {
                this._DetailRecords = value;
            }
        }

        public string BuildBatch()
        {



            return string.Empty;
        }
    }
}
