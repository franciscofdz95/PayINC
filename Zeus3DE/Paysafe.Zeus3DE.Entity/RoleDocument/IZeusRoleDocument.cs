using System;

namespace Paysafe.Zeus3DE.Data
{
   public interface IZeusRoleDocument
    {
        int RoleDocumentID
        {
            get;
        }
        Guid RoleUID
        {
            get;
        }
        
        int DocID
        {
            get;
        }
    }
}
