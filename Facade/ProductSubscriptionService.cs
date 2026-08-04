using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.DataObjects.Reporting;
using PaymentXP.BusinessObjects.Notify;
using PaymentXP.BusinessObjects.Tickets;
using CommonUtility;
using System.IO;
using log4net;
using System.Configuration;
using OfficeOpenXml;

namespace PaymentXP.Facade
{
    public class ProductSubscriptionService
    {
        public static void Subscribe(MerchantApp merchant, User purchaser, ePortals portal, Product product)
        {
            //validate input integrity
            if (merchant == null) { throw new ArgumentNullException("merchant"); }
            if (purchaser == null) { throw new ArgumentNullException("purchaser"); }
            if (product == null) { throw new ArgumentNullException("product"); }

            //insert product subscription, contract, etc.
            DataProduct.InsertMerchantProductSubscription(
                                            product.ProductId,
                                            int.Parse(merchant.ID),
                                            true, //set IsActive = true
                                            (int)portal,
                                            int.Parse(purchaser.UserID));

            InsertFees(merchant, product); //PXP- 3169  

            //Ani: PXP2902 : Send notification email only if product subscription is for UPDATE-XP
            if (product.ProductId.Equals((int)ProductTypes.UPDATE_XP))
                SendProductSubscriptionWelcomeEmail(product, merchant);

            //Create Ticket only if Ticket creation is enabled for the product
            if (!merchant.Office.Equals(CommonUtility.Util.Offices.Irvine))
            {
                if (product.CreateTicket)
                {
                    // only send ticket if the status is in operations, deployment, or merchant support.
                    if (merchant.StatusName.ToUpper().StartsWith("OP") ||
                        merchant.StatusName.ToUpper().StartsWith("DP") ||
                        merchant.StatusName.ToUpper().StartsWith("MS"))
                    {
                        if (portal.Equals(ePortals.ZEUS) || (portal.Equals(ePortals.MERCHANT) && product.ProductId.Equals((int)ProductTypes.APRIVA)))   //PXP-4961 RThakur
                        {
                            CreateNewSubscriptionTicket(merchant, product, purchaser.UserName, portal);
                        }
                        else
                        {
                            CreateNewSubscriptionTicket(merchant, product);
                        }
                    }
                }
            }

            // PXP-2590 Rohit Thakur        //DM-4131 prevent duplicate note
            if (merchant.Office.Equals(CommonUtility.Util.Offices.Irvine) && product.ProductId != (int)ProductTypes.RDRSetup)   // TODO 
            {
                if (!product.CreateNoteOnSubscribe)
                {
                    // only send ticket if the status is in operations, deployment, or merchant support.
                    if (merchant.StatusName.ToUpper().StartsWith("OP") ||
                        merchant.StatusName.ToUpper().StartsWith("DP") ||
                        merchant.StatusName.ToUpper().StartsWith("MS"))
                    {
                        //DM-4112
                        if (portal.Equals(ePortals.ZEUS) || (portal.Equals(ePortals.MERCHANT) && (product.ProductId.Equals((int)ProductTypes.APRIVA) || product.ProductId.Equals((int)ProductTypes.RDR))))   //PXP-4961 RThakur
                        {
                            CreateNewSubscriptionTicket(merchant, product, purchaser.UserName, portal);
                        }
                        else
                        {
                            CreateNewSubscriptionTicket(merchant, product);
                        }
                    }
                }
                //PXP-3685                              
                if (product.CreateNoteOnSubscribe)
                {
                    InsertMerchantNotesForSubscriptionOnOff(merchant.MerchantAppUID, purchaser.UserName, portal, product.Name, true, merchant.ID);
                }
            }
        }



        public static void CreateNewSubscriptionTicket(MerchantApp ma, Product p)
        {
            if (ma != null && p != null)
            {

                // find what portal it was created on
                ePortals eP = ePortals.ZEUS; // default to zeus??

                if (p.IsVisibleOnAgentPortal)
                {
                    eP = ePortals.AGENT;
                }
                else if (p.IsVisibleOnMerchantPortal)
                {
                    eP = ePortals.MERCHANT;
                }
                else if (p.IsVisibleOnPaymentXP)
                {
                    eP = ePortals.PAYMENTXP;
                }
                else if (p.IsVisibleOnZeus)
                {
                    eP = ePortals.ZEUS;
                }
                else if (p.IsVisibleOnApplicationXP)
                {
                    eP = ePortals.AppXP;
                }

                // create a ticket
                Ticket t = new Ticket();
                t.StatusID = Ticket.TICKET_OPEN;

                //direct the ticket to Client Services for all products except the update xp OR if brand is meritus
                if (p.ProductId == (int)ProductTypes.UPDATE_XP || ma.Brand == MerchantBrand.Meritus)
                {
                    t.DepartmentID = "5";   /* Deployment */
                    t.CategoryID = "1061";   /* Product Opt In (implies parent of "New Account")  */
                }
                //PXP-2461 Rohit Thakur
                else if (p.ProductId == (int)ProductTypes.ANDROID_PAY)
                {
                    t.DepartmentID = "4";   /* Deployment */
                    t.CategoryID = "2137";
                }
                else
                {
                    t.DepartmentID = "4";   /* Client Services */
                    t.CategoryID = "1051";   /* Product Opt In (implies parent of "New Account")   */
                }

                t.MerchantAppUID = ma.MerchantAppUID;
                t.AgentUID = ma.AgentUID;

                t.Problem = String.Format(ConstantFacade.TicketProblemTemplate, p.Name, eP.ToString());
                t.UserCreated = "Product Subscription Service";
                t.TicketType = eTicketType.Ticket;
                //t.DueDate = DateTime.Now.AddDays(2);

                DateTime dt = DateTime.Today.AddDays(2);
                t.DueDate = new DateTime(dt.Year, dt.Month, dt.Day, 18, 0, 0);
                t.TimeZone = "6";
                t.OfficeID = ma.Office.GetHashCode();
                //t.Origin = 4;  // Origin: Internal. Added to satisfy ticket screen.

                DataTicket.GetInstance().InsertTicket(t);

                TicketNotification.NewTicketCreated(t.TicketUID, false);
            }
        }

