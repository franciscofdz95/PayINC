using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataProduct
    {
        public static int InsertProduct(
                            string name,
                            string description,
                            string marketingContent,
                            bool isActive,
                            bool isProductOptInEnabled,
                            bool isVisibleOnPrivateLabel,
                            bool isVisibleOnZeus,
                            bool isVisibleOnMerchantPortal,
                            bool isVisibleOnAgentPortal,
                            bool isVisibleOnPaymentXP,
                            bool isVisibleOnApplicationXP,
                            bool isMeritusProduct,
                            bool isOptimalProduct,
                            int userID,
                            int productCategoryID,
                            bool CreateTicket)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertProduct";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@MarketingContent", marketingContent);
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                cmd.Parameters.AddWithValue("@IsProductOptInEnabled", isProductOptInEnabled);
                cmd.Parameters.AddWithValue("@IsVisibleOnPrivateLabel", isVisibleOnPrivateLabel);
                cmd.Parameters.AddWithValue("@IsVisibleOnZeus", isVisibleOnZeus);
                cmd.Parameters.AddWithValue("@IsVisibleOnMerchantPortal", isVisibleOnMerchantPortal);
                cmd.Parameters.AddWithValue("@IsVisibleOnAgentPortal", isVisibleOnAgentPortal);
                cmd.Parameters.AddWithValue("@IsVisibleOnPaymentXP", isVisibleOnPaymentXP);
                cmd.Parameters.AddWithValue("@IsVisibleOnApplicationXP", isVisibleOnApplicationXP);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@MeritusProduct", isMeritusProduct);
                cmd.Parameters.AddWithValue("@OptimalProduct", isOptimalProduct);
                cmd.Parameters.AddWithValue("@ProductCategoryID", productCategoryID);
                cmd.Parameters.AddWithValue("@CreateTicket",CreateTicket);

                return int.Parse(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
            }
        }

        public static void UpdateProduct(
                            int productID,
                            string name,
                            string description,
                            string marketingContent,
                            bool isActive,
                            bool isProductOptInEnabled,
                            bool isVisibleOnPrivateLabel,
                            bool isVisibleOnZeus,
                            bool isVisibleOnMerchantPortal,
                            bool isVisibleOnAgentPortal,
                            bool isVisibleOnPaymentXP,
                            bool isVisibleOnApplicationXP,
                            bool isMeritusProduct,
                            bool isOptimalProduct,
                            int userID,
                            int productCategoryID,
                            bool CreateTicket)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateProduct";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProductID", productID);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@MarketingContent", marketingContent);
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                cmd.Parameters.AddWithValue("@IsProductOptInEnabled", isProductOptInEnabled);
                cmd.Parameters.AddWithValue("@IsVisibleOnPrivateLabel", isVisibleOnPrivateLabel);
                cmd.Parameters.AddWithValue("@IsVisibleOnZeus", isVisibleOnZeus);
                cmd.Parameters.AddWithValue("@IsVisibleOnMerchantPortal", isVisibleOnMerchantPortal);
                cmd.Parameters.AddWithValue("@IsVisibleOnAgentPortal", isVisibleOnAgentPortal);
                cmd.Parameters.AddWithValue("@IsVisibleOnPaymentXP", isVisibleOnPaymentXP);
                cmd.Parameters.AddWithValue("@IsVisibleOnApplicationXP", isVisibleOnApplicationXP);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@MeritusProduct", isMeritusProduct);
                cmd.Parameters.AddWithValue("@OptimalProduct", isOptimalProduct);
                cmd.Parameters.AddWithValue("@ProductCategoryID", productCategoryID);
                cmd.Parameters.AddWithValue("@CreateTicket", CreateTicket);

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        /// <summary>
        /// Calls GetProductList and searches Product by Key
        /// </summary>
        /// <param name="ma"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool HasProduct(MerchantApp ma, string key)
        {
            if (String.IsNullOrWhiteSpace(key)) { return false; }

            List<Subscription> subscriptionList = GetMerchantCurrentProductSubscriptionList(int.Parse(ma.ID));
            if (subscriptionList != null)
            {
                Subscription subscription = subscriptionList.FirstOrDefault<Subscription>(x => x.Product.Key == key);
                if (subscription != null)
                {
                    return subscription.IsActive;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns Product List
        /// </summary>
        /// <returns></returns>
        public static List<Product> GetProductList(bool excludeNonOptinProducts = false, MerchantBrand brand = MerchantBrand.Meritus)
        {
            List<Product> productList = new List<Product>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectProduct";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MerchantBrandID", (int)brand);

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (reader.Read())
                    {
                        //if we don't want to include products that a merchant cannot opt-in to (e.g. Meritus is a product)
                        if (excludeNonOptinProducts && !DataLayer.Field2Bool(reader["IsProductOptInEnabled"])) { continue; }

                        productList.Add(new Product()
                        {
                            ProductId = DataLayer.Field2Int(reader["ProductId"]),
                            Name = DataLayer.Field2Str(reader["Name"]),
                            Key = DataLayer.Field2Str(reader["Key"]),
                            Description = DataLayer.Field2Str(reader["Description"]),
                            MarketingContent = DataLayer.Field2Str(reader["MarketingContent"]),
                            IsProductOptInEnabled = DataLayer.Field2Bool(reader["IsProductOptInEnabled"]),
                            IsVisibleOnPrivateLabel = DataLayer.Field2Bool(reader["IsVisibleOnPrivateLabel"]),
                            IsActive = DataLayer.Field2Bool(reader["IsActive"]),
                            DateCreated = DataLayer.Field2Date(reader["DateCreated"]),
                            DateUpdated = DataLayer.Field2Date(reader["DateUpdated"]),
                            Category = (ProductCategory)DataLayer.Field2Int(reader["ProductCategoryID"]),
                            CreateTicket = DataLayer.Field2Bool(reader["CreateTicket"]),
                            CreateNoteOnSubscribe = DataLayer.Field2Bool(reader["CreateNoteOnSubscribe"]),  //PXP-2590
                            CreateNoteOnUnsubscribe = DataLayer.Field2Bool(reader["CreateNoteOnUnsubscribe"]),  //PXP-2590
                            Contract = (reader["ContractID"] != DBNull.Value) ? new Contract()
                            {
                                ContractId = DataLayer.Field2Int(reader["ContractId"]),
                                Name = DataLayer.Field2Str(reader["ContractName"]),
                                PhysicalFilePath = DataLayer.Field2Str(reader["ContractPhysicalFilePath"]),
                                //Url = new Uri(DataLayer.Field2Str(reader["ContractUrl"]), UriKind.Absolute),
                                Url = new Uri(DataLayer.Field2Str(reader["ContractUrl"]), UriKind.RelativeOrAbsolute),
                                DateCreated = DataLayer.Field2Date(reader["ContractDateCreated"])
                            } : null
                        });
                    }

                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            Product product = productList.FirstOrDefault<Product>(x => x.ProductId == DataLayer.Field2Int(reader["ProductID"]));

                            if (product != null)
                            {
                                switch (DataLayer.Field2Int(reader["PortalID"]))
                                {
                                    case Constants.ZEUS_PORTAL:
                                        product.IsVisibleOnZeus = DataLayer.Field2Bool(reader["IsVisible"]);
                                        break;

                                    case Constants.MERCHANT_PORTAL:
                                        product.IsVisibleOnMerchantPortal = DataLayer.Field2Bool(reader["IsVisible"]);
                                        break;

                                    case Constants.AGENT_PORTAL:
                                        product.IsVisibleOnAgentPortal = DataLayer.Field2Bool(reader["IsVisible"]);
                                        break;

                                    case Constants.PAYMENTXP_PORTAL:
                                        product.IsVisibleOnPaymentXP = DataLayer.Field2Bool(reader["IsVisible"]);
                                        break;
                                    case Constants.APPLICATIONXP_PORTAL:
                                        product.IsVisibleOnApplicationXP = DataLayer.Field2Bool(reader["IsVisible"]);
                                        break;
                                }
                            }
                        }
                    }

                    reader.Close();
                }

                return (productList.Count > 0) ? productList : null;
            }
        }

        /// <summary>
        /// Returns Product List and the Agent's Fees
        /// BusinessRule: Use SuggestedMerchantCost if MerchantCost is null
        /// </summary>
        /// <returns></returns>
        public static List<Product> GetAgentProductList(Guid agentUID, int merchantID = int.MinValue, bool excludeMeritus = false, MerchantBrand brand = MerchantBrand.Meritus)
        {
            List<Product> productList = GetProductList(excludeMeritus, brand);

            if (productList == null)
                return null;

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectProductFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AgentUID", agentUID.ToString()));
                if (merchantID != int.MinValue)
                {
                    cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                }

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (reader.Read())
                    {
                        Product match = productList.FirstOrDefault<Product>(x => x.ProductId == DataLayer.Field2Int(reader["ProductID"]));

                        if (match != null)
                        {
                            if (productList.First<Product>(x => x.ProductId == DataLayer.Field2Int(reader["ProductID"])).FeeList == null)
                            {
                                productList.First<Product>(x => x.ProductId == DataLayer.Field2Int(reader["ProductID"])).FeeList = new List<Fee>();
                            }

                            productList.First<Product>(x => x.ProductId == DataLayer.Field2Int(reader["ProductID"])).FeeList.Add(new Fee()
                            {
                                FeeId = DataLayer.Field2Int(reader["ID"]),
                                Name = DataLayer.Field2Str(reader["FeeName"]),
                                AgentBuyRate = DataLayer.Field2Dec(reader["AgentBuyRate"]),
                                MerchantCost = (reader["MerchantCost"] != DBNull.Value) ? DataLayer.Field2Dec(reader["MerchantCost"]) : DataLayer.Field2Dec(reader["SuggestedMerchantCost"]),
                                SuggestedMerchantCost = DataLayer.Field2Dec(reader["SuggestedMerchantCost"]),
                                IsVisible = DataLayer.Field2Bool(reader["IsVisible"])
                            });
                        }
                    }
                }

                return (productList.Count > 0) ? productList : null;
            }
        }

        public static void UpdateAgentFee(Guid agentUID, int feeID, decimal merchantCost, int merchantID = int.MinValue)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateAgentMerchantCost";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AgentUID", agentUID.ToString()));
                cmd.Parameters.Add(new SqlParameter("@ReportItemID", feeID));
                cmd.Parameters.Add(new SqlParameter("@MerchantCost", merchantCost));
                if (merchantID != int.MinValue)
                {
                    cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                }

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void UpdatePaymentTokenOnSubscription(int merchantID)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_AU_UpdatePaymentTokenOnSubscribe";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID",merchantID));
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            
        }

        /// <summary>
        /// Gets the History of Subscriptions
        /// </summary>
        /// <param name="merchantID"></param>
        /// <returns></returns>
        public static List<Subscription> GetMerchantProductSubscriptionList(int merchantID)
        {
            List<Subscription> subscriptionList = new List<Subscription>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SearchProductSubscriptions";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (reader.Read())
                    {
                        subscriptionList.Add(new Subscription()
                        {
                            Product = new Product()
                            {
                                ProductId = DataLayer.Field2Int(reader["ProductID"]),
                                Name = DataLayer.Field2Str(reader["ProductName"]),
                                Description = DataLayer.Field2Str(reader["ProductDescription"])
                            },
                            IsActive = DataLayer.Field2Bool(reader["IsActive"]),
                            UserCreated = new User()
                            {
                                UserID = DataLayer.Field2Str(reader["UserID"]),
                                FirstName = DataLayer.Field2Str(reader["FirstName"]),
                                LastName = DataLayer.Field2Str(reader["LastName"]),
                            },
                            DateCreated = DataLayer.Field2Date(reader["DateCreated"])
                        });
                    }
                }

                return (subscriptionList.Count > 0) ? subscriptionList : null;
            }
        }

        /// <summary>
        /// Gets current Subscriptions and their Status
        /// i.e. each product with it's current subscription status
        /// </summary>
        /// <param name="merchantID"></param>
        /// <returns></returns>
        public static List<Subscription> GetMerchantCurrentProductSubscriptionList(int merchantID)
        {
            List<Subscription> subscriptionList = new List<Subscription>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectMerchantCurrentSubscriptionStatus";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (reader.Read())
                    {
                        subscriptionList.Add(new Subscription()
                        {
                            Product = new Product()
                            {
                                ProductId = DataLayer.Field2Int(reader["ProductID"]),
                                Name = DataLayer.Field2Str(reader["ProductName"]),
                                Category = (ProductCategory)DataLayer.Field2Int(reader["ProductCategoryID"]),
                                IsActive = DataLayer.Field2Bool(reader["IsActive"]),
                                CreateTicket = DataLayer.Field2Bool(reader["CreateTicket"]),
                                CreateNoteOnSubscribe = DataLayer.Field2Bool(reader["CreateNoteOnSubscribe"]),  //PXP-2959
                                CreateNoteOnUnsubscribe = DataLayer.Field2Bool(reader["CreateNoteOnUnsubscribe"])
                            },
                            IsActive = DataLayer.Field2Bool(reader["IsActive"]),
                            DateCreated = DataLayer.Field2Date(reader["DateCreated"])
                        });
                    }
                }

                return (subscriptionList.Count > 0) ? subscriptionList : null;
            }
        }

        public static Subscription GetMerchantCurrentProductSubscription(int merchantID, string productKey)
        {
            Subscription subscription = null;

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectMerchantCurrentSubscriptionStatus";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@Key", productKey));

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    if (reader.Read())
                    {
                        subscription = (new Subscription()
                        {
                            Product = new Product()
                            {
                                ProductId = DataLayer.Field2Int(reader["ProductID"]),
                                Name = DataLayer.Field2Str(reader["ProductName"]),
                            },
                            IsActive = DataLayer.Field2Bool(reader["IsActive"]),
                            DateCreated = DataLayer.Field2Date(reader["DateCreated"])
                        });
                    }
                }

                return subscription;
            }
        }

        public static int InsertMerchantProductSubscription(int productID, int merchantID, bool isActive, int portalID, int userCreated)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertProductSubscription";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@ProductID", productID));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
                cmd.Parameters.Add(new SqlParameter("@IsActive", isActive));
                cmd.Parameters.Add(new SqlParameter("@PortalCreated", portalID));
                cmd.Parameters.Add(new SqlParameter("@UserCreated", userCreated));

                return int.Parse(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
            }
        }

        public static void InsertMerchantProductFeesPaymentXP(
                                            Guid merchantAppsUID,
                                            decimal gatewaySetupFee,
                                            decimal gatewayMonthlyFee,
                                            decimal gatewayTransFee)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantPaymentXPFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", merchantAppsUID));
                cmd.Parameters.Add(new SqlParameter("@GatewaySetupFee", gatewaySetupFee));
                cmd.Parameters.Add(new SqlParameter("@GatewayMonthlyFee", gatewayMonthlyFee));
                cmd.Parameters.Add(new SqlParameter("@GatewayTransFee", gatewayTransFee));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void InsertMerchantProductFeesFraudXP(
                                            Guid merchantAppsUID,
                                            decimal fraudXPSetupFee,
                                            decimal fraudXPMonthlyFee,
                                            decimal fraudXPTransFee)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantFraudXPFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", merchantAppsUID));
                cmd.Parameters.Add(new SqlParameter("@FraudXPSetupFee", fraudXPSetupFee));
                cmd.Parameters.Add(new SqlParameter("@FraudXPMonthlyFee", fraudXPMonthlyFee));
                cmd.Parameters.Add(new SqlParameter("@FraudXPTransFee", fraudXPTransFee));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void InsertMerchantProductFeesCBMS(
                                            Guid merchantAppsUID,
                                            decimal cbmsSetupFee,
                                            decimal cbmsMonthly1,
                                            decimal cbmsMonthly2)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantCBMSFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", merchantAppsUID));
                cmd.Parameters.Add(new SqlParameter("@CBMSSetupFee", cbmsSetupFee));
                cmd.Parameters.Add(new SqlParameter("@CBMSMonthly1", cbmsMonthly1));
                cmd.Parameters.Add(new SqlParameter("@CBMSMonthly2", cbmsMonthly2));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void InsertMerchantProductFeesCBMSPlus(Guid merchantAppsUID, decimal cbmsPlusAlertFee)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantCBMSPlusFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", merchantAppsUID));
                cmd.Parameters.Add(new SqlParameter("@cbmsPlusAlertFee", cbmsPlusAlertFee));


                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void InsertMerchantProductFeesApriva(
                                            Guid merchantAppsUID,
                                            decimal aprSetupFee,
                                            decimal aprMonthly,
                                            decimal aprTransFee)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantAprivaFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", merchantAppsUID));
                cmd.Parameters.Add(new SqlParameter("@AprivaSetupFee", aprSetupFee));
                cmd.Parameters.Add(new SqlParameter("@AprivaMonthly", aprMonthly));
                cmd.Parameters.Add(new SqlParameter("@AprivaTransFee", aprTransFee));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void InsertMerchantProductFeesACHGuard(string merchantID,
                                            decimal agTransFee,
                                            decimal agSetupFee,
                                            decimal agMonthly
                                            )
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantACHGuardFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(merchantID)));
                cmd.Parameters.Add(new SqlParameter("@ACHGuardSetupFee", agSetupFee));
                cmd.Parameters.Add(new SqlParameter("@ACHGuardMonthly", agMonthly));
                cmd.Parameters.Add(new SqlParameter("@ACHGuardTransFee", agTransFee));

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static void InsertMerchantProductFeesUpdateXP(string merchantID,
                                            decimal auMonthly,
                                            decimal auSetupFee,
                                            decimal auTransFee,
                                            decimal auTransFeePercent
                                            )
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMerchantUpdateXPFees";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MerchantID", DataLayer.Int2Field(merchantID));
                cmd.Parameters.AddWithValue("@AUSetupFee", auSetupFee);
                cmd.Parameters.AddWithValue("@AUMonthly", auMonthly);
                cmd.Parameters.AddWithValue("@AUTransFee", auTransFee);
                cmd.Parameters.AddWithValue("@AUTransFeePercent", auTransFeePercent);

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }


        public static void UpdateAllMerchantsFee(Guid agentUID, int feeID, decimal merchantCost)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_UpdateAll_AgentMerchantCost";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AgentUID", agentUID.ToString());
                cmd.Parameters.AddWithValue("@ReportItemID", feeID);
                cmd.Parameters.AddWithValue("@MerchantCost", merchantCost);

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }

        public static Product GetProductConfiguration(int productID)
        {
            Product product = null;

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectProductConfig";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProductID", productID);

                using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (rdr.Read())
                    {
                        product = FillProduct(rdr);
                    }

                    rdr.Close();
                }
            }

            return product;
        }

        public static List<Product> GetAllProducts(bool excludeNonOptinProducts = false)
        {
            List<Product> products = new List<Product>();

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectProductConfig";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ExcludeNonProductOptIn", excludeNonOptinProducts);

                using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    while (rdr.Read())
                    {
                        Product product = FillProduct(rdr);
                        products.Add(product);
                    }

                    rdr.Close();
                }
            }

            return products;
        }

        private static Product FillProduct(SqlDataReader rdr)
        {
            Product product = new Product()
            {
                ProductId = DataLayer.Field2Int(rdr["ProductId"]),
                Name = DataLayer.Field2Str(rdr["Name"]),
                Key = DataLayer.Field2Str(rdr["Key"]),
                Description = DataLayer.Field2Str(rdr["Description"]),
                MarketingContent = DataLayer.Field2Str(rdr["MarketingContent"]),
                IsProductOptInEnabled = DataLayer.Field2Bool(rdr["IsProductOptInEnabled"]),
                IsVisibleOnPrivateLabel = DataLayer.Field2Bool(rdr["IsVisibleOnPrivateLabel"]),
                IsActive = DataLayer.Field2Bool(rdr["IsActive"]),
                DateCreated = DataLayer.Field2Date(rdr["DateCreated"]),
                DateUpdated = DataLayer.Field2Date(rdr["DateUpdated"]),
                IsMeritusProduct = DataLayer.Field2Bool(rdr["MeritusProduct"]),
                IsOptimalProduct = DataLayer.Field2Bool(rdr["OptimalProduct"]),
                IsVisibleOnAgentPortal = DataLayer.Field2Bool(rdr["ApexVisible"]),
                IsVisibleOnMerchantPortal = DataLayer.Field2Bool(rdr["InsightVisible"]),
                IsVisibleOnPaymentXP = DataLayer.Field2Bool(rdr["PaymentXP"]),
                IsVisibleOnApplicationXP = DataLayer.Field2Bool(rdr["ApplicationXP"]),
                IsVisibleOnZeus = DataLayer.Field2Bool(rdr["ZeusVisible"]),
                Category = (ProductCategory)DataLayer.Field2Int(rdr["ProductCategoryID"]),
                CreateTicket = DataLayer.Field2Bool(rdr["CreateTicket"]),

                Contract = (rdr["ContractID"] != DBNull.Value) ? new Contract()
                {
                    ContractId = DataLayer.Field2Int(rdr["ContractId"]),
                    Name = DataLayer.Field2Str(rdr["ContractName"]),
                    PhysicalFilePath = DataLayer.Field2Str(rdr["ContractPhysicalFilePath"]),
                    //Url = new Uri(DataLayer.Field2Str(reader["ContractUrl"]), UriKind.Absolute),
                    Url = new Uri(DataLayer.Field2Str(rdr["ContractUrl"]), UriKind.RelativeOrAbsolute),
                    DateCreated = DataLayer.Field2Date(rdr["ContractDateCreated"])
                } : null
            };

            return product;
        }

        public static DataTable GetAllCategories(bool excludeNonOptinProducts = false)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_SelectProductCategories";
                cmd.CommandType = CommandType.StoredProcedure;
                DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

                if (ds != null && ds.Tables[0] != null)
                {
                    dt = ds.Tables[0];
                }
            }
            return dt;
        }

        public static bool RDRIsVisible(int portalId)
        {
            Product product = null;

            product = GetProductConfiguration((int)ProductTypes.RDR);

            if (product != null && product.IsVisibleOnPortal(portalId) && product.IsActive)
            {
                return true;
            }
            return false;
        }
    }
}
