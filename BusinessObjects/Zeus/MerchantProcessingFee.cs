using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Zeus
{
    public class MerchantProcessingFee
    {
        //Please watch while you change the name of the proerty in this file. 
        //These names are tightly coupled to the webutilMerchantProcessingfee and MerchantCardFee
        //If you are adding or renaming these properties please ensure you change at all the places,
        //starting from databse column to the control on the front end.

        public MerchantCardFee VISACredit { get; set; }
        public MerchantCardFee VISADebit { get; set; }
        public MerchantCardFee VISAElectronDebit { get; set; }
        public MerchantCardFee MasterCardCredit { get; set; }
        public MerchantCardFee MasterCardDebit { get; set; }
        public MerchantCardFee MaestroDebit { get; set; }
        public MerchantCardFee AmexCredit { get; set; }
        public MerchantCardFee AmexDebit { get; set; }
        public MerchantCardFee AmexOPCredit { get; set; }
        public MerchantCardFee AmexOPDebit { get; set; }
        public MerchantCardFee AmexOBCredit { get; set; }
        public MerchantCardFee AmexOBDebit { get; set; }
        public MerchantCardFee DiscoverCredit { get; set; }
        public MerchantCardFee DiscoverDebit { get; set; }
        public MerchantCardFee DinersClubCredit { get; set; }
        public MerchantCardFee JCBCredit { get; set; }

        public MerchantProcessingFee(int zid)
        {
            VISACredit = new MerchantCardFee();
            VISACredit.AccountTypeID = 1;
            VISACredit.CardTypeID = 306;
            VISACredit.ZID = zid;

            VISADebit = new MerchantCardFee();
            VISADebit.AccountTypeID = 2;
            VISADebit.CardTypeID = 306;
            VISADebit.ZID = zid;

            VISAElectronDebit = new MerchantCardFee();
            VISAElectronDebit.AccountTypeID = 2;
            VISAElectronDebit.CardTypeID = 311;
            VISAElectronDebit.ZID = zid;

            MasterCardCredit = new MerchantCardFee();
            MasterCardCredit.AccountTypeID = 1;
            MasterCardCredit.CardTypeID = 305;
            MasterCardCredit.ZID = zid;

            MasterCardDebit = new MerchantCardFee();
            MasterCardDebit.AccountTypeID = 2;
            MasterCardDebit.CardTypeID = 305;
            MasterCardDebit.ZID = zid;

            MaestroDebit = new MerchantCardFee();
            MaestroDebit.AccountTypeID = 2;
            MaestroDebit.CardTypeID = 312;
            MaestroDebit.ZID = zid;

            AmexCredit = new MerchantCardFee();
            AmexCredit.AccountTypeID = 1;
            AmexCredit.CardTypeID = 307;
            AmexCredit.ZID = zid;

            AmexDebit = new MerchantCardFee();
            AmexDebit.AccountTypeID = 2;
            AmexDebit.CardTypeID = 307;
            AmexDebit.ZID = zid;

            AmexOPCredit = new MerchantCardFee();
            AmexOPCredit.AccountTypeID = 1;
            AmexOPCredit.CardTypeID = 313;
            AmexOPCredit.ZID = zid;

            AmexOPDebit = new MerchantCardFee();
            AmexOPDebit.AccountTypeID = 2;
            AmexOPDebit.CardTypeID = 313;
            AmexOPDebit.ZID = zid;

            AmexOBCredit = new MerchantCardFee();
            AmexOBCredit.AccountTypeID = 1;
            AmexOBCredit.CardTypeID = 314;
            AmexOBCredit.ZID = zid;

            AmexOBDebit = new MerchantCardFee();
            AmexOBDebit.AccountTypeID = 2;
            AmexOBDebit.CardTypeID = 314;
            AmexOBDebit.ZID = zid;

            DiscoverCredit = new MerchantCardFee();
            DiscoverCredit.AccountTypeID = 1;
            DiscoverCredit.CardTypeID = 302;
            DiscoverCredit.ZID = zid;

            DiscoverDebit = new MerchantCardFee();
            DiscoverDebit.AccountTypeID = 2;
            DiscoverDebit.CardTypeID = 302;
            DiscoverDebit.ZID = zid;

            DinersClubCredit = new MerchantCardFee();
            DinersClubCredit.AccountTypeID = 1;
            DinersClubCredit.CardTypeID = 310;
            DinersClubCredit.ZID = zid;

            JCBCredit = new MerchantCardFee();
            JCBCredit.AccountTypeID = 1;
            JCBCredit.CardTypeID = 309;
            JCBCredit.ZID = zid;
        }

       
        public MerchantCardFee FindMerchantCardFeeByName(string Name)
        {
            MerchantCardFee merchantcardfee = new MerchantCardFee();
            switch (Name)
            {
                case "VISACredit":
                    merchantcardfee = this.VISACredit;
                    break;
                case "VISADebit":
                    merchantcardfee = this.VISADebit;
                    break;
                case "VISAElectronDebit":
                    merchantcardfee = this.VISAElectronDebit;
                    break;
                case "MasterCardCredit":
                    merchantcardfee = this.MasterCardCredit;
                    break;
                case "MasterCardDebit":
                    merchantcardfee = this.MasterCardDebit;
                    break;
                case "MaestroDebit":
                    merchantcardfee = this.MaestroDebit;
                    break;
                case "AmexCredit":
                    merchantcardfee = this.AmexCredit;
                    break;
                case "AmexDebit":
                    merchantcardfee = this.AmexDebit;
                    break;
                case "AmexOPCredit":
                    merchantcardfee = this.AmexOPCredit;
                    break;
                case "AmexOPDebit":
                    merchantcardfee = this.AmexOPDebit;
                    break;
                case "AmexOBCredit":
                    merchantcardfee = this.AmexOBCredit;
                    break;
                case "AmexOBDebit":
                    merchantcardfee = this.AmexOBDebit;
                    break;
                case "DiscoverCredit":
                    merchantcardfee = this.DiscoverCredit;
                    break;
                case "DiscoverDebit":
                    merchantcardfee = this.DiscoverDebit;
                    break;
                case "DinersClubCredit":
                    merchantcardfee = this.DinersClubCredit;
                    break;
                case "JCBCredit":
                    merchantcardfee = this.JCBCredit;
                    break;

            }

            return merchantcardfee;
        }
    }
}