        //PXP-2955
        public static void CreateNewSubscriptionTicket(MerchantApp ma, Product p, string userName, ePortals portal)
        {
            if (ma != null && p != null)
            {

                // find what portal it was created on
                ePortals eP = ePortals.ZEUS; // default to zeus??

                if (p.IsVisibleOnAgentPortal)
                {
                    eP = ePortals.AGENT;
                }
                else if (p.IsVisibleOnMerchantPortal)
                {
                    eP = ePortals.MERCHANT;
                }
                else if (p.IsVisibleOnPaymentXP)
                {
                    eP = ePortals.PAYMENTXP;
                }
                else if (p.IsVisibleOnZeus)
                {
                    eP = ePortals.ZEUS;
                }
                else if (p.IsVisibleOnApplicationXP)
                {
                    eP = ePortals.AppXP;
                }

                // create a ticket
                Ticket t = new Ticket();
                t.StatusID = Ticket.TICKET_OPEN;

                //direct the ticket to Client Services for all products except the update xp OR if brand is meritus
                if (p.ProductId == (int)ProductTypes.UPDATE_XP || ma.Brand == MerchantBrand.Meritus)
                {
                    t.DepartmentID = "5";   /* Deployment */
                    t.CategoryID = "1061";   /* Product Opt In (implies parent of "New Account")  */
                }
                //PXP-2461 Rohit Thakur
                else if (p.ProductId == (int)ProductTypes.ANDROID_PAY)
                {
                    t.DepartmentID = "4";   /* Deployment */
                    t.CategoryID = "2137";
                }
                else
                {
                    t.DepartmentID = "4";   /* Client Services */
                    t.CategoryID = "1051";   /* Product Opt In (implies parent of "New Account")   */
                }

                t.MerchantAppUID = ma.MerchantAppUID;
                t.AgentUID = ma.AgentUID;

                t.Problem = String.Format(ConstantFacade.TicketProblemTemplate, p.Name, portal.ToString());
                t.UserCreated = "Product Subscription Service";
                t.TicketType = eTicketType.Ticket;
                //t.DueDate = DateTime.Now.AddDays(2);

                DateTime dt = DateTime.Today.AddDays(2);
                t.DueDate = new DateTime(dt.Year, dt.Month, dt.Day, 18, 0, 0);
                t.TimeZone = "6";
                t.OfficeID = ma.Office.GetHashCode();
                //t.Origin = 4;  // Origin: Internal. Added to satisfy ticket screen.

                //start DM-4112
                if (p.ProductId == (int)ProductTypes.RDR)
                {
                    TicketTemplate ticketTemplate = GetTicketTemplateByName(ConstantFacade.RDR.TicketTemplateName.ToString(), new TimeZones());
                    if (ticketTemplate != null)
                    {
                        t.DepartmentID = ticketTemplate.DepartmentID.ToString();
                        t.CategoryID = ticketTemplate.SubCategoryID.ToString();
                        t.Problem = String.Format(ticketTemplate.Issue, DateTime.Today.ToString("MM/dd/yyyy"));
                        t.DueDate = DateTime.Today.AddDays(ticketTemplate.DueDays).AddHours(17);
                    }
                }

                //end DM-4112
                DataTicket.GetInstance().InsertTicket(t);

                TicketNotification.NewTicketCreated(t.TicketUID, false);

                //DM-4112
                if (p.ProductId == (int)ProductTypes.RDR)
                {
                    InsertMerchantNotesForSubscriptionOnOff(ma.MerchantAppUID, userName, portal, p.Name, true, ma.ID, t.TicketID);
                }
                else
                {
                    InsertMerchantNotesForTicket(ma.MerchantAppUID, userName, portal, t);  //PXP-2955 and PXP-3675
                }

            }
        }

