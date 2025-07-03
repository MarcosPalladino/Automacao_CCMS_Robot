using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class CurrentUserInfo
	{
		[JsonProperty("common_name")]
		public string CommonName
		{
			get;
			set;
		}

		[JsonProperty("timezone")]
		public string Timezone
		{
			get;
			set;
		}

		[JsonProperty("form_select_type")]
		public string FormSelectType
		{
			get;
			set;
		}

		[JsonProperty("collapse_report_form")]
		public long CollapseReportForm
		{
			get;
			set;
		}

		[JsonProperty("collapse_empty_employee_comment")]
		public long CollapseEmptyEmployeeComment
		{
			get;
			set;
		}

		[JsonProperty("collapse_employee_form")]
		public long CollapseEmployeeForm
		{
			get;
			set;
		}

		[JsonProperty("ident")]
		public string Ident
		{
			get;
			set;
		}

		[JsonProperty("collapse_empty_employee_result")]
		public long CollapseEmptyEmployeeResult
		{
			get;
			set;
		}
	}
}
