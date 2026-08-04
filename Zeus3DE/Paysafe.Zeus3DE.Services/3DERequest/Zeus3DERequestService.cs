using Paysafe.Zeus3DE.Core;
using Paysafe.Zeus3DE.Data;
using System.Collections.Generic;
using System.Linq;

namespace Paysafe.Zeus3DE.Services
{
    public class Zeus3DERequestService : BaseRepository<Zeus3DERequest>
    {
        public Zeus3DERequestService()
        {

        }

        public int GetNextRunID(int zid)
        {
            int runid = 0;
            IEnumerable<Zeus3DERequest> zeus3derequests = this.Get(Zeus3DERequest => Zeus3DERequest.ZID == zid && Zeus3DERequest.RequestStatusCode == 202);
            runid = zeus3derequests.Count() == 0 ? 1 : zeus3derequests.Max(r => r.RunID) + 1;

            return runid;
        }

        public int GetLatestRunID(int zid)
        {
            int runid = 0;
            IEnumerable<Zeus3DERequest> zeus3derequests = this.Get(Zeus3DERequest => Zeus3DERequest.ZID == zid && Zeus3DERequest.RequestStatusCode == 202);
            runid = zeus3derequests.Count() == 0 ? 1 : zeus3derequests.Max(r => r.RunID);

            return runid;
        }

        public int GetRequestIdByRunid(int zid, int runid)
        {
            IEnumerable<Zeus3DERequest> zeus3derequests = this.Get(Zeus3DERequest => Zeus3DERequest.ZID == zid && (Zeus3DERequest.RequestStatusCode == 202 || Zeus3DERequest.RequestStatusCode == 200) && Zeus3DERequest.RunID == runid);
            return zeus3derequests.FirstOrDefault().RequestID;
        }

        public bool IsResponseRecieved(int zid, int runid)
        {
            IEnumerable<Zeus3DERequest> zeus3derequests = this.Get(Zeus3DERequest => Zeus3DERequest.ZID == zid && Zeus3DERequest.RunID == runid);
            return zeus3derequests.FirstOrDefault().ResponseReceivedDate.HasValue ? true : false;
        }

        public bool IsRequestSend(int zid)
        {
            IEnumerable<Zeus3DERequest> zeus3derequests = this.Get(Zeus3DERequest => Zeus3DERequest.ZID == zid);
            return zeus3derequests.Count() > 0 ? true : false;
        }
    }

}