        public static void TurnOffSubscription(MerchantApp merchant, User purchaser, ePortals portal, Product product)
        {
            //validate input integrity
            if (merchant == null) { throw new ArgumentNullException("merchant"); }
            if (purchaser == null) { throw new ArgumentNullException("purchaser"); }
            if (product == null) { throw new ArgumentNullException("product"); }

            //un-subscribe
            DataProduct.InsertMerchantProductSubscription(
                                            product.ProductId,
                                            int.Parse(merchant.ID),
                                            false,
                                            (int)portal,
                                            int.Parse(purchaser.UserID));

            //eluxa: i'm commenting out the code below because we do not want to set the merchant fees
            //below to 0 when the merchant is unsubscribed to the below products. we want to keep history
            //of merchant fees

            //remove fees {this is custom by product so we'd add here if new products have new fees}
            //if (product.FeeList != null)
            //{
            //    switch (product.ProductId)
            //    {
            //        case 2:
            //            DataProduct.InsertMerchantProductFeesPaymentXP(new Guid(merchant.MerchantAppUID), 0, 0, 0);
            //            break;
            //        case 3:
            //            DataProduct.InsertMerchantProductFeesCBMS(new Guid(merchant.MerchantAppUID), 0, 0, 0);
            //            break;
            //        case 4:
            //            DataProduct.InsertMerchantProductFeesFraudXP(new Guid(merchant.MerchantAppUID), 0, 0, 0);
            //            break;
            //    }
            //}

            // PXP-2590 Rohit Thakur                                        //DM-4131 prevent duplicate note
            if (merchant.Office.Equals(CommonUtility.Util.Offices.Irvine) && product.CreateNoteOnUnsubscribe && product.ProductId != (int)ProductTypes.RDRSetup)   // TODO 
            {
                InsertMerchantNotesForSubscriptionOnOff(merchant.MerchantAppUID, purchaser.UserName, portal, product.Name, false, merchant.ID);
            }
        }

        private static void SendProductSubscriptionWelcomeEmail(Product p, MerchantApp ma)
        {
            NotificationType notifyType = NotificationType.ProductSubscription;

            if (p.ProductId == (int)ProductTypes.UPDATE_XP)
                notifyType = NotificationType.ProductSubscriptionUpdateXP;

            MerchantNotification notification = NotificationService.GetMerchantNotification(ma.MerchantAppUID, notifyType, ma.PrivateLabelUID);

            NotificationService.SetDefaultMerchantNotification(notification, ma);

            //set product parameters
            notification.SetMessageParameter("ProductName", p.Name);
            notification.SetMessageParameter("AlertName", "Product Subscription");
            notification.SetMessageParameter("AlertDate", DateTime.Now.ToShortDateString());

            //set subject parameters
            notification.SetSubjectParameter("ProductName", p.Name);
            notification.SetSubjectParameter("BusinessDBAName", ma.BusinessDBAName);

            //set from/to email addresses
            notification.FromAddress = notification.PrivateLabel.PLEmail;
            notification.AddRecipient(ma.BusinessEmailAddress);
            notification.AddCCRecipient(Constants.CLIENT_SERVICE_EMAIL);
            notification.AddBccRecipient(ResourceService.AppResources["PaysafeWestProductOwner"]);


            // Set merchantDetails
            notification.MerchantUID = ma.MerchantAppUID;
            notification.AgentUID = ma.AgentUID;

            //send it!
            NotificationService.SendNotification(notification);
        }

        public static void CreateTicketsForProductsWithoutSubscriptionTicket(MerchantApp agreement)
        {

            // all products they're currently subscribed to
            List<Subscription> liS = DataProduct.GetMerchantCurrentProductSubscriptionList(Convert.ToInt32(agreement.ID));


            // all product subscripton tickets for this merchant.
            DataTable dtTickets = DataTicket.GetTicketsPaging(new Hashtable {
                {"@MerchantAppUID", agreement.MerchantAppUID},
                {"@CategoryIDList", "1061,1051"},
                {"@PageSize", 9999},
                {"@CurrentPage", 1},
                {"@SortOrder", ""},
                {"@SortDirection", 0}
            }, 9999, 1);



            // find all products that have at least 1 subscription ticket.
            List<string> liProductStr = new List<string>();
            foreach (DataRow dr in dtTickets.Rows)
            {

                string problem = dr["Problem"].ToString();

                // we need to parse the string problem string to determine what product and portal it is.
                // unfortunately there is no way for us to actually tell what product this ticket is related to. so that's why we parse.
                //example string: New subscription for product FRAUD XP created from PAYMENTXP Portal.
                string[] arr = problem.Replace("New subscription for product ", "").Replace(" Portal", "").Replace(" created from ", "|").Split(new char[] { '|' });

                string product = arr[0].ToUpper().Trim();
                string portal = arr[1];

                if (!liProductStr.Contains(product))
                {
                    liProductStr.Add(product);
                }
            }

            if (liS != null)
            {
                // for each subscribed product, create a ticket if it's not been created yet.
                foreach (Subscription s in liS)
                {
                    string product_name = s.Product.Name.ToUpper().Trim();

                    if (!liProductStr.Contains(product_name))
                    {
                        if (!agreement.Office.Equals(CommonUtility.Util.Offices.Irvine)) // If office is NOT Irvine then ticket creation depends on CreateTicket property
                        {
                            if (s.Product.CreateTicket)
                            {
                                // create ticket for this product.
                                ProductSubscriptionService.CreateNewSubscriptionTicket(agreement, s.Product);
                            }
                        }
                        else if (agreement.Office.Equals(CommonUtility.Util.Offices.Irvine)) // PXP-2959 If office is Irvine then ticket creation depends on CreateNoteOnSubscribe property 
                        {
                            if (!s.Product.CreateNoteOnSubscribe)   //PXP-3685
                                ProductSubscriptionService.CreateNewSubscriptionTicket(agreement, s.Product);
                        }
                    }

                }
            }
        }

