using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Common;
using Paysafe.Zeus3DE.Data;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Core
{
    public interface IDAL
    {
        void Connect(string connectionString);
        //void Insert();
        //void Update();
        //void Delete();
    }

    public abstract class DAL : IDAL
    {
        private static string _connectionString;
        public static string ConnectionString { get { return (_connectionString == null) ? "PrimusPayments" : _connectionString; } set { _connectionString = value; } }


        [ThreadStatic]
        private static Zeus3DEContext _threadDbContext;
        public static Zeus3DEContext DBContext
        {
            get
            {
                if (_threadDbContext == null)
                {
                    _threadDbContext = new Zeus3DEContext(ConnectionString);
                    _threadDbContext.Configuration.LazyLoadingEnabled = false;
                    _threadDbContext.Configuration.AutoDetectChangesEnabled = false;
                    _threadDbContext.Database.CommandTimeout = 0;
                }
                return _threadDbContext;
            }
        }

        [ThreadStatic]
        private static Database _threadPP;
        public static Database pp { get { return (_threadPP == null) ? _threadPP = DBContext.Database : _threadPP; } }

        public virtual void Connect(string connectionString) { _connectionString = connectionString; }
        //public virtual void Insert() { _threadDbContext.Entry(this); }
        //public virtual void Update() { _threadDbContext.SaveChanges(this); }
        //public virtual void Delete() { _threadDbContext.del(this); }       
    }

    public class Zeus3DEContext : DbContext
    {
        public Zeus3DEContext() { }
        public Zeus3DEContext(string connectionString) : base(connectionString) { }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {            
            modelBuilder.Entity<Zeus3DEResponse>().Property(x => x.ResponseID).HasColumnName("3DEResponseID");
            modelBuilder.Entity<Zeus3DEResponse>().Property(x => x.ResponseMessage).HasColumnName("3DEResponseMessage");
            modelBuilder.Entity<Zeus3DEResponse>().Property(x => x.ResponseStatusCode).HasColumnName("3DEResponseStatusCode");
            modelBuilder.Entity<Zeus3DEResponse>().Property(x => x.RequestID).HasColumnName("3DERequestID");
            modelBuilder.Entity<Zeus3DEResponse>().ToTable("3DEResponse");

            modelBuilder.Entity<Zeus3DERequest>().Property(x => x.RequestID).HasColumnName("3DERequestID");
            modelBuilder.Entity<Zeus3DERequest>().Property(x => x.RequestMessage).HasColumnName("3DERequestMessage");
            modelBuilder.Entity<Zeus3DERequest>().Property(x => x.RequestStatusCode).HasColumnName("3DERequestStatusCode");
            modelBuilder.Entity<Zeus3DERequest>().Property(x => x.MultiLinkDecisionId).HasColumnName("3DEMultiLinkDecisionID");
            modelBuilder.Entity<Zeus3DERequest>().ToTable("3DERequest");

            modelBuilder.Entity<Zeus3DEVendorResponse>().Property(x => x.VendorResponseID).HasColumnName("3DEVendorResponseID");
            modelBuilder.Entity<Zeus3DEVendorResponse>().Property(x => x.ResponseID).HasColumnName("3DEResponseID");
            modelBuilder.Entity<Zeus3DEVendorResponse>().Property(x => x.VendorID).HasColumnName("3DEVendorID");
            modelBuilder.Entity<Zeus3DEVendorResponse>().Property(x => x.VendorResponseStatusID).HasColumnName("3DEVendorResponseStatusID");
            modelBuilder.Entity<Zeus3DEVendorResponse>().ToTable("3DEVendorResponse");

            modelBuilder.Entity<Zeus3DEVendorReport>().Property(x => x.VendorReportID).HasColumnName("3DEVendorReportID");
            modelBuilder.Entity<Zeus3DEVendorReport>().Property(x => x.VendorResponseID).HasColumnName("3DEVendorResponseID");
            modelBuilder.Entity<Zeus3DEVendorReport>().ToTable("3DEVendorReport");

            //modelBuilder.Entity<ZeusMerchantApp>().Property(x => x.UID).HasColumnName("UID");
            //modelBuilder.Entity<ZeusMerchantApp>().Property(x => x.ID).HasColumnName("ID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //modelBuilder.Entity<ZeusMerchantApp>().Ignore(x => x.ID);
            //modelBuilder.Entity<ZeusMerchantApp>().Property(p => p.ID).HasDatabaseGeneratedOption((DatabaseGeneratedOption.Identity));
            modelBuilder.Entity<ZeusMerchantApp>().HasKey<int>(x => x.ID); 
            //modelBuilder.Entity<ZeusMerchantApp>().Ignore(x => x.UserUpdated);
            modelBuilder.Entity<ZeusMerchantApp>().ToTable("MerchantApps");
            
            modelBuilder.Entity<Document>().ToTable("MDoc");
            modelBuilder.Entity<ZeusRoleDocument>().ToTable("RoleDocuments");
            modelBuilder.Entity<ZeusStatusHistory>().ToTable("MerchantStatusHistory");

            modelBuilder.Entity<Zeus3DECaseNote>().Property(x => x.CaseNoteID).HasColumnName("3DECaseNoteID");
            modelBuilder.Entity<Zeus3DECaseNote>().ToTable("3DECaseNote");

            modelBuilder.Entity<ZeusMerchantCheckList>().ToTable("UWMerchantCheckList");
            modelBuilder.Entity<ZeusMerchantUWNotes>().ToTable("MerchantUWNotes");

            modelBuilder.Entity<Zeus3DECaseAction>().Property(x => x.CaseActionID).HasColumnName("3DECaseActionID");
            modelBuilder.Entity<Zeus3DECaseAction>().ToTable("3DECaseAction");

            modelBuilder.Entity<Document>().Ignore(x => x.SourceID);
            modelBuilder.Entity<Document>().Ignore(x => x.FileBytes);
            modelBuilder.Entity<Document>().Ignore(x => x.FileName);
            modelBuilder.Entity<Document>().Ignore(x => x.DeclaredMimeType);
            
            base.OnModelCreating(modelBuilder);
        }
    }
}
