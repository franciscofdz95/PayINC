using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.GroupFields;
using Meritus.Logging;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Equipment
{
    public class EquipmentRepository : AppFieldRepository, IEquipmentRepository
    {
        public EquipmentRepository()
        {

        }

        public EquipmentRepository(ILogging log)
        {
            this._Log = log;
        }

        public void SaveEquipment(AppEquipment equipment)
        {
            try
            {
                this._Log.InfoFormat("Saving App Equipment [AppID={0}]......", equipment.ApplicationID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertAppGroupField", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", equipment.ApplicationID);
                    cmd.Parameters.AddWithValue("@TemplateGroupField", equipment.GetEquipmentsTable());
                    cmd.Parameters.AddWithValue("@UserModified", equipment.ApplicationID);

                    //execute insert
                    cmd.ExecuteNonQuery();

                    this._Log.InfoFormat("Application Equipment [AppID={0}] saved.", equipment.ApplicationID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in EquipmentRepository.EquipmentRepository while saving Application Equipment {0}: {1}", equipment.ApplicationID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentException(string.Format("Failed to save Application Equipment [ID={0}].", equipment.ApplicationID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in EquipmentRepository.EquipmentRepository while saving Application Equipment [AppID={0}]: {1}", equipment.ApplicationID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentException(string.Format("Failed to save Application Equipment [AppID={0}].", equipment.ApplicationID));
            }
        }

        public AppEquipment GetEquipment(Application app)
        {
            AppEquipment equipment = null;

            try
            {
                this._Log.InfoFormat("Retrieving Application Equipment [AppID={0}] from the database......", app.ApplicationID);

                Dictionary<string, AppField> diGF = GetAppFields(eGroups.Equipment, app.BankApplication)
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

                equipment = new AppEquipment(diGF);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectAppGroupFieldEquipment", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", app.ApplicationID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Application Equipment [AppID={0}]......", app.ApplicationID);

                            FillEquipment(rdr, equipment);

                            this._Log.InfoFormat("Application Equipment [AppID={0}] retrieved.", app.ApplicationID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Application Equipment [AppID={0}] does not exist.", app.ApplicationID);
                        }

                        rdr.Close();
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in EquipmentRepository.GetEquipment while retrieving Application Equipment {0}: {1}", app.ApplicationID, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentException(string.Format("Failed to retrieve Application Equipment [AppID={0}] from database.", app.ApplicationID));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in EquipmentRepository.GetEquipment while retrieving Application Equipment {0}: {1}", app.ApplicationID, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentException(string.Format("Failed to retrieve Application Equipment [AppID={0}].", app.ApplicationID));
            }

            return equipment;
        }

        public AppEquipment GetBankEquipment(BankApplication bankApp)
        {
            AppEquipment equipment = null;

            try
            {
                this._Log.InfoFormat("Retrieving Bank App Equipment [{0}] from the database......", bankApp);

                Dictionary<string, AppField> diGF = GetAppFields(eGroups.Equipment, bankApp)
                    .GroupBy(g => g.FieldPropertyName)
                    .ToDictionary(p => p.Key, p => p.First());

                equipment = new AppEquipment(diGF);
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in EquipmentRepository.GetBankEquipment while retrieving Bank App Equipment {0}: {1}", bankApp, ex.Message);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentException(string.Format("Failed to retrieve Bank App Equipment {0} from database.", bankApp));
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in EquipmentRepository.GetBankEquipment while retrieving Bank App Equipment {0}: {1}", bankApp, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new EquipmentException(string.Format("Failed to retrieve Bank App Equipment [{0}].", bankApp));
            }

            return equipment;
        }

        private void FillEquipment(SqlDataReader rdr, AppEquipment equipment)
        {
            equipment.WhoWillProvideTheEquipment.Value = Validation.if_s(rdr["WhoWillProvideTheEquipment"]);
            equipment.WhatTypeOfEquipment.Value = Validation.if_s(rdr["WhatTypeOfEquipment"]);
            equipment.TerminalMode.Value = Validation.if_s(rdr["TerminalMode"]);
            equipment.TerminalConnection.Value = Validation.if_s(rdr["TerminalConnection"]);
            equipment.PinDebit.Value = Validation.if_s(rdr["PinDebit"]);
            equipment.IsPinPadNeeded.Value = Validation.if_s(rdr["IsPinPadNeeded"]);
            equipment.IsWirelessTerminalRequired.Value = Validation.if_s(rdr["IsWirelessTerminalRequired"]);
            equipment.SerialNumber.Value = Validation.if_s(rdr["SerialNumber"]);
            equipment.SimCard.Value = Validation.if_s(rdr["SimCard"]);
            equipment.IsCheckServiceRequired.Value = Validation.if_s(rdr["IsCheckServiceRequired"]);
            equipment.IsThereExistingVendor.Value = Validation.if_s(rdr["IsThereExistingVendor"]);
            equipment.VendorName.Value = Validation.if_s(rdr["VendorName"]);
            equipment.IsCheckReaderRequired.Value = Validation.if_s(rdr["IsCheckReaderRequired"]);
            equipment.IsPetroleumTransRequired.Value = Validation.if_s(rdr["IsPetroleumTransRequired"]);
            equipment.IsWrightExpressAccepted.Value = Validation.if_s(rdr["IsWrightExpressAccepted"]);
            equipment.WEXEntitlementNumber.Value = Validation.if_s(rdr["WEXEntitlementNumber"]);
            equipment.IsVoyagerAccepted.Value = Validation.if_s(rdr["IsVoyagerAccepted"]);
            equipment.VoyagerEntitlementNumber.Value = Validation.if_s(rdr["VoyagerEntitlementNumber"]);
            equipment.IsEBTTransRequired.Value = Validation.if_s(rdr["IsEBTTransRequired"]);
            equipment.IsFoodStampNeeded.Value = Validation.if_s(rdr["IsFoodStampNeeded"]);
            equipment.FCSEntitlementNumber.Value = Validation.if_s(rdr["FCSEntitlementNumber"]);
            equipment.IsMerchantClubSetupRequired.Value = Validation.if_s(rdr["IsMerchantClubSetupRequired"]);
            equipment.GatewayProviderID.Value = Validation.if_s(rdr["GatewayProviderID"]);
            equipment.SoftwareVendor.Value = Validation.if_s(rdr["SoftwareVendor"]);
            equipment.EquipmentBillPartyID.Value = Validation.if_s(rdr["EquipmentBillPartyID"]);
            equipment.CompletionDeploymentContact.Value = Validation.if_s(rdr["CompletionDeploymentContact"]);
            equipment.SpecialRequest.Value = Validation.if_s(rdr["SpecialRequest"]);
            equipment.ApplicationID = Validation.if_i(rdr["AppID"], 0);
        }

    }
}