        //PXP-2955
        public static void CreateTicketsForProductsWithoutSubscriptionTicket(MerchantApp agreement, string userName, ePortals currentPortal)
        {

            // all products they're currently subscribed to
            List<Subscription> liS = DataProduct.GetMerchantCurrentProductSubscriptionList(Convert.ToInt32(agreement.ID));


            // all product subscripton tickets for this merchant.
            DataTable dtTickets = DataTicket.GetTicketsPaging(new Hashtable {
                {"@MerchantAppUID", agreement.MerchantAppUID},
                {"@CategoryIDList", "1061,1051"},
                {"@PageSize", 9999},
                {"@CurrentPage", 1},
                {"@SortOrder", ""},
                {"@SortDirection", 0}
            }, 9999, 1);



            // find all products that have at least 1 subscription ticket.
            List<string> liProductStr = new List<string>();
            foreach (DataRow dr in dtTickets.Rows)
            {

                string problem = dr["Problem"].ToString();

                // we need to parse the string problem string to determine what product and portal it is.
                // unfortunately there is no way for us to actually tell what product this ticket is related to. so that's why we parse.
                //example string: New subscription for product FRAUD XP created from PAYMENTXP Portal.
                string[] arr = problem.Replace("New subscription for product ", "").Replace(" Portal", "").Replace(" created from ", "|").Split(new char[] { '|' });

                string product = arr[0].ToUpper().Trim();
                string portal = arr[1];

                if (!liProductStr.Contains(product))
                {
                    liProductStr.Add(product);
                }
            }

            if (liS != null)
            {
                // for each subscribed product, create a ticket if it's not been created yet.
                foreach (Subscription s in liS)
                {
                    string product_name = s.Product.Name.ToUpper().Trim();

                    if (!liProductStr.Contains(product_name))
                    {
                        if (!agreement.Office.Equals(CommonUtility.Util.Offices.Irvine)) // If office is NOT Irvine then ticket creation depends on CreateTicket property
                        {
                            if (s.Product.CreateTicket)
                            {
                                ProductSubscriptionService.CreateNewSubscriptionTicket(agreement, s.Product, userName, currentPortal);
                            }
                        }
                        else if (agreement.Office.Equals(CommonUtility.Util.Offices.Irvine)) // PXP-2959 If office is Irvine then ticket creation depends on CreateNoteOnSubscribe property 
                        {
                            if (!s.Product.CreateNoteOnSubscribe)   //PXP-3685
                                ProductSubscriptionService.CreateNewSubscriptionTicket(agreement, s.Product, userName, currentPortal);
                        }
                    }
                }
            }
        }

