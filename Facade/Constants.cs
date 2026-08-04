using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.Facade
{
	public static class ConstantFacade //Is required a different name from Constant or Constants to prevent conflicts name with other layers
	{
		public const string TicketProblemTemplate = "New subscription for product {0} created from {1} Portal.";
		//DM-7343 Nisha Magnani
		public const string PasswordRegex= @"^(?=.{16,})(?=.*[a-z])(?=.*\d)(?=.*[A-Z])(?!.*\s).*$";
		public const string PasswordErrorMessage = "Password must be 16 characters long, contain letters and numbers, and at least 1 uppercase letter.";

        public static class RDR
		{
			public const string RESOURCES_PATH = "resources";
			public const string EUSA_FILE = "RDRTermsAndConditions.pdf";
			public const string EUSA_FILE_VERSION = "20221116";
			public const string TicketTemplateName = "RDRRequestEnrollment";
			//DM-2948
			public const string ZEUS_EXCEL_TEMPLATE_PATH = @"~/Excel/RDR Reseller Template 4.0.xlsx";
			//DM-4229
			public static class INSIGHT
			{
				public const string EXCEL_TEMPLATE_FILENAME = "Verifi RDR {0} Form.xls";
				public const string EXCEL_FILENAME = "Presolved_{0}_{1}.xls";
				public const string NAME = "Insight";
				public const string EUSA_FILE_VERSION = "RDR EUSA v20221116";
				public const string EXCEL_TEMPLATE_PATH = @"~/Excel/RDR Reseller Template 4.0.xlsx";
				public const string EUSA_FILE_PATH = @"~/Resources/RDRTermsAndConditions.pdf";
				public const string NOTE_RULES_CHANGED = "Merchant has submitted a request to update their RDR Rules via Insight. Request initiated by Insight user {0}. Request has been submitted to Verifi for completion.";
				public const string NOTE_TITLE_RULES_CHANGED = "General – Online Services";
			}//DM-4229 END
			public static class AppXP
			{
				public const string EXCEL_TEMPLATE_FILENAME = "RDR Rules Draft 1.0.xlsx";
				public const string EXCEL_TEMPLATE_PATH = @"~/Excel/RDR Rules Draft 1.0.xlsx";
				public const string EXCEL_FILENAME = "PRE-ENROLLMENT RDR Requested Rules_";
				public const string NOTE_TITLE_RULES_CHANGED = "General – Subscription";
				public const string NOTE_TITLE_DESCRIPTION = "NOT THE OFFICIAL DOCUMENT, BUT ONLY FOR VISIBILITY DURING APPROVAL PROCESS.";
				public const string NOTE_RULES_CHANGED = "Merchant has requested RDR enrollment via AppXP (new account). This note serves as visibility to this request and does not confirm successful enrollment.";
			}
		}
		public static class VIRP
		{
			public const string EXCEL_VIRP_TEMPLATE_PATH = @"~/Excel/Bulk_Merchant_Registration.xlsx";
			public const string VIRP_SUBJECT_NOTE = "Underwriting - Profile Change";
			public const string VIRP_BODY_NOTE = "Merchant has been High Risk Registered with Visa.";

		}

		public static class ControlObjects
		{
			//DM-5125 ini
			public static string CHECKBOX_ALLOCATION = "checkboxAllocation";
			//DM-5125 end
		}

		public static class QueueCU
		{
			//DM-4298 ini
			public static string CONDITIONAL_APPROVALS = "CONDITIONAL APPROVALS";
			//DM-4298 end
		}
	}
}