        //PXP-2590 Rohit Thakur
        public static void InsertMerchantNotesForSubscriptionOnOff(string merchantAppUID, string purchaserUserName, ePortals portal, string productName, bool turnSubscriptionOn, string ZID = null, string ticketID = null)
        {
            string subject = string.Empty;
            string notes = string.Empty;
            //PXP-2959
            string portalName = (portal.Equals(2)) ? "Insight" : Convert.ToString(portal);
            if (turnSubscriptionOn)
            {
                subject = string.Format("{0} Subscribed", productName);
                if (productName.Contains("RDR"))
                {
                    if (portal.Equals(ePortals.ZEUS))
                    {
                        notes = string.Format("Merchant has requested enrollment into Rapid Dispute Resolution, via Zeus by internal user: {0}. Request for enrollment has been submitted to Verifi.", purchaserUserName);
                    }
                    else if (portal.Equals(ePortals.MERCHANT))
                    {
                        notes = string.Format("Merchant has requested enrollment into Rapid Dispute Resolution, Version {0} of the End User Agreement was agreed to via Insight User ID: {1}. Request for Enrollment has been submitted to Verifi.", ConstantFacade.RDR.EUSA_FILE_VERSION, ZID);
                    }
                }
                else
                {
                    notes = string.Format("{0} has been subscribed from {1} portal", productName, portalName);
                }

            }
            if (!turnSubscriptionOn)
            {
                subject = string.Format("{0} Unsubscribed", productName);
                notes = string.Format("{0} has been unsubscribed from {1} portal", productName, Convert.ToString(portal));
            }

            MerchantNotes ObjMerchantNotes = new MerchantNotes();
            ObjMerchantNotes.MerchantAppUID = merchantAppUID;
            ObjMerchantNotes.Subject = subject;
            ObjMerchantNotes.Notes = notes;
            ObjMerchantNotes.NoteID = "620"; //NoteId for Subscription  PXP-2959
            ObjMerchantNotes.View_Agent = true; //Access to Agent/Partner checkbox
            ObjMerchantNotes.View_Bank = true;
            ObjMerchantNotes.View_MPSAll = true; //Access to Internal checkbox
            ObjMerchantNotes.Email_Agent = false;
            ObjMerchantNotes.UserCreated = purchaserUserName;
            ObjMerchantNotes.DateCreated = DateTime.Now;
            //DM-4112
            if (!string.IsNullOrWhiteSpace(ticketID))
            {
                ObjMerchantNotes.TicketID = ticketID;
            }

            DataAccess.DataMerchantAppDao.InsertMerchantNotes(ObjMerchantNotes);
        }
        public static void InsertMerchantNote(string merchantAppUID, string subject, string notes, string userCreate, string ticketID = null)
        {

            MerchantNotes ObjMerchantNotes = new MerchantNotes();
            ObjMerchantNotes.MerchantAppUID = merchantAppUID;
            ObjMerchantNotes.Subject = subject;
            ObjMerchantNotes.Notes = notes;
            //ObjMerchantNotes.NoteID = "620"; //NoteId for Subscription  PXP-2959
            ObjMerchantNotes.View_Agent = true; //Access to Agent/Partner checkbox
            ObjMerchantNotes.View_Bank = true;
            ObjMerchantNotes.View_MPSAll = true; //Access to Internal checkbox
            ObjMerchantNotes.Email_Agent = false;
            ObjMerchantNotes.UserCreated = userCreate;
            ObjMerchantNotes.DateCreated = DateTime.Now;
            //DM-4112
            if (!string.IsNullOrWhiteSpace(ticketID))
            {
                ObjMerchantNotes.TicketID = ticketID;
            }

            DataAccess.DataMerchantAppDao.InsertMerchantNotes(ObjMerchantNotes);
        }
        //PXP-2955 and PXP-3675
        public static void InsertMerchantNotesForTicket(string merchantAppUID, string purchaserUserName, ePortals portal, Ticket t)
        {
            string SubjectForNoteTemplate = "Department:{0}; Category:{1}; Subcategory:{2}";
            string subject = string.Empty;

            Hashtable tDeptParms = new Hashtable();
            tDeptParms.Add("@DeptID", t.DepartmentID);
            IList<TicketDepartment> deptList = CachedLookupFacade.GetCachedTicketDepartmentList(tDeptParms);

            Hashtable tCatParms = new Hashtable();
            tCatParms.Add("@CategoryID", t.CategoryID); //PXP-3675
            IList<TicketCategories> categList = CachedLookupFacade.GetCachedTicketCategoryList(tCatParms);
            Hashtable tParentCatParms = new Hashtable();
            tParentCatParms.Add("@CategoryID", categList.FirstOrDefault().ParentID); //PXP-3675
            IList<TicketCategories> parentCateg = CachedLookupFacade.GetCachedTicketCategoryList(tParentCatParms);

            subject = String.Format(SubjectForNoteTemplate, deptList.FirstOrDefault().Name, parentCateg.FirstOrDefault().Name, categList.FirstOrDefault().Name);

            MerchantNotes ObjMerchantNotes = new MerchantNotes();
            ObjMerchantNotes.MerchantAppUID = merchantAppUID;
            ObjMerchantNotes.Subject = subject;
            ObjMerchantNotes.Notes = t.Problem;
            ObjMerchantNotes.NoteID = string.Empty; //TODO confirm if Empty is OK
            ObjMerchantNotes.View_Agent = true;
            ObjMerchantNotes.View_Bank = true;
            ObjMerchantNotes.View_MPSAll = true;
            ObjMerchantNotes.Email_Agent = false;
            ObjMerchantNotes.UserCreated = purchaserUserName;
            ObjMerchantNotes.DateCreated = DateTime.Now;
            if (!string.IsNullOrEmpty(t.TicketID))
            {
                ObjMerchantNotes.TicketID = t.TicketID.Substring(6);
            }

            DataAccess.DataMerchantAppDao.InsertMerchantNotes(ObjMerchantNotes);
        }


        //PXP- 3169  
        public static void InsertFees(MerchantApp merchant, Product product)
        {
            //add fees {this is custom by product so we'd add here if new products have new fees}
            if (product.FeeList != null)
            {
                switch (product.ProductId)
                {
                    case (int)ProductTypes.PXP:
                        DataProduct.InsertMerchantProductFeesPaymentXP(new Guid(merchant.MerchantAppUID),
                                            product.FeeList.First(x => x.FeeId == 170).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 150).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 160).MerchantCost);
                        break;

                    case (int)ProductTypes.FXP:
                        DataProduct.InsertMerchantProductFeesFraudXP(new Guid(merchant.MerchantAppUID),
                                            product.FeeList.First(x => x.FeeId == 300).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 280).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 290).MerchantCost);
                        break;

                    case (int)ProductTypes.CBMS: //cbms
                        DataProduct.InsertMerchantProductFeesCBMS(new Guid(merchant.MerchantAppUID),
                                            product.FeeList.First(x => x.FeeId == 281).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 282).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 283).MerchantCost);
                        break;

                    case (int)ProductTypes.CB_REFUND: // cbmsplus
                        DataProduct.InsertMerchantProductFeesCBMSPlus(new Guid(merchant.MerchantAppUID),
                                           product.FeeList.First(x => x.FeeId == 284).MerchantCost);
                        break;

                    case (int)ProductTypes.APRIVA: // apriva wireless
                        DataProduct.InsertMerchantProductFeesApriva(new Guid(merchant.MerchantAppUID),
                                            product.FeeList.First(x => x.FeeId == 330).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 331).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 332).MerchantCost);

                        break;

                    //case (int)ProductTypes.ACH_GUARD_FILTER: // ACH Guard
                    //    DataProduct.InsertMerchantProductFeesACHGuard(merchant.ID,
                    //                        product.FeeList.First(x => x.FeeId == 600).MerchantCost,
                    //                        product.FeeList.First(x => x.FeeId == 601).MerchantCost,
                    //                        product.FeeList.First(x => x.FeeId == 602).MerchantCost);

                    //    break;

                    //Ani: PXP2902 : Updating Fees
                    case (int)ProductTypes.UPDATE_XP: // Update XP
                        DataProduct.InsertMerchantProductFeesUpdateXP(merchant.ID,
                                            product.FeeList.First(x => x.FeeId == 340).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 341).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 342).MerchantCost,
                                            product.FeeList.First(x => x.FeeId == 343).MerchantCost);

                        break;

                }
            }
        }



        //PXP-10890 By Sanidhya:Start

        public static void Cbms_CbmsPlusAutomaticSubscriptionOn(MerchantApp _merchant, int productID)
        {
            if (_merchant.Office.Equals(CommonUtility.Util.Offices.Irvine))
            {
                if (String.IsNullOrEmpty(_merchant.NotificationEmails))
                {
                    string alertids = String.Empty;
                    if (productID == Constants.PRODUCT_CBMS)
                    {
                        alertids = Constants.CBMS_CHARGEBACK_ALERTID;
                        DataAccess.DataMerchantAppDao.UpdateMerchantSubscriptionAlerts(alertids, Int32.Parse(_merchant.ID), true, true, true, null);
                    }
                    else if (productID == Constants.PRODUCT_CBMSPLUS)
                    {
                        alertids = Constants.CBMS_PLUS_ACTIVITY_ALERTID + ',' + Constants.CBMS_PLUS_DAILYREPORT_ALERTID;
                        DataAccess.DataMerchantAppDao.UpdateMerchantSubscriptionAlerts(alertids, Int32.Parse(_merchant.ID), true, true, true, null);

                    }


                }
                else
                {
                    string alertids = String.Empty;
                    String[] emails = _merchant.NotificationEmails.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                    StringBuilder emailList = new StringBuilder();
                    foreach (var item in emails.Distinct())
                    {

                        emailList.Append(String.Format(",{0}", item.Replace("\r\n", String.Empty)));
                    }
                    if (productID == Constants.PRODUCT_CBMS)
                    {
                        alertids = Constants.CBMS_CHARGEBACK_ALERTID;
                        DataAccess.DataMerchantAppDao.UpdateMerchantSubscriptionAlerts(alertids, Int32.Parse(_merchant.ID), true, false, true, emailList.ToString().Substring(1));
                    }
                    else if (productID == Constants.PRODUCT_CBMSPLUS)
                    {
                        alertids = Constants.CBMS_PLUS_ACTIVITY_ALERTID + ',' + Constants.CBMS_PLUS_DAILYREPORT_ALERTID;
                        DataAccess.DataMerchantAppDao.UpdateMerchantSubscriptionAlerts(alertids, Int32.Parse(_merchant.ID), true, false, true, emailList.ToString().Substring(1));
                    }


                }
            }


        }

        public static void Cbms_CbmsPlusAutomaticSubscriptionOff(MerchantApp _merchant, int productID)
        {
            if (_merchant.Office.Equals(CommonUtility.Util.Offices.Irvine))
            {
                if (productID == Constants.PRODUCT_CBMS)
                {
                    string alertid = String.Empty;
                    alertid = Constants.CBMS_CHARGEBACK_ALERTID;
                    DataAccess.DataMerchantAppDao.UpdateMerchantSubscriptionAlerts(alertid, Int32.Parse(_merchant.ID), true, true, false, null);

                }
                else if (productID == Constants.PRODUCT_CBMSPLUS)
                {
                    string alertid = String.Empty;
                    alertid = Constants.CBMS_PLUS_ACTIVITY_ALERTID + ',' + Constants.CBMS_PLUS_DAILYREPORT_ALERTID;
                    DataAccess.DataMerchantAppDao.UpdateMerchantSubscriptionAlerts(alertid, Int32.Parse(_merchant.ID), true, true, false, null);
                }
            }

        }

        //PXP-10890 By Sanidhya:End

        //DM-3868 Send Merchant Enrollment Email
        public static void SendMerchantSubscribeEmail(MerchantApp merchant, User purchaser, ePortals portal)
        {
            //start DM-3738 Send email to Merchant requesting enrollment
            bool isSuccess = false;

            switch (portal)
            {
                case ePortals.ZEUS:

                    isSuccess = SendEmailMerchant(merchant, EmailTemplateTypes.RDRZeusSubscribeMerchantTemplate, purchaser.UserName);

                    break;
                // start DM-3738 by Jorge Perez
                case ePortals.MERCHANT:
                    string path = string.Empty;

                    Hashtable files = new Hashtable();
                    path = String.Format(@"{0}{1}\{2}", AppContext.BaseDirectory, ConstantFacade.RDR.RESOURCES_PATH, ConstantFacade.RDR.EUSA_FILE);
                    FileInfo fi = new FileInfo(path);
                    if (fi.Exists)
                    {

                        byte[] eusa = new byte[fi.Length];
                        FileStream filestream = fi.OpenRead();
                        filestream.Read(eusa, 0, eusa.Length);
                        filestream.Close();
                        files.Add(fi.Name, eusa);
                        isSuccess = SendEmailMerchant(merchant, EmailTemplateTypes.RDRInsightSubscribeMerchantTemplate, purchaser.UserName, files);
                    }

                    break;
                    // end DM-3738                  
            }
            //end DM-3738
        }

        //start DM-3506 by Jorge Perez
        public static bool SendEmailMerchant(MerchantApp merchant, EmailTemplateTypes emailTemplateType, string userName, Hashtable attachments = null)
        {
            bool sentSuccessfully;
            try
            {
                //Create Email Template                
                MPSEmailTemplate emailTemplate = DataMPSEmailTemplate.GetTemplate((int)emailTemplateType);

                var from = Constants.CLIENT_SERVICE_EMAIL;
                var to = merchant.BusinessEmailAddress;
                //DM-4023 by Jorge Perez
                var dictValues = new Dictionary<string, string>() { { "ZID", merchant.ID }, { "MID", merchant.ID }, { "MerchantDBA", merchant.BusinessDBAName } };
                string subject = Template.getTemplateAndFill_FromString(emailTemplate.Subject, dictValues);
                string body = Template.getTemplateAndFill_FromString(emailTemplate.Content, dictValues);
                // start DM-3738 by Jorge Perez
                sentSuccessfully = attachments != null && attachments.Count > 0 ?
                    Email.SendEmail(subject, body, body, from, to, string.Empty, string.Empty, attachments) :
                    MerchantFacade.SendEmail(subject, body, body, from, to, string.Empty, string.Empty, attachments, merchant.MerchantAppUID, userName);
                // end DM-3738
            }
            catch
            {
                sentSuccessfully = false;
            }
            return sentSuccessfully;
        }
        //end DM-3506

        //start DM-4168 by Jorge Perez
        public static bool SendVerifiRequestingEnrollmentEmail(MerchantApp merchant, int productId, string userName, ePortals portal, SubscriptionAction subscriptionAction, Hashtable attachment)
        {
            bool isSend = false;

            //Email Template UnEnrollment & Maintenance template has same template Id# 151 
            int templateId = subscriptionAction == SubscriptionAction.Enrollment ? (int)EmailTemplateTypes.RDREnrollmentTemplate : (int)EmailTemplateTypes.RDRUnEnrollmentTemplate;
            MPSEmailTemplate emailTemplate = DataMPSEmailTemplate.GetTemplate(templateId);

            var turnSubscriptionOn = subscriptionAction != SubscriptionAction.Unenrollment;
            var action = subscriptionAction.GetAttribute<ActionAttribute>().ActionText;

            var from = Constants.CLIENT_SERVICE_EMAIL;
            var to = turnSubscriptionOn ? Constants.VERIFI_ENROLLMENT_EMAIL : Constants.VERIFI_SUPPORT_EMAIL;

            var subject = emailTemplate.Subject;
            var body = emailTemplate.Content;
            Dictionary<string, string> dictTemplate = new Dictionary<string, string>()
                    {
                        {"Action", action},
                        {"MerchantDba", merchant.BusinessDBAName},
                        {"MID", merchant.SettlePlatformMid}
                    };
            Template objT = new Template();
            objT.getTemplateAndFill_FromString(emailTemplate.Subject, dictTemplate, ref subject);
            objT.getTemplateAndFill_FromString(emailTemplate.Content, dictTemplate, ref body);

            ///Changed method to send email because EmailManager doesn't support attachments
            if (attachment != null && attachment.Count > 0)
            {
                var modelPermissions = DataMerchantNotification.GetMerchantNotification(Convert.ToInt32(merchant.ID));
                if (modelPermissions.DisableRDRVerifi)
                {
                    to = !string.IsNullOrEmpty(merchant.NotificationEmails) ? merchant.NotificationEmails : merchant.BusinessEmailAddress;  
                }
                isSend = Email.SendEmail(subject, body, body, from, to, string.Empty, string.Empty, attachment);

            }

            return isSend;
        }

        public static void InsertProductRuleHistoryClick(int merchantID, string userName, ePortals portal, SubscriptionAction subscriptionAction)
        {
            DataRDR.InsertProductRuleHistory(new ProductRuleHistory
            {
                Portal = portal,
                MerchantId = merchantID,
                FilterId = ProductRuleHistoryFilter.Status,
                FieldId = 0,
                FieldName = subscriptionAction.GetAttribute<ActionAttribute>().HistoryFieldName,
                Action = "Click",
                OldValue = "0",
                NewValue = "1",
                UserCreated = userName
            });
        }

        public static Dictionary<string, byte[]> CreateVerifiExcel(MerchantApp merchant, ePortals portal, bool isRuleVisible, int productid, string fileName, string filePath)
        {
            Dictionary<string, byte[]> excelAttach = new Dictionary<string, byte[]>();

            IEnumerable<RDRRules> rules = null;
            if (isRuleVisible)
            {
                rules = DataRDRRules.GetRDRRules(merchant.ID, productid, portal);
            }
            using (var excelPack = new ExcelPackage())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    excelPack.Load(stream);
                }
                int i = 4;

                var wst = excelPack.Workbook.Worksheets[i]; //declared here to show User Data regarding if user has or not saved rules, deleted after unsubscribed process in UI
                for (int j = i; j <= 14; j++)
                {
                    wst = excelPack.Workbook.Worksheets[j];
                    wst.Cells["C4"].Value = merchant.BusinessDBAName;  //Client Name
                    wst.Cells["H9"].Value = merchant.BIN;
                    wst.Cells["I9"].Value = merchant.CAID;
                    wst.Cells["L9"].Value = merchant.BusinessDBAName;
                    wst.Column(8).AutoFit();
                    wst.Column(9).AutoFit();
                    wst.Column(12).AutoFit();
                    wst.Column(13).AutoFit();
                }
                if (isRuleVisible && rules != null)
                {
                    foreach (var rule in rules.GroupBy(rule => rule.RuleId).Select(group => group.First()))
                    {
                        wst = excelPack.Workbook.Worksheets[i]; //duplicated to select again sheet 5
                        i++;
                        //LEFT Table

                        wst.Cells["C6"].Value = rule.RuleName.Trim();

                        int leftcolumn = 10;

                        foreach (RDRRules ruleDetail in rules.Where(x => x.RuleId == rule.RuleId))
                        {
                            wst.Cells[leftcolumn, 2].Value = ruleDetail.AttributeName.Trim(); //Attribute
                            wst.Cells[leftcolumn, 3].Value = ruleDetail.OperatorName.Trim(); //Operator

                            if (ruleDetail.IsDropDown) //validate if the value is IsDropDown
                            {
                                wst.Cells[leftcolumn, 4].Value = ruleDetail.Value.Trim();
                            }
                            else
                            {
                                wst.Cells[leftcolumn, 4].Value = ruleDetail.Value.Trim();
                            }
                            leftcolumn += 5;
                        }
                    }
                }
                byte[] excel = excelPack.GetAsByteArray();
                if (excel != null && excel.Length > 0)
                {
                    excelAttach.Add(fileName, excel);
                }
            }

            return excelAttach;
        } //DM-4074 End
        //end DM-4168        

        //start DM-4305 by Saul
        public static byte[] CreateDraftExcel(int retrievalID, ePortals portal, int productid, string fileName, string filePath)
        {
            Dictionary<string, byte[]> excelAttach = new Dictionary<string, byte[]>();
            IEnumerable<RDRRules> rules = DataRDRRules.GetRDRRules(retrievalID.ToString(), productid, ePortals.AppXP);
            byte[] excel = null;
            using (var excelPack = new ExcelPackage())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    excelPack.Load(stream);
                }
                int i = 4;
                var wst = excelPack.Workbook.Worksheets[i]; 
                if (rules != null && rules.Any())
                {
                    foreach (var rule in rules.GroupBy(rule => rule.RuleId).Select(group => group.First()))
                    {
                        wst = excelPack.Workbook.Worksheets[i]; //duplicated to select again sheet 5
                        i++;
                        wst.Cells["C2"].Value = rule.RuleName.Trim(); //RuleName

                        int leftcolumn = 6;

                        foreach (RDRRules ruleDetail in rules.Where(x => x.RuleId == rule.RuleId))
                        {
                            wst.Cells[leftcolumn, 2].Value = ruleDetail.AttributeName.Trim(); //Attribute
                            wst.Cells[leftcolumn, 3].Value = ruleDetail.OperatorName.Trim(); //Operator
                            wst.Cells[leftcolumn, 4].Value = ruleDetail.Value.Trim(); //Value
                            leftcolumn += 5;
                        }
                    }
                }
                excel = excelPack.GetAsByteArray();
            }
                return excel;
        }
        //end DM-4305

        //start DM-4112 by Jorge Perez
        public static TicketTemplate GetTicketTemplateByName(string templateName, TimeZones usrTimeZone)
        {
            IList<TicketTemplate> list = DataAccess.DataTicketDao.GetTicketTemplates(null, usrTimeZone);

            if (list.Count > 0)
            {
                return list.FirstOrDefault(t => t.TicketTemplateName == templateName);
            }

            return null;
        }
        //end DM-4112 by Jorge Perez

        //DM-4229
        public static byte[] GetRDRTerms(string filePath)
        {
            byte[] file;
            try
            {
                file = System.IO.File.ReadAllBytes(filePath);
            }
            catch
            {
                file = null;
            }
            return file;
        }
        //DM-4229 End
        public static byte[] CreateExcelPackage(string filePath, Dictionary<int,Dictionary<string,string>> keyValuePairs)
        {
            byte[] file;
            try
            {
                using (var excelPack = new ExcelPackage())
                {
                    using (var stream = File.OpenRead(filePath))
                    {
                        excelPack.Load(stream);
                    }

                    foreach (var currentSheet in keyValuePairs)
                    {
                        var wst = excelPack.Workbook.Worksheets[currentSheet.Key];
                        foreach (KeyValuePair<string, string> currentInfo in currentSheet.Value)
                        { 
                            wst.Cells[currentInfo.Key.ToString()].Value = currentInfo.Value;
                        }

                    }
                    file = excelPack.GetAsByteArray();

                }

            }
            catch (Exception ex)
            {
                file = null;
            }

            return file;
        }
    }
}